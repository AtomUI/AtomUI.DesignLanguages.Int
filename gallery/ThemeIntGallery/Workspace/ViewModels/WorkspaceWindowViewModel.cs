using AtomUI.Icons.Int;
using AtomUI.Toolkits.GalleryBase.Shell;
using ReactiveUI;

namespace ThemeIntGallery.Workspace.ViewModels;

public sealed class WorkspaceWindowViewModel : GalleryWorkspaceViewModel
{
    private IntIconThemeMode _iconTheme = IntIconThemeMode.Auto;
    private readonly IDisposable _routeLifecycleSubscription;

    public CaseNavigationViewModel CaseNavigation => (CaseNavigationViewModel)Navigation;

    public IntIconThemeMode IconTheme
    {
        get => _iconTheme;
        set => this.RaiseAndSetIfChanged(ref _iconTheme, value);
    }

    public WorkspaceWindowViewModel()
        : base(ThemeIntGalleryModule.GetConfiguration(), screen => new CaseNavigationViewModel(screen))
    {
        IRoutableViewModel? previousRoute = null;
        _routeLifecycleSubscription = Router.CurrentViewModel
            .Subscribe(currentRoute =>
            {
                if (!ReferenceEquals(previousRoute, currentRoute) && previousRoute is IDisposable disposable)
                {
                    disposable.Dispose();
                }
                previousRoute = currentRoute;
            });
    }

    public override void Dispose()
    {
        _routeLifecycleSubscription.Dispose();
        (Router.GetCurrentViewModel() as IDisposable)?.Dispose();
        base.Dispose();
    }
}
