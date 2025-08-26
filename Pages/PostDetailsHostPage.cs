using Microsoft.AspNetCore.Components.WebView.Maui;
using Blog_App.Components.Pages;

namespace Blog_App.Pages
{
    [QueryProperty(nameof(PostId), "PostId")]
    public class PostDetailsHostPage : ContentPage
    {
        private string _postId;
        public string PostId
        {
            get => _postId;
            set
            {
                _postId = value;
                BuildPageContent();
            }
        }

        private void BuildPageContent()
        {
            var blazorWebView = new BlazorWebView()
            {
                HostPage = "wwwroot/index.html"
            };

            var parameters = new Dictionary<string, object>
            {
                { "PostId", PostId }
            };

            blazorWebView.RootComponents.Add(new RootComponent
            {
                Selector = "#app",
                ComponentType = typeof(PostDetailsPage),
                Parameters = parameters 
            });

            Content = blazorWebView;
        }
    }
}