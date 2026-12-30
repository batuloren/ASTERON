using Microsoft.AspNetCore.Components;

namespace Asteron.WebUI.Services
{
    public class NavigationService
    {
        private readonly NavigationManager _navigation;

        public NavigationService(NavigationManager navigation)
        {
            _navigation = navigation;
        }

        public string CurrentUri => _navigation.Uri;

        public string ToBaseRelativePath(string uri)
        {
            return _navigation.ToBaseRelativePath(uri);
        }

        public void NavigateTo(string url)
        {
            var currentUrl = _navigation.ToBaseRelativePath(_navigation.Uri)
                .TrimEnd('/');

            var targetUrl = url.TrimStart('/').TrimEnd('/');

            if (string.Equals(currentUrl, targetUrl, StringComparison.OrdinalIgnoreCase))
                return;

            _navigation.NavigateTo(url);
        }

        public void NavigateTo(string uri, bool forceLoad = false)
        {
            _navigation.NavigateTo(uri, forceLoad);
        }
    }
}