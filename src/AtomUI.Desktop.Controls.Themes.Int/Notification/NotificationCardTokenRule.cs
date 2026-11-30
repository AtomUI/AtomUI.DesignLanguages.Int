using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Animation.Easings;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>
/// Int UI values for <see cref="NotificationCardToken"/> (Figma Notification 51:7113 / ComponentSet 3595:83696).
/// JetBrains Int UI renders balloon notifications on a high-contrast dark surface in BOTH themes:
/// Light uses #27282E (Light/Gray/Gray 2) with white text; Dark uses #393B40 (Dark/Gray/Gray 3) with #4E5157 outline.
/// </summary>
[ControlTokenRule]
internal sealed class NotificationCardTokenRule : IControlTokenRule<IntToken, NotificationCardToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<NotificationCardToken> target)
    {
        var token    = target.Own;
        var global   = target.Global;
        var language = context.Language;
        var isDark   = context.Variant.IsDark;

        var marginXXS = global.UniformlyMarginXXS;
        var marginXS  = global.UniformlyMarginXS;
        var marginMD  = global.UniformlyMarginMD;

        // Authentic Int UI dark balloon surface in both Light (#27282E) and Dark (#393B40).
        // Close button hover/pressed backgrounds step up along the 14-step Gray scale (Figma 305:26005)
        // so white hover icons stay >= 6.7:1 contrast against the dark surface in both Light and Dark themes.
        var balloonBg             = isDark ? language.Gray3 : Color.Parse("#27282E");
        var balloonBorder         = isDark ? language.Gray5 : Color.Parse("#27282E");
        var balloonTitle          = Colors.White;
        var balloonDescription    = language.Gray12; // #DFE1E5
        var balloonClose          = language.Gray9;  // #9DA0A8
        var balloonCloseHover     = Colors.White;
        var balloonCloseHoverBg   = isDark ? language.Gray5 : language.Gray3; // #4E5157 on #393B40; #393B40 on #27282E
        var balloonClosePressedBg = isDark ? language.Gray6 : language.Gray4; // #5A5D63 on #393B40; #43454A on #27282E
        var infoIcon              = Color.Parse("#548AF7");
        var successIcon           = Color.Parse("#5FAD65");
        var warningIcon           = Color.Parse("#FDBD3D");
        var errorIcon             = Color.Parse("#F75464");

        // Control-scoped global tokens consumed by NotificationCardTheme (PART_CloseButton hover/pressed
        // backgrounds and NotificationType.Default text/icon roles) must match the always-dark balloon surface.
        global.ColorTextHeading  = balloonTitle;
        global.ColorText         = balloonDescription;
        global.ColorIcon         = balloonClose;
        global.ColorIconHover    = balloonCloseHover;
        global.ColorBgTextHover  = balloonCloseHoverBg;
        global.ColorBgTextActive = balloonClosePressedBg;

        // Align NotificationCard enter/leave and stack-reposition transitions with Ant Design (200ms InOut);
        // DesignToken.NormalizeFinalBehavior() still zeros durations when EnableMotion is false.
        var antMotionDurationMid       = TimeSpan.FromMilliseconds(global.MotionBase + global.MotionUnit * 2);
        global.MotionDurationMid       = antMotionDurationMid;
        global.StateTransitionDuration = antMotionDurationMid;
        global.MotionEaseInOut         = new SplineEasing(0.645, 0.045, 0.355, 1.0);

        var balloonShadow = isDark
            ? new BoxShadows(new BoxShadow { OffsetX = 0, OffsetY = 8, Blur = 32, Color = Color.FromArgb(0x66, 0, 0, 0) })
            : new BoxShadows(new BoxShadow { OffsetX = 0, OffsetY = 6, Blur = 20, Color = Color.FromArgb(0x78, 0x91, 0x91, 0x91) });

        token.RestingShadows     = balloonShadow;
        token.InformationShadows = balloonShadow;
        token.SuccessShadows     = balloonShadow;
        token.WarningShadows     = balloonShadow;
        token.ErrorShadows       = balloonShadow;

        token.NotificationPadding         = new Thickness(12, 10, 12, 10);
        token.NotificationBg              = balloonBg;
        token.NotificationBorderThickness = new Thickness(global.LineWidth);
        token.NotificationBorderColor     = balloonBorder;

        token.InformationBg                  = balloonBg;
        token.InformationBorderColor         = balloonBorder;
        token.InformationIconColor           = infoIcon;
        token.InformationTitleColor          = balloonTitle;
        token.InformationDescriptionColor    = balloonDescription;
        token.InformationCloseIconColor      = balloonClose;
        token.InformationCloseIconHoverColor = balloonCloseHover;

        token.SuccessBg                  = balloonBg;
        token.SuccessBorderColor         = balloonBorder;
        token.SuccessIconColor           = successIcon;
        token.SuccessTitleColor          = balloonTitle;
        token.SuccessDescriptionColor    = balloonDescription;
        token.SuccessCloseIconColor      = balloonClose;
        token.SuccessCloseIconHoverColor = balloonCloseHover;

        token.WarningBg                  = balloonBg;
        token.WarningBorderColor         = balloonBorder;
        token.WarningIconColor           = warningIcon;
        token.WarningTitleColor          = balloonTitle;
        token.WarningDescriptionColor    = balloonDescription;
        token.WarningCloseIconColor      = balloonClose;
        token.WarningCloseIconHoverColor = balloonCloseHover;

        token.ErrorBg                  = balloonBg;
        token.ErrorBorderColor         = balloonBorder;
        token.ErrorIconColor           = errorIcon;
        token.ErrorTitleColor          = balloonTitle;
        token.ErrorDescriptionColor    = balloonDescription;
        token.ErrorCloseIconColor      = balloonClose;
        token.ErrorCloseIconHoverColor = balloonCloseHover;

        token.NotificationIconSize          = global.IconSizeLG;
        token.NotificationCloseButtonSize   = global.ControlHeightXS;
        token.NotificationSectionSpacing    = marginXXS;
        token.NotificationActionsMargin     = new Thickness(0, marginXS, 0, 0);
        var closeTopOffset = Math.Max(0, 10 + Math.Round((global.FontHeightLG - token.NotificationCloseButtonSize) / 2.0));
        token.NotificationCloseButtonMargin = new Thickness(0, closeTopOffset, 12, 0);
        token.NotificationTitlePadding      = new Thickness(0, 0, token.NotificationCloseButtonSize + marginXS, 0);

        token.NotificationProgressHeight  = 2;
        token.NotificationProgressTrackBg = balloonCloseHoverBg;
        token.NotificationProgressMargin  = new Thickness(
            global.BorderRadiusLG.TopLeft, 0,
            global.BorderRadiusLG.TopRight, 0);
        token.NotificationProgressBg = new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0.5, RelativeUnit.Relative),
            EndPoint   = new RelativePoint(1, 0.5, RelativeUnit.Relative),
            GradientStops = new GradientStops
            {
                new() { Color = global.ColorPrimaryBorderHover, Offset = 0 },
                new() { Color = global.ColorPrimary, Offset = 1 }
            }
        }.ToImmutable();

        token.NotificationWidth        = 360;
        token.NotificationIconMargin   = new Thickness(0, 0, marginXS, 0);
        token.NotificationTopMargin    = new Thickness(marginMD, marginMD, marginMD, 0);
        token.NotificationBottomMargin = new Thickness(marginMD, 0, marginMD, marginMD);
    }
}
