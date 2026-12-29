namespace Rito.NET.MAUIApp;

using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using System.IO;

//ChatGPT generated
public class ReaderPage : ContentPage
{
    private readonly Image _pageImage;
    private readonly Entry _pageEntry;
    private readonly Label _totalLabel;
    private readonly ScrollView _scrollView;

    public int _currentPage
    {
        get;
        private set;
    } = 1;

    private int _totalPages = 0;

    public event Action<int>? PageChanged;

    public ReaderPage()
    {
        BackgroundColor = Color.FromArgb("#111111");

        // PDF 页面图片
        _pageImage = new Image
        {
            Aspect = Aspect.AspectFit,
            HorizontalOptions = LayoutOptions.Fill,
            VerticalOptions = LayoutOptions.Start
        };

        // PDF 滚动区域
        _scrollView = new ScrollView
        {
            Orientation = ScrollOrientation.Vertical,
            VerticalScrollBarVisibility = ScrollBarVisibility.Always,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Never,
            Content = new VerticalStackLayout
            {
                Spacing = 0,
                Padding = 0,
                Children =
                {
                    _pageImage
                }
            }
        };

        // 页码输入框
        _pageEntry = new Entry
        {
            Text = _currentPage.ToString(),
            Keyboard = Keyboard.Numeric,
            TextColor = Colors.White,
            BackgroundColor = Colors.Transparent,
            FontSize = 16,
            HorizontalTextAlignment = TextAlignment.Center,
            VerticalTextAlignment = TextAlignment.Center,
            WidthRequest = 74,
            HeightRequest = 36,
            Margin = 0,
            ClearButtonVisibility = ClearButtonVisibility.Never
        };

        _pageEntry.Completed += (_, _) =>
        {
            if (int.TryParse(_pageEntry.Text, out int page))
                GoToPage(page);
            else
                UpdatePageNumber();
        };

        // 页码下划线
        var pageInput = new Grid
        {
            WidthRequest = 74,
            HeightRequest = 36,
            Children =
            {
                _pageEntry,
                new BoxView
                {
                    HeightRequest = 1,
                    BackgroundColor = Color.FromArgb("#BBBBBB"),
                    VerticalOptions = LayoutOptions.End
                }
            }
        };

        // 总页数
        _totalLabel = new Label
        {
            Text = $"/ {_totalPages}",
            TextColor = Color.FromArgb("#AAAAAA"),
            FontSize = 16,
            VerticalTextAlignment = TextAlignment.Center
        };

        // 中间页码区域
        var pageInfo = new HorizontalStackLayout
        {
            Spacing = 6,
            HorizontalOptions = LayoutOptions.Center,
            VerticalOptions = LayoutOptions.Center,
            Children =
            {
                pageInput,
                _totalLabel
            }
        };

        // 上一页按钮
        var previousButton = CreateNavigationButton(
            "← 上一页",
            PreviousPage
        );

        // 下一页按钮
        var nextButton = CreateNavigationButton(
            "下一页 →",
            NextPage
        );

        // 顶部工具栏
        var toolbar = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition(GridLength.Auto),
                new ColumnDefinition(GridLength.Star),
                new ColumnDefinition(GridLength.Auto)
            },
            Padding = new Thickness(8, 0),
            BackgroundColor = Color.FromArgb("#202020"),
            HeightRequest = 48
        };

        toolbar.Add(previousButton, 0, 0);
        toolbar.Add(pageInfo, 1, 0);
        toolbar.Add(nextButton, 2, 0);

        // 主布局
        var root = new Grid
        {
            RowDefinitions =
            {
                new RowDefinition(new GridLength(48)),
                new RowDefinition(GridLength.Star)
            },
            RowSpacing = 0
        };

        root.Add(toolbar, 0, 0);
        root.Add(_scrollView, 0, 1);

        Content = root;
    }

    private Button CreateNavigationButton(
        string text,
        Action action)
    {
        var button = new Button
        {
            Text = text,
            FontSize = 16,
            TextColor = Colors.White,
            BackgroundColor = Color.FromArgb("#292929"),
            Padding = new Thickness(8, 4),
            CornerRadius = 0,
            HeightRequest = 34,
            MinimumWidthRequest = 0,
            VerticalOptions = LayoutOptions.Center
        };

        button.Clicked += (_, _) => action();

        return button;
    }

    private void PreviousPage()
    {
        GoToPage(_currentPage - 1);
    }

    private void NextPage()
    {
        GoToPage(_currentPage + 1);
    }

    public void GoToPage(int page)
    {
        if (page < 1 || page > _totalPages)
            return;

        _currentPage = page;

        UpdatePageNumber();

        PageChanged?.Invoke(page);

        // 页面切换后滚动到顶部
        _scrollView.ScrollToAsync(0, 0, false);
    }

    private void UpdatePageNumber()
    {
        _pageEntry.Text = _currentPage.ToString();
    }

    public void SetPageCount(int count)
    {
        _totalPages = count;
        _totalLabel.Text = $"/ {_totalPages}";
    }

    // 设置 PDF 页面图片
    public void SetPageImage(byte[] imageBytes)
    {
        _pageImage.Source = ImageSource.FromStream(
            () => new MemoryStream(imageBytes)
        );
    }
}
