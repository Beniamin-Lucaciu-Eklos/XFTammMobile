public class PageNavigationServiceMock : INavigationService, IPageAware
{
    public Page Page { get; set; }

    public PageNavigationServiceMock()
    {
        NavigationUtilities.Init();
    }

    public Task<INavigationResult> GoBackAsync()
    {
        throw new NotImplementedException();
    }

    public Task<INavigationResult> GoBackAsync(INavigationParameters parameters)
    {
        throw new NotImplementedException();
    }

    public Task<INavigationResult> NavigateAsync(Uri uri)
    {
        throw new NotImplementedException();
    }

    public Task<INavigationResult> NavigateAsync(Uri uri, INavigationParameters parameters)
    {
        throw new NotImplementedException();
    }

    public async Task<INavigationResult> NavigateAsync(string name)
    {
        NavigationUtilities.AddPageName(name);
        return await Task.FromResult(new NavigationResult());
    }

    public Task<INavigationResult> NavigateAsync(string name, INavigationParameters parameters)
    {
        throw new NotImplementedException();
    }

    public Task<INavigationResult> GoBackAsync(INavigationParameters parameters, bool? useModalNavigation, bool animated)
    {
        throw new NotImplementedException();
    }

    public Task<INavigationResult> GoBackToRootAsync(INavigationParameters parameters)
    {
        throw new NotImplementedException();
    }

    public async Task<INavigationResult> NavigateAsync(string name, INavigationParameters parameters, bool? useModalNavigation, bool animated)
    {
        if (useModalNavigation != null && (bool)useModalNavigation)
        {
            NavigationUtilities.AddModalPageName(name);
        }
        else
        {
            NavigationUtilities.AddPageName(name);
        }
        return await Task.FromResult(new NavigationResult());
    }

    public Task<INavigationResult> NavigateAsync(Uri uri, INavigationParameters parameters, bool? useModalNavigation, bool animated)
    {
        throw new NotImplementedException();
    }
}