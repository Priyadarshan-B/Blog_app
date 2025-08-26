using Microsoft.AspNetCore.Components.WebView.Maui;
using Blog_App.Components.Pages;

namespace Blog_App
{
    public class WritePostHostPage : ContentPage
    {
        public WritePostHostPage()
        {
            var blazorWebView = new BlazorWebView()
            {
                HostPage = "wwwroot/index.html"
            };

            blazorWebView.RootComponents.Add(new RootComponent
            {
                Selector = "#app",
                ComponentType = typeof(WritePostPage)
            });

            Content = blazorWebView;
        }
    }
}