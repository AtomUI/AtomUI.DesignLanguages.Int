using ReactiveUI;

namespace IntGallery.Features.ShowCases;

public class ShowCasePageViewModel(IScreen hostScreen, string routeId) : ReactiveObject, IRoutableViewModel
{
    public IScreen HostScreen { get; } = hostScreen ?? throw new ArgumentNullException(nameof(hostScreen));
    public string UrlPathSegment { get; } = routeId;
}
