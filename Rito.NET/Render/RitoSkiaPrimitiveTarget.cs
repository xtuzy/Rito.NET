using System.Text;
using Rito.NET.Protocol;
using SkiaSharp;

namespace Rito.NET.Render;

/// <summary>
/// 将 RITODL1 设备像素原语列表（含文本/注音、路径、阴影、图片与回退图标）回放到 SkiaSharp SKCanvas。
/// </summary>
public sealed class RitoSkiaPrimitiveTarget
{
    private readonly SKCanvas _canvas;
    private readonly IReadOnlyList<SKTypeface> _typefaces;
    private readonly Func<string, SKImage?> _imageResolver;
    private readonly SKColor _pageBackground;
    private readonly SKColor _textColor;
    private readonly Func<string, bool>? _imageLoadingChecker;

    public RitoSkiaPrimitiveTarget(
        SKCanvas canvas,
        IReadOnlyList<SKTypeface> typefaces,
        Func<string, SKImage?> imageResolver,
        SKColor? pageBackground = null,
        SKColor? textColor = null,
        Func<string, bool>? imageLoadingChecker = null)
    {
        _canvas = canvas;
        _typefaces = typefaces.Count > 0 ? typefaces : [SKTypeface.Default];
        _imageResolver = imageResolver;
        _pageBackground = pageBackground ?? SKColors.White;
        _textColor = textColor ?? SKColors.Black;
        _imageLoadingChecker = imageLoadingChecker;
    }

    public RitoSkiaPrimitiveTarget(
        SKCanvas canvas,
        SKTypeface typeface,
        Func<string, SKImage?> imageResolver,
        SKColor? pageBackground = null,
        SKColor? textColor = null,
        Func<string, bool>? imageLoadingChecker = null)
        : this(canvas, [typeface], imageResolver, pageBackground, textColor, imageLoadingChecker)
    {
    }

    public void Replay(RitoPrimitiveList list)
    {
        int saveDepth = 0;
        try
        {
            foreach (var primitive in list.Commands)
            {
                switch (primitive)
                {
                    case RitoPrimitivePushState:
                        _canvas.Save();
                        saveDepth++;
                        break;
                    case RitoPrimitivePopState:
                        if (saveDepth == 0) throw new FormatException("RITODL1 restore has no matching save.");
                        _canvas.Restore();
                        saveDepth--;
                        break;
                    case RitoPrimitiveTranslate t:
                        _canvas.Translate((float)t.Dx, (float)t.Dy);
                        break;
                    case RitoPrimitiveOpacity o:
                        using (var lp = new SKPaint { Color = SKColors.White.WithAlpha((byte)(Math.Clamp(o.Value, 0, 1) * 255)) })
                        {
                            _canvas.SaveLayer(lp);
                            saveDepth++;
                        }
                        break;
                    case RitoPrimitiveTransform tr:
                        _canvas.Translate((float)tr.Origin.X, (float)tr.Origin.Y);
                        foreach (var step in tr.Transforms)
                        {
                            switch (step)
                            {
                                case RitoDeviceRotate r: _canvas.RotateRadians((float)r.Radians); break;
                                case RitoDeviceScale s: _canvas.Scale((float)s.Sx, (float)s.Sy); break;
                                case RitoDeviceTranslate d: _canvas.Translate((float)d.Dx, (float)d.Dy); break;
                            }
                        }
                        _canvas.Translate((float)-tr.Origin.X, (float)-tr.Origin.Y);
                        break;
                    case RitoPrimitiveClipPath cp:
                        using (var clip = cp.Path.ToSKPath())
                            _canvas.ClipPath(clip, SKClipOperation.Intersect, antialias: true);
                        break;
                    case RitoPrimitiveFillRect fr:
                        using (var paint = new SKPaint { IsAntialias = true, Style = SKPaintStyle.Fill, Color = fr.Color })
                            _canvas.DrawRect(fr.Rect.ToSKRect(), paint);
                        break;
                    case RitoPrimitiveFillPath fp:
                        using (var path = fp.Path.ToSKPath())
                        using (var paint = new SKPaint { IsAntialias = true, Style = SKPaintStyle.Fill, Color = fp.Color })
                        {
                            path.FillType = fp.Rule == RitoFillRule.EvenOdd ? SKPathFillType.EvenOdd : SKPathFillType.Winding;
                            _canvas.DrawPath(path, paint);
                        }
                        break;
                    case RitoPrimitiveStrokePath sp:
                        using (var path = sp.Path.ToSKPath())
                        using (var paint = new SKPaint
                        {
                            IsAntialias = true,
                            Style = SKPaintStyle.Stroke,
                            StrokeWidth = (float)sp.Width,
                            Color = sp.Color,
                            StrokeCap = sp.Cap == RitoStrokeCap.Round ? SKStrokeCap.Round : SKStrokeCap.Butt,
                            PathEffect = sp.Dash is { } d && d.On > 0 ? SKPathEffect.CreateDash([(float)d.On, (float)d.Off], 0) : null
                        })
                            _canvas.DrawPath(path, paint);
                        break;
                    case RitoPrimitiveShadow sh:
                        _canvas.Save();
                        if (sh.ClipOut is not null)
                        {
                            using var clipOut = sh.ClipOut.ToSKPath();
                            _canvas.ClipPath(clipOut, SKClipOperation.Difference, antialias: true);
                        }
                        using (var shape = sh.Shape.ToSKPath())
                        using (var paint = new SKPaint
                        {
                            IsAntialias = true,
                            Color = sh.Color,
                            ImageFilter = SKImageFilter.CreateDropShadowOnly((float)sh.Offset.X, (float)sh.Offset.Y, (float)sh.Sigma, (float)sh.Sigma, sh.Color)
                        })
                            _canvas.DrawPath(shape, paint);
                        _canvas.Restore();
                        break;
                    case RitoPrimitiveDrawImage img:
                        DrawImage(img);
                        break;
                    case RitoPrimitiveImageFallback fb:
                        DrawImageFallback(fb);
                        break;
                    case RitoPrimitiveText tx:
                        DrawTextRun(tx, list.Ratio);
                        break;
                }
            }
        }
        finally
        {
            while (saveDepth > 0)
            {
                _canvas.Restore();
                saveDepth--;
            }
        }
    }

    private void DrawImage(RitoPrimitiveDrawImage img)
    {
        var image = _imageResolver(img.Src);
        if (image is null) return;

        var srcRect = img.SourceRect?.ToSKRect() ?? SKRect.Create(image.Width, image.Height);
        var sampling = new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear);
        using var paint = new SKPaint { IsAntialias = true };

        if (img.Tiles is not { } tiles)
        {
            _canvas.DrawImage(image, srcRect, img.Dest.ToSKRect(), sampling, paint);
            return;
        }
        for (uint row = 0; row < tiles.Rows; row++)
            for (uint col = 0; col < tiles.Columns; col++)
                _canvas.DrawImage(image, srcRect,
                    SKRect.Create((float)(tiles.Origin.X + col * tiles.StepX), (float)(tiles.Origin.Y + row * tiles.StepY), (float)img.Dest.Width, (float)img.Dest.Height),
                    sampling, paint);
    }

    private void DrawImageFallback(RitoPrimitiveImageFallback fb)
    {
        bool isLoading = _imageLoadingChecker?.Invoke(fb.Src) ?? false;
        if ((fb.State == RitoImageFallbackState.Loading && !isLoading) ||
            (fb.State == RitoImageFallbackState.Broken && isLoading))
            return;

        var blockColor = Lerp(_pageBackground, _textColor, fb.BlockInk);
        using (var paint = new SKPaint { IsAntialias = true, Color = blockColor })
            _canvas.DrawRect(fb.Block.ToSKRect(), paint);

        var iconColor = Lerp(blockColor, _textColor, fb.IconInk);
        using var iconPaint = new SKPaint { IsAntialias = true, Color = iconColor };
        foreach (var piece in fb.Pieces)
        {
            _canvas.Save();
            _canvas.Translate((float)piece.Offset.X, (float)piece.Offset.Y);
            if (piece.Clip is not null)
            {
                using var clip = piece.Clip.ToSKPath();
                _canvas.ClipPath(clip, SKClipOperation.Intersect, antialias: true);
            }
            using var path = piece.Path.ToSKPath();
            path.FillType = SKPathFillType.EvenOdd;
            _canvas.DrawPath(path, iconPaint);
            _canvas.Restore();
        }
    }

    private void DrawTextRun(RitoPrimitiveText tx, double ratio)
    {
        if (tx.Clusters.Count == 0 || string.IsNullOrEmpty(tx.Text)) return;

        _canvas.Save();
        _canvas.Scale((float)ratio, (float)ratio);

        using var paint = new SKPaint { IsAntialias = true, Color = tx.Paint.Color };
        byte[] utf8 = Encoding.UTF8.GetBytes(tx.Text);

        for (int i = 0; i < tx.Clusters.Count;)
        {
            int start = (int)tx.Clusters[i].ByteOffset;
            float x = tx.Clusters[i].X;
            float y = tx.Clusters[i].Y;

            int j = i + 1;
            while (j < tx.Clusters.Count && tx.Clusters[j].Joins) j++;
            int end = j < tx.Clusters.Count ? (int)tx.Clusters[j].ByteOffset : utf8.Length;

            if (start >= 0 && end >= start && end <= utf8.Length)
            {
                string chunk = Encoding.UTF8.GetString(utf8, start, end - start);
                SKTypeface face = ResolveTypeface(tx.Paint.Family, chunk);
                using var font = new SKFont(face, (float)tx.Paint.SizePx)
                {
                    Edging = SKFontEdging.SubpixelAntialias,
                    Subpixel = true,
                    Embolden = tx.Paint.Weight >= 600,
                    SkewX = tx.Paint.Italic ? -0.2f : 0f
                };
                _canvas.DrawText(chunk, x, y, font, paint);
            }
            i = j;
        }
        _canvas.Restore();
    }

    /// <summary>
    /// 按字体族名与字形覆盖率选择 SKTypeface，避免仅用拉丁字体（如 Tinos/Arimo）导致中文变成小框框。
    /// </summary>
    private SKTypeface ResolveTypeface(string requestedFamily, string text)
    {
        int codepoint = FirstNonWhitespaceCodepoint(text);

        // 1. 优先匹配 font family 名称且包含目标字形的字体
        if (!string.IsNullOrEmpty(requestedFamily))
        {
            foreach (var tf in _typefaces)
            {
                if (tf.FamilyName.Contains(requestedFamily, StringComparison.OrdinalIgnoreCase)
                    || requestedFamily.Contains(tf.FamilyName, StringComparison.OrdinalIgnoreCase))
                {
                    if (codepoint < 0 || tf.ContainsGlyph(codepoint))
                        return tf;
                }
            }
        }

        // 2. 否则在所有已加载的 pinned 字体中找第一个包含该字形的字体（如 SourceHanSerifCN / SourceHanSansCN）
        if (codepoint >= 0)
        {
            foreach (var tf in _typefaces)
            {
                if (tf.ContainsGlyph(codepoint))
                    return tf;
            }

            // 3. 最后兜底到系统字体
            var sysMatch = SKFontManager.Default.MatchCharacter(codepoint);
            if (sysMatch is not null)
                return sysMatch;
        }

        return _typefaces[0];
    }

    private static int FirstNonWhitespaceCodepoint(string text)
    {
        foreach (var rune in text.EnumerateRunes())
        {
            if (!Rune.IsWhiteSpace(rune))
                return rune.Value;
        }
        return -1;
    }

    private static SKColor Lerp(SKColor a, SKColor b, double t)
    {
        double k = Math.Clamp(t, 0, 1);
        return new SKColor(
            (byte)Math.Round(a.Red + (b.Red - a.Red) * k),
            (byte)Math.Round(a.Green + (b.Green - a.Green) * k),
            (byte)Math.Round(a.Blue + (b.Blue - a.Blue) * k),
            (byte)Math.Round(a.Alpha + (b.Alpha - a.Alpha) * k));
    }
}