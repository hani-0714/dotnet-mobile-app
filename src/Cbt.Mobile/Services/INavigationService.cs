namespace Cbt.Mobile.Services;

public interface INavigationService
{
    Task GoToAsync(string route);
}
