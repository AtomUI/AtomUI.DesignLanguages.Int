using AtomUI.Toolkits.GalleryBase.Navigation;
using ReactiveUI;

namespace ThemeIntGallery.Workspace.ViewModels;

public sealed class CaseNavigationViewModel : GalleryNavigationViewModel
{
    public WorkspaceWindowViewModel Workspace => (WorkspaceWindowViewModel)HostScreen;

    public CaseNavigationViewModel(IScreen hostScreen)
        : base(hostScreen, ThemeIntGalleryModule.GetConfiguration())
    {
    }
}
