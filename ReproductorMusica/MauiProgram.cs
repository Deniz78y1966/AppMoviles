using Microsoft.Extensions.Logging;
using CommunityToolkit.Maui;

// namespace ReproductorMusica;
public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			})
		.UseMauiCommunityToolkit();
#if DEBUG
    builder.Services.AddMauiBlazorWebViewDeveloperTools();
    builder.Logging.AddDebug();
#endif
		return builder.Build();
	}
}
