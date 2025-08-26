using Microsoft.AspNetCore.Components.WebView.Maui;
using Blog_App.Components.Pages;

namespace Blog_App
{
    public class PostsHostPage : ContentPage
    {
        public PostsHostPage()
        {
            var blazorWebView = new BlazorWebView()
            {
                HostPage = "wwwroot/index.html"
            };

            blazorWebView.RootComponents.Add(new RootComponent
            {
                Selector = "#app",
                ComponentType = typeof(PostsPage)
            });

            Content = blazorWebView;
        }
    }
}