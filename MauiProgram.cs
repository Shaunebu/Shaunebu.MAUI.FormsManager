using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using Shaunebu.MAUI.FormsManager.Client.ViewModels;
using Shaunebu.MAUI.FormsManager.Extensions;

namespace Shaunebu.MAUI.FormsManager.Client
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiCommunityToolkit()
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif
            builder.Services.AddDynamicForms(options =>
            {
                options.AutoSaveInterval = TimeSpan.FromSeconds(30);
                options.EnableAutoSave = true;
                options.EnableAdvancedValidation = true;
                options.LogLevel = LogLevel.Debug;
                options.EnablePerformanceLogging = true;
            });


            builder.Services.AddTransient<UserRegistrationViewModel>();
            builder.Services.AddSingleton<MainPage>();

            return builder.Build();
        }
    }
}
