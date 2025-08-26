namespace Blog_App.Shared;
public class AppState
{
    public event Action OnPostsUpdated;

    public void NotifyPostsUpdated() => OnPostsUpdated?.Invoke();
}


