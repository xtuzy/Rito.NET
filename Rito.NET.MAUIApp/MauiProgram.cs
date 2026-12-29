using Microsoft.Extensions.Logging;
#if BROWSER
using Microsoft.Maui.Essentials.Web;
using Microsoft.Maui.Platform.Web.Hosting;
using Rito.Bindings;
#endif

namespace Rito.NET.MAUIApp;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
#if BROWSER
		builder
			.UseMauiAppWeb<App>()
			.UseWebEssentials()
			.UseSkiaSharpWeb();   // namespace Microsoft.Maui.Platform.Web.Hosting
#else
		builder.UseMauiApp<App>();
#endif
        builder.ConfigureFonts(fonts =>
		{
			fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
			fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
		});

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
