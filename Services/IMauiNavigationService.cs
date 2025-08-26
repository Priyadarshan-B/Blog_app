// Services/IMauiNavigationService.cs
using Microsoft.AspNetCore.Components; 
using Microsoft.Maui.Controls; // For Page

namespace Blog_App.Services
{
    public interface IMauiNavigationService
    {
        
        void NavigateToBlazorMauiPage<TBlazorComponent>(string hostPage = "wwwroot/index.html", string selector = "#app")
            where TBlazorComponent : IComponent;

      
        void SetMauiMainPage(Page mauiPage);
    }
}