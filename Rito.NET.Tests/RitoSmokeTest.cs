// 独立可运行的 C# + SkiaSharp 测试程序，用于验证 rito_ffi.dll 并输出第一页 PNG 图像。
//
// 快速运行步骤：
//   dotnet new console -n RitoTest && cd RitoTest
//   dotnet add package SkiaSharp
//   （Linux 额外安装：dotnet add package SkiaSharp.NativeAssets.Linux）
//   将本文件替换 Program.cs，并在 .csproj 中添加 <AllowUnsafeBlocks>true</AllowUnsafeBlocks>
//   然后运行：
//   dotnet run -- "book.epub" "font.ttf" "rito_page_0.png"
//   （确保 rito_ffi.dll / librito_ffi.so / librito_ffi.dylib 位于运行目录或系统库路径中）

using Rito.NET;
using Rito.NET.Protocol;
using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Runtime.CompilerServices;
namespace Rito.NET.Tests;
[TestClass]
public unsafe class RitoSmokeTest
{
    public string getMethodName([CallerMemberName] string methodName = "")
    {
        return methodName;
    }

    [TestMethod]
    [DataRow("demo.epub", 0)]
    [DataRow("demo.epub", 1)]
    [DataRow("demo.epub", 2)]
    public void Test_Rito_apps_reader_src_assets(string epubFile, int pageIndex)
    {
        var epubPath = Path.Combine(AppContext.BaseDirectory, "Resources", "books", epubFile);
        var outPng = Path.Combine(AppContext.BaseDirectory, "Output", $"{getMethodName()}_{Path.GetFileNameWithoutExtension(epubFile)}_{pageIndex}.png");
        Directory.CreateDirectory(Path.GetDirectoryName(outPng)!);
        if (!File.Exists(epubPath)) { Console.Error.WriteLine($"找不到 EPUB: {epubPath}"); return; }

        byte[] epubBytes = File.ReadAllBytes(epubPath);

        using var session = RitoReaderSession.Open(epubBytes, [
            new RitoPinnedFontInput(File.ReadAllBytes( Path.Combine(AppContext.BaseDirectory, "Resources","fonts","Tinos-Regular.ttf")), 0, "en"),
            new RitoPinnedFontInput(File.ReadAllBytes( Path.Combine(AppContext.BaseDirectory, "Resources","fonts","Arimo-Regular.ttf")), 1, "en"),
            new RitoPinnedFontInput(File.ReadAllBytes( Path.Combine(AppContext.BaseDirectory, "Resources","fonts/SourceHanSerifCN-Regular.otf")), 0, "zh-CN"),
            new RitoPinnedFontInput(File.ReadAllBytes( Path.Combine(AppContext.BaseDirectory, "Resources","fonts/SourceHanSansCN-Regular.otf")), 1, "zh-CN"),
        ], width: 800, height: 600, margin: 40, renderRatio: 1.0);
        var art = session.CurrentArtifact;

        Debug.WriteLine("书籍信息:");
        Debug.WriteLine($"Session={art.SessionId}, Artifact={art.ArtifactId}, " +
                          $"Size={art.Width}x{art.Height}, Page={art.BookPageIndex}/{art.BookPageCount}, " +
                          $"Primitives={art.DisplayList.Commands.Count}, Fonts={art.Fonts.Count}, Resources={art.Resources.Count}");

        var pub = session.ReadPublication();
        var layout = session.GetRevisionLayout();
        var tocPageMap = layout.TocTargets.ToDictionary(t => t.TocId, t => t.PageIndex);

        Debug.WriteLine($"《{pub.Metadata.Title}》- {pub.Metadata.Creator}");

        Debug.WriteLine("目录信息:");
        void PrintToc(IReadOnlyList<RitoPublicationTocEntry> items, int indent = 0)
        {
            foreach (var item in items)
            {
                var page = tocPageMap.TryGetValue(item.TocId, out var p) ? $"第 {p} 页" : "未排版";
                Debug.WriteLine($"{new string(' ', indent * 2)}- {item.Label} ({item.Href}) -> {page}");
                PrintToc(item.Children, indent + 1);
            }
        }
        PrintToc(pub.Toc);

        Assert.IsTrue(pub.Toc.Count > 0, "目录为空");

        Assert.IsTrue(layout.PageCount > 0, "书籍页数为 0");

        //var loc = session.Locate("chapter1.xhtml", anchorId: "p-12");  // 某段落落在第几页

        for (var index = 0; index < pageIndex; index++)
        {
            session.TurnPage(next: true); // 翻到下一页并提交候选
        }

        session.RenderToPng(outPng);
    }

    [TestMethod]
    [DataRow("book-01.epub", 0)]
    [DataRow("book-01.epub", 1)]
    [DataRow("book-01.epub", 2)]
    [DataRow("book-10.epub", 0)]
    [DataRow("book-10.epub", 1)]
    [DataRow("book-10.epub", 2)]
    public void Test_Rito_packages_rito_tests_fixtures_books(string epubFile, int pageIndex)
    {
        var epubPath = Path.Combine(AppContext.BaseDirectory, "Resources", "books", epubFile);
        var outPng = Path.Combine(AppContext.BaseDirectory, "Output", $"{getMethodName()}_{Path.GetFileNameWithoutExtension(epubFile)}_{pageIndex}.png");
        Directory.CreateDirectory(Path.GetDirectoryName(outPng)!);
        if (!File.Exists(epubPath)) { Console.Error.WriteLine($"找不到 EPUB: {epubPath}"); return; }

        byte[] epubBytes = File.ReadAllBytes(epubPath);

        using var session = RitoReaderSession.Open(epubBytes, [
            new RitoPinnedFontInput(File.ReadAllBytes( Path.Combine(AppContext.BaseDirectory, "Resources","fonts","Tinos-Regular.ttf")), 0, "en"),
            new RitoPinnedFontInput(File.ReadAllBytes( Path.Combine(AppContext.BaseDirectory, "Resources","fonts","Arimo-Regular.ttf")), 1, "en"),
            new RitoPinnedFontInput(File.ReadAllBytes( Path.Combine(AppContext.BaseDirectory, "Resources","fonts/SourceHanSerifCN-Regular.otf")), 0, "zh-CN"),
            new RitoPinnedFontInput(File.ReadAllBytes( Path.Combine(AppContext.BaseDirectory, "Resources","fonts/SourceHanSansCN-Regular.otf")), 1, "zh-CN"),
        ], width: 800, height: 600, margin: 40, renderRatio: 1.0);
        var art = session.CurrentArtifact;

        Debug.WriteLine($"打开成功! Session={art.SessionId}, Artifact={art.ArtifactId}, " +
                          $"Size={art.Width}x{art.Height}, Page={art.BookPageIndex}/{art.BookPageCount}, " +
                          $"Primitives={art.DisplayList.Commands.Count}, Fonts={art.Fonts.Count}, Resources={art.Resources.Count}");

        var pub = session.ReadPublication();
        var layout = session.GetRevisionLayout();
        var tocPageMap = layout.TocTargets.ToDictionary(t => t.TocId, t => t.PageIndex);

        Debug.WriteLine($"《{pub.Metadata.Title}》- {pub.Metadata.Creator}");
        void PrintToc(IReadOnlyList<RitoPublicationTocEntry> items, int indent = 0)
        {
            foreach (var item in items)
            {
                var page = tocPageMap.TryGetValue(item.TocId, out var p) ? $"第 {p} 页" : "未排版";
                Debug.WriteLine($"{new string(' ', indent * 2)}- {item.Label} ({item.Href}) -> {page}");
                PrintToc(item.Children, indent + 1);
            }
        }
        PrintToc(pub.Toc);
        
        //var loc = session.Locate("chapter1.xhtml", anchorId: "p-12");  // 某段落落在第几页

        for(var index = 0; index < pageIndex; index++)
        {
            session.TurnPage(next: true); // 翻到下一页并提交候选
        }

        session.RenderToPng(outPng);
    }
}