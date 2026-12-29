using System.IO;

namespace Rito.NET.MAUIApp
{
    public class MainPage : ContentPage
    {
        public MainPage()
        {
            Title = "Home";
            var openEpubButton = new Button
            {
                Text = "Open Epub",
            };
            openEpubButton.Clicked += OnOpenEpubClickedAsync;
            Content = new Microsoft.Maui.Controls.VerticalStackLayout
            {
                Spacing = 25,
                Padding = new Microsoft.Maui.Thickness(30, 0),
                VerticalOptions = Microsoft.Maui.Controls.LayoutOptions.Center,
                Children =
                {
                    new Microsoft.Maui.Controls.Label
                    {
                        Text = "Hello, .NET MAUI on WPF!",
                        HorizontalOptions = Microsoft.Maui.Controls.LayoutOptions.Center,
                        FontSize = 32
                    },
                    new Microsoft.Maui.Controls.Label
                    {
                        Text = "Welcome to your first MAUI WPF app.",
                        HorizontalOptions = Microsoft.Maui.Controls.LayoutOptions.Center,
                        FontSize = 18
                    },
                    openEpubButton
                }
            };
        }

        RitoReaderSession session;
        ReaderPage readerPage;
        private async void OnOpenEpubClickedAsync(object? sender, EventArgs e)
        {
#if BROWSER
            await Rito.Bindings.RitoFfi.InitializeBrowserAsync();
#endif
            async Task<byte[]> openFileInPackageAsync(string fileName)
            {
                using MemoryStream memoryStream = new();
                using Stream epubFileStream = await FileSystem.Current.OpenAppPackageFileAsync(fileName);
                epubFileStream.CopyTo(memoryStream);
                return memoryStream.ToArray();
            }
            byte[] epubBytes = await openFileInPackageAsync("demo.epub");

            session?.Dispose();
            session = RitoReaderSession.Open(epubBytes, [
                new RitoPinnedFontInput(await openFileInPackageAsync("Tinos-Regular.ttf"), 0, "en"),
                new RitoPinnedFontInput(await openFileInPackageAsync("Arimo-Regular.ttf"), 1, "en"),
                //ew RitoPinnedFontInput(await openFileInPackageAsync("OpenSans-Regular.ttf"), 2, "en"),
                new RitoPinnedFontInput(await openFileInPackageAsync("SourceHanSerifCN-Regular.otf"), 0, "zh-CN"),
                new RitoPinnedFontInput(await openFileInPackageAsync("SourceHanSansCN-Regular.otf"), 1, "zh-CN"),
            ], width: 800, height: 600, margin: 40, renderRatio: 1.0);
            var art = session.CurrentArtifact;
            var pub = session.ReadPublication();
            var layout = session.GetRevisionLayout();
            var tocPageMap = layout.TocTargets.ToDictionary(t => t.TocId, t => t.PageIndex);

            readerPage = new ReaderPage();
            readerPage.SetPageCount((int)(art.BookPageCount ?? 0));
            readerPage.SetPageCount(10);
            int lastPageIndex = 1;
            readerPage.PageChanged += (page) =>
            {
                if(page < lastPageIndex)
                {
                    session.TurnPage(false);
                }
                else if(page > lastPageIndex)
                {
                    session.TurnPage(true);
                }
                
                readerPage.SetPageImage(session.RenderToPng());
                lastPageIndex = page;
            };
            readerPage.GoToPage(1);
            await Navigation.PushAsync(readerPage);
        }
    }
}
