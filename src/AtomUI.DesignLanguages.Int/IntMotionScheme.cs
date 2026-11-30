using AtomUI.Animations;
using AtomUI.Theme.Languages;
using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.Controls;

namespace AtomUI.DesignLanguages.Int;

/// <summary>
/// Motion scheme for <see cref="IntLanguage"/>: crisp, restrained desktop IDE transitions
/// without elastic overshoot — subtle fade+micro-scale dialogs, 3 DIP anchored popups, and clean tooltip fades.
/// <see cref="MotionSlot.MessageEnter"/>, <see cref="MotionSlot.MessageLeave"/>,
/// <see cref="MotionSlot.NotificationEnter"/>, and <see cref="MotionSlot.NotificationLeave"/>
/// intentionally defer to AtomUI's default Ant Design <c>FeedbackCardMotion</c>.
/// </summary>
internal sealed class IntMotionScheme : MotionScheme
{
    public override bool TryGetMotion(MotionSlot slot, in DesignVariant variant, out AbstractMotion? motion)
    {
        motion = slot switch
        {
            MotionSlot.DialogOpen => new ZoomInMotion
            {
                FromScale     = 0.96,
                DurationToken = SharedTokenKind.MotionDurationEnter,
                EasingToken   = SharedTokenKind.MotionEasingEnter
            },
            MotionSlot.DialogClose => new ZoomOutMotion
            {
                ToScale       = 0.96,
                DurationToken = SharedTokenKind.MotionDurationLeave,
                EasingToken   = SharedTokenKind.MotionEasingLeave
            },
            MotionSlot.SelectOpen or MotionSlot.DropdownOpen or MotionSlot.SubMenuOpen or
            MotionSlot.HorizontalMenuOpen or MotionSlot.NavigationMenuOpen or MotionSlot.PopoverOpen =>
                new AnchoredMotion(entering: true)
                {
                    DurationToken = SharedTokenKind.MotionDurationEnter,
                    EasingToken   = SharedTokenKind.MotionEasingEnter
                },
            MotionSlot.SelectClose or MotionSlot.DropdownClose or MotionSlot.SubMenuClose or
            MotionSlot.HorizontalMenuClose or MotionSlot.NavigationMenuClose or MotionSlot.PopoverClose =>
                new AnchoredMotion(entering: false)
                {
                    DurationToken = SharedTokenKind.MotionDurationLeave,
                    EasingToken   = SharedTokenKind.MotionEasingLeave
                },
            MotionSlot.TooltipOpen => new FadeInMotion
            {
                DurationToken = SharedTokenKind.MotionDurationFast,
                EasingToken   = SharedTokenKind.MotionEasingEnter
            },
            MotionSlot.TooltipClose => new FadeOutMotion
            {
                DurationToken = SharedTokenKind.MotionDurationFast,
                EasingToken   = SharedTokenKind.MotionEasingLeave
            },
            _ => null
        };
        return motion is not null;
    }

    private sealed class AnchoredMotion(bool entering) : AbstractMotion, IPlacementAwareMotion
    {
        private Vector _offset;

        public AbstractMotion Resolve(PlacementMotionContext context, RelativePoint? retainedOrigin)
        {
            var initial = context.Placement switch
            {
                PlacementMode.Top or PlacementMode.TopEdgeAlignedLeft or PlacementMode.TopEdgeAlignedRight => new Vector(0, 3),
                PlacementMode.Left or PlacementMode.LeftEdgeAlignedTop or PlacementMode.LeftEdgeAlignedBottom => new Vector(3, 0),
                PlacementMode.Right or PlacementMode.RightEdgeAlignedTop or PlacementMode.RightEdgeAlignedBottom => new Vector(-3, 0),
                _ => new Vector(0, -3)
            };
            var resolved = (AnchoredMotion)MemberwiseClone();
            resolved._offset = new Vector(
                context.HorizontalFlipped ? -initial.X : initial.X,
                context.VerticalFlipped ? -initial.Y : initial.Y);
            resolved.Origin ??= retainedOrigin;
            return resolved;
        }

        protected override void Build(MotionBuilder builder, in MotionContext context)
        {
            if (entering)
            {
                builder.Opacity.From(0).To(1);
                builder.TranslateX.From(_offset.X).To(0);
                builder.TranslateY.From(_offset.Y).To(0);
            }
            else
            {
                builder.Opacity.FromCurrent().To(0);
                builder.TranslateX.FromCurrent().To(_offset.X);
                builder.TranslateY.FromCurrent().To(_offset.Y);
            }
        }
    }
}
