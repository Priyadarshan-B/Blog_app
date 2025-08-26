using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.WebView.Maui;
using Microsoft.Maui.Controls;

namespace Blog_App.Services
{
    public class MauiNavigationService : IMauiNavigationService
    {
        public void NavigateToBlazorMauiPage<TBlazorComponent>(
            string hostPage = "wwwroot/index.html",
            string selector = "#app")
            where TBlazorComponent : IComponent
        {
            System.Diagnostics.Debug.WriteLine(
                $"MauiNavigationService: NavigateToBlazorMauiPage called for type: {typeof(TBlazorComponent).Name}");

            MainThread.BeginInvokeOnMainThread(() =>
            {
                try
                {
                    var blazorWebView = new BlazorWebView
                    {
                        HostPage = hostPage,
                        RootComponents =
                        {
                            new RootComponent
                            {
                                Selector = selector,
                                ComponentType = typeof(TBlazorComponent)
                            }
                        }
                    };

                    var newPage = new ContentPage
                    {
                        Content = blazorWebView,
                        Title = typeof(TBlazorComponent).Name
                    };

                    // Preserve navigation stack when possible
                    if (Application.Current?.MainPage is Shell shell)
                    {
                        shell.CurrentPage?.Navigation?.PushAsync(newPage);
                    }
                    else if (Application.Current?.MainPage is NavigationPage navPage)
                    {
                        navPage.PushAsync(newPage);
                    }
                    else if (Application.Current?.MainPage?.Navigation != null)
                    {
                        Application.Current.MainPage.Navigation.PushAsync(newPage);
                    }
                    else
                    {
                        // Fallback: set as MainPage if no navigation available
                        Application.Current.MainPage = new NavigationPage(newPage);
                    }

                    System.Diagnostics.Debug.WriteLine("MauiNavigationService: Navigation successful");
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"MauiNavigationService: Navigation error: {ex}");
                }
            });
        }

        public void SetMauiMainPage(Page mauiPage)
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                Application.Current.MainPage = mauiPage;
            });
        }
    }
}
