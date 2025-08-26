namespace Blog_App;

public partial class App : Application
{
    public App()
    {
        // This will also be found now
        InitializeComponent();

        // This line will work because AppShell can now compile successfully
        MainPage = new MainPage(); 
    }
}