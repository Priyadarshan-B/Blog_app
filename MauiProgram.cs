using Microsoft.Extensions.Logging;
using Blog_App.Services;
using Blog_App.Models;
using Blog_App.Shared;
using MudBlazor.Services;
using Supabase;
using Microsoft.Extensions.Configuration;
using Microsoft.Maui.Devices;   // ✅ DeviceInfo & DevicePlatform
using System;
using System.Net.Http;

namespace Blog_App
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
                    fonts.AddFont("blogFont.ttf", "MyFont");
                });

            builder.Services.AddMauiBlazorWebView();

            // Register services
            builder.Services.AddSingleton<IMauiNavigationService, MauiNavigationService>();
            builder.Services.AddSingleton<MongoUserService>();
            builder.Services.AddSingleton<MongoService>();
            builder.Services.AddSingleton<IAuthService, AuthService>();
            builder.Services.AddSingleton<AppState>();

            // Supabase client
            builder.Services.AddSingleton(provider =>
                new Client(
                    SupabaseConfig.SupabaseUrl,
                    SupabaseConfig.SupabaseAnonKey,
                    new SupabaseOptions
                    {
                        AutoRefreshToken = true,
                        AutoConnectRealtime = true,
                    }));

            builder.Services.AddSingleton<SupabaseStorageService>();
            builder.Services.AddMudServices();

#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
            builder.Logging.AddDebug();
#endif

            builder.Services.AddScoped<HttpClient>(sp =>
{
    string baseUrl;

    if (DeviceInfo.Platform == DevicePlatform.Android)
    {
        // Try 10.0.2.2 first, fallback to LAN
        try
        {
            var testClient = new HttpClient { Timeout = TimeSpan.FromSeconds(2) };
            var response = testClient.GetAsync("http://10.0.2.2:5182/health").Result;
            if (response.IsSuccessStatusCode)
                baseUrl = "http://10.0.2.2:5182/";
            else
                baseUrl = "http://10.130.21.66:5182/";
        }
        catch
        {
            baseUrl = "http://10.130.21.66:5182/";
        }
    }
    else if (DeviceInfo.Platform == DevicePlatform.iOS)
    {
        baseUrl = "http://localhost:5182/";
    }
    else if (DeviceInfo.Platform == DevicePlatform.WinUI)
    {
        baseUrl = "http://localhost:5182/";
    }
    else
    {
        baseUrl = "http://10.130.21.66:5182/";
    }

    return new HttpClient { BaseAddress = new Uri(baseUrl) };
});


            return builder.Build();
        }
    }
}
