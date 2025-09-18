using Microsoft.Extensions.DependencyInjection;
using System.Net.Http;
using Microsoft.Extensions.Logging;
using MauiBankingExercise.Interface;
using MauiBankingExercise.ViewModels;
using MauiBankingExercise.Views;
using MauiBankingExercise.Services; // Added namespace for BankingApiService


namespace MauiBankingExercise
{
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
                });

#if DEBUG
            builder.Logging.AddDebug();
#endif

            // Configuration
            builder.Services.AddSingleton<MauiBankingExercise.Configurations.ApplicationSettings>();

            // Services
            builder.Services.AddHttpClient();
            builder.Services.AddSingleton<IBankingService, BankingApiService>(); // Register API service implementation

            // ViewModels
            builder.Services.AddTransient<CustomerSelectionScreenViewModel>();
            builder.Services.AddTransient<CustomerDashBoardViewModel>();
            builder.Services.AddTransient<TransactionScreenViewModel>();
            
            // Views (Pages)
            builder.Services.AddTransient<CustomerSelectionScreenView>();
            builder.Services.AddTransient<CustomerDashBoardView>();
            builder.Services.AddTransient<TransactionScreen>();

            // Build app ONCE
            var app = builder.Build();
            // Store service provider for ServiceHelper (used by parameterless page constructors)
            ServiceHelper.Services = app.Services;
            return app;
        }
    }
}