using SkiaSharp;

namespace Rito.NET.Protocol;

public readonly record struct RitoDisplayPoint(double X, double Y);
public readonly record struct RitoDisplayRect(double X, double Y, double Width, double Height)
{
    public SKRect ToSKRect() => SKRect.Create((float)X, (float)Y, (float)Width, (float)Height);
}

public readonly record struct RitoDashPattern(double On, double Off);
public readonly record struct RitoTilePlan(RitoDisplayPoint Origin, double StepX, double StepY, uint Columns, uint Rows);
public readonly record struct RitoTextCluster(uint ByteOffset, float X, float Y, bool Joins);
public sealed record RitoRunPaint(string Family, double SizePx, double Weight, bool Italic, SKColor Color);

public enum RitoFillRule { NonZero, EvenOdd }
public enum RitoStrokeCap { Butt, Round }
public enum RitoFillGround { None, Page, Block }
public enum RitoImageFallbackState { Loading, Broken }

public sealed record RitoDevicePath(IReadOnlyList<RitoPathOp> Ops)
{
    public SKPath ToSKPath()
    {
        var path = new SKPath();
        foreach (var op in Ops)
        {
            switch (op)
            {
                case RitoPathMoveTo m: path.MoveTo((float)m.X, (float)m.Y); break;
                case RitoPathLineTo l: path.LineTo((float)l.X, (float)l.Y); break;
                case RitoPathArc a:
                    path.ArcTo(
                        SKRect.Create((float)(a.Cx - a.Rx), (float)(a.Cy - a.Ry), (float)(a.Rx * 2), (float)(a.Ry * 2)),
                        (float)(a.Start * 180.0 / Math.PI),
                        (float)(a.Sweep * 180.0 / Math.PI),
                        false);
                    break;
                case RitoPathEllipse e:
                    path.AddOval(SKRect.Create((float)(e.Cx - e.Rx), (float)(e.Cy - e.Ry), (float)(e.Rx * 2), (float)(e.Ry * 2)));
                    break;
                case RitoPathRect r: path.AddRect(r.Rect.ToSKRect()); break;
                case RitoPathClose: path.Close(); break;
            }
        }
        return path;
    }
}

public abstract record RitoPathOp;
public sealed record RitoPathMoveTo(double X, double Y) : RitoPathOp;
public sealed record RitoPathLineTo(double X, double Y) : RitoPathOp;
public sealed record RitoPathArc(double Cx, double Cy, double Rx, double Ry, double Start, double Sweep) : RitoPathOp;
public sealed record RitoPathEllipse(double Cx, double Cy, double Rx, double Ry) : RitoPathOp;
public sealed record RitoPathRect(RitoDisplayRect Rect) : RitoPathOp;
public sealed record RitoPathClose : RitoPathOp;

public abstract record RitoDeviceTransform;
public sealed record RitoDeviceRotate(double Radians) : RitoDeviceTransform;
public sealed record RitoDeviceScale(double Sx, double Sy) : RitoDeviceTransform;
public sealed record RitoDeviceTranslate(double Dx, double Dy) : RitoDeviceTransform;

public sealed record RitoIconPiece(RitoDisplayPoint Offset, RitoDevicePath? Clip, RitoDevicePath Path);

public sealed record RitoPrimitiveList(uint FormatVersion, double Ratio, IReadOnlyList<RitoPrimitive> Commands);

public abstract record RitoPrimitive(ushort Opcode);
public sealed record RitoPrimitivePushState() : RitoPrimitive(1);
public sealed record RitoPrimitivePopState() : RitoPrimitive(2);
public sealed record RitoPrimitiveTranslate(double Dx, double Dy) : RitoPrimitive(3);
public sealed record RitoPrimitiveOpacity(double Value) : RitoPrimitive(4);
public sealed record RitoPrimitiveTransform(RitoDisplayPoint Origin, IReadOnlyList<RitoDeviceTransform> Transforms) : RitoPrimitive(5);
public sealed record RitoPrimitiveClipPath(RitoDevicePath Path) : RitoPrimitive(6);
public sealed record RitoPrimitiveFillRect(RitoDisplayRect Rect, SKColor Color, RitoFillGround Ground, RitoDisplayRect? GroundRect) : RitoPrimitive(7);
public sealed record RitoPrimitiveFillPath(RitoDevicePath Path, RitoFillRule Rule, SKColor Color, RitoFillGround Ground, RitoDisplayRect? GroundRect) : RitoPrimitive(8);
public sealed record RitoPrimitiveStrokePath(RitoDevicePath Path, double Width, SKColor Color, RitoStrokeCap Cap, RitoDashPattern? Dash) : RitoPrimitive(9);
public sealed record RitoPrimitiveShadow(RitoDevicePath Shape, double Sigma, RitoDisplayPoint Offset, SKColor Color, RitoDevicePath? ClipOut) : RitoPrimitive(10);
public sealed record RitoPrimitiveDrawImage(string Src, RitoDisplayRect Dest, RitoDisplayRect? SourceRect, RitoTilePlan? Tiles) : RitoPrimitive(11);
public sealed record RitoPrimitiveText(string Text, RitoDisplayRect Rect, RitoRunPaint Paint, IReadOnlyList<RitoTextCluster> Clusters, bool IsRuby = false) : RitoPrimitive(IsRuby ? (ushort)13 : (ushort)12);
public sealed record RitoPrimitiveImageFallback(string Src, RitoImageFallbackState State, RitoDisplayRect Block, double BlockInk, double IconInk, IReadOnlyList<RitoIconPiece> Pieces) : RitoPrimitive(14);
