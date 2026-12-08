using ADHD_Note_Taking_App.Modules.Navigation.Views;

namespace ADHD_Note_Taking_App.Modules.Navigation;

public class NavigationModule : IModule
{
    public void RegisterTypes( IContainerRegistry containerRegistry )
    {
        containerRegistry.RegisterForNavigation<NavigationView>();
    }

    public void OnInitialized( IContainerProvider containerProvider )
    {
    }
}
