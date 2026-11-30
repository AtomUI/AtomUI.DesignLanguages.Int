using ReactiveUI;

namespace ThemeIntGallery.Features.Community;

public sealed class CommunityViewModel(IScreen hostScreen) : ReactiveObject, IRoutableViewModel
{
    public const string ID = "Community";

    public IScreen HostScreen { get; } = hostScreen ?? throw new ArgumentNullException(nameof(hostScreen));
    public string UrlPathSegment => ID;
}
