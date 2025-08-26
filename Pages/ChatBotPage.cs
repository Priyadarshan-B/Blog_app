using Microsoft.AspNetCore.Components.WebView.Maui;
using Blog_App.Components.Pages;
using Blog_App.Shared;

namespace Blog_App
{
    public class ChatBotPage : ContentPage
    {
        public ChatBotPage()
        {
            var blazorWebView = new BlazorWebView()
            {
                HostPage = "wwwroot/index.html"
            };

            blazorWebView.RootComponents.Add(new RootComponent
            {
                Selector = "#app",
                ComponentType = typeof(ChatBot)
            });

            Content = blazorWebView;
        }
    }
}