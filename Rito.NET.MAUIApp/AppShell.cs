namespace Rito.NET.MAUIApp
{
    public class AppShell : Shell
    {
        public AppShell()
        {
            Title = "Rito.NET.MAUIApp";

            Items.Add(new ShellContent
            {
                Title = "Home",
                Route = nameof(MainPage),
                ContentTemplate = new DataTemplate(typeof(MainPage))
            });
        }
    }
}
