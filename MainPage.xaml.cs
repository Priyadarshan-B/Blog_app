using Blog_App.Components.Pages;
using Blog_App.Shared;
namespace Blog_App;

public partial class MainPage : Shell
{
    public MainPage()
    {
        InitializeComponent();
        // Routing.RegisterRoute(nameof(PostDetailsPage), typeof(PostDetailsPage));
        Routing.RegisterRoute("postdetails", typeof(Pages.PostDetailsHostPage));
        Routing.RegisterRoute("chatbot", typeof(ChatBotPage));
    }
}
