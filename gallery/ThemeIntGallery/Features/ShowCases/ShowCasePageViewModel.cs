using ReactiveUI;

namespace ThemeIntGallery.Features.ShowCases;

/// <summary>
/// Base routable ViewModel for Int UI showcase and foundation pages.
/// </summary>
public class ShowCasePageViewModel(IScreen hostScreen, string routeId) : ReactiveObject, IRoutableViewModel
{
    /// <inheritdoc />
    public IScreen HostScreen { get; } = hostScreen ?? throw new ArgumentNullException(nameof(hostScreen));

    /// <inheritdoc />
    public string UrlPathSegment { get; } = routeId;
}

/// <summary>
/// Per-view closed generic ViewModel so ReactiveUI's <see cref="DefaultViewLocator"/> maps stateless
/// showcase/foundation pages to distinct ViewModel types with zero view-registration collisions.
/// </summary>
public sealed class ShowCasePageViewModel<TView>(IScreen hostScreen, string routeId)
    : ShowCasePageViewModel(hostScreen, routeId);
