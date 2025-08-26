using Microsoft.AspNetCore.Components.WebView.Maui;
using Blog_App.Components.Pages;

namespace Blog_App
{
    public class ProfileHostPage : ContentPage
    {
        public ProfileHostPage()
        {
            var blazorWebView = new BlazorWebView()
            {
                HostPage = "wwwroot/index.html"
            };

            blazorWebView.RootComponents.Add(new RootComponent
            {
                Selector = "#app",
                ComponentType = typeof(Profile)
            });

            Content = blazorWebView;
        }
    }
}