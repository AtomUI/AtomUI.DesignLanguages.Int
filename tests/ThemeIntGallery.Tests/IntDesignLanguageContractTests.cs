using System.Collections.Specialized;
using System.Reflection;
using AtomUI;
using AtomUI.Animations;
using AtomUI.Controls;
using AtomUI.Controls.Themes.Int;
using AtomUI.DesignLanguages.Int;
using AtomUI.Desktop.Controls;
using AtomUI.Desktop.Controls.DesignTokens;
using AtomUI.Desktop.Controls.Themes.Int;
using AtomUI.Theme;
using AtomUI.Theme.Configuration;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using AtomUI.Theme.Resources;
using AtomUI.Theme.Schema;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Animation.Easings;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Rendering.Composition;
using Avalonia.Threading;
using Avalonia.VisualTree;
using DesktopPopup = AtomUI.Desktop.Controls.Popup;
using DesktopWindow = AtomUI.Desktop.Controls.Window;

namespace ThemeIntGallery.Tests;

/// <summary>
/// Verifies the design language contract for <see cref="IntLanguage"/>
/// and all four value packages (2 + 112 + 4 + 1 = 119 control token rules) across all 4 declared variants:
/// Default × {Light, Dark} × {Default, Compact} × Desktop.
/// </summary>
public sealed class IntDesignLanguageContractTests
{
    private static readonly DesignVariant[] AllVariants =
    [
        new(IntStyles.Default, ThemeAppearance.Light, DesignDensity.Default, DesignIdiom.Desktop),
        new(IntStyles.Default, ThemeAppearance.Light, DesignDensity.Compact, DesignIdiom.Desktop),
        new(IntStyles.Default, ThemeAppearance.Dark,  DesignDensity.Default, DesignIdiom.Desktop),
        new(IntStyles.Default, ThemeAppearance.Dark,  DesignDensity.Compact, DesignIdiom.Desktop)
    ];

    private static readonly Assembly[] ValuePackageAssemblies =
    [
        typeof(IntCommonControlsExtensions).Assembly,
        typeof(IntDesktopControlsExtensions).Assembly,
        typeof(IntDesktopColorPickerExtensions).Assembly,
        typeof(IntDesktopDataGridExtensions).Assembly
    ];

    private static readonly Assembly[] ControlPackageAssemblies =
    [
        typeof(AvatarToken).Assembly,
        typeof(ButtonToken).Assembly,
        typeof(ColorPickerToken).Assembly,
        typeof(DataGridToken).Assembly
    ];

    [Fact]
    public void Identity_declares_valid_id_axes_and_default_seeds()
    {
        var language = new IntLanguage();

        language.Id.ShouldBe("Int");
        language.LanguageTokenType.ShouldBe(typeof(IntToken));

        var axes = language.Axes;
        axes.Styles.ShouldNotBeEmpty();
        axes.Styles.ShouldContain(axes.DefaultStyle);
        axes.DefaultStyle.ShouldBe(IntStyles.Default);
        axes.Densities.ShouldContain(DesignDensity.Default);
        axes.Densities.ShouldContain(DesignDensity.Compact);
        axes.Idioms.ShouldContain(DesignIdiom.Desktop);
        axes.AdjustableSeeds.Select(static d => d.Name).ShouldContain(nameof(DesignToken.ColorPrimary));

        language.DefaultThemeSeeds.ShouldContainKey(nameof(DesignToken.ColorPrimary));
        language.DefaultThemeSeeds[nameof(DesignToken.ColorPrimary)].ShouldBe("#3574F0");

        AvaloniaTestApp.EnsureInitialized();
        var themeManager = Application.Current!.GetThemeManager()!;
        themeManager.Languages.Count(static l => l.Id == "Int").ShouldBe(1);
    }

    [Fact]
    public void Value_packages_declare_design_language_theme_package_for_IntLanguage()
    {
        ValuePackageAssemblies.Length.ShouldBe(4);
        foreach (var assembly in ValuePackageAssemblies)
        {
            var attribute = assembly.GetCustomAttribute<DesignLanguageThemePackageAttribute>();
            attribute.ShouldNotBeNull($"Assembly '{assembly.GetName().Name}' must declare [DesignLanguageThemePackage(typeof(IntLanguage))].");
            attribute.LanguageType.ShouldBe(typeof(IntLanguage));
        }
    }

    [Fact]
    public void Value_packages_cover_all_119_terminal_control_tokens_with_zero_gaps_or_duplicates()
    {
        var expectedControlTokens = ControlPackageAssemblies
            .SelectMany(static asm => asm.GetTypes())
            .Where(static t => !t.IsAbstract && typeof(AbstractControlDesignToken).IsAssignableFrom(t))
            .Distinct()
            .OrderBy(static t => t.FullName, StringComparer.Ordinal)
            .ToArray();

        expectedControlTokens.Length.ShouldBe(119);

        var rulePairs = DiscoverAllControlRules();
        rulePairs.Length.ShouldBe(119);

        var coveredControlTokens = rulePairs.Select(static r => r.ControlTokenType).ToArray();
        coveredControlTokens.Distinct().Count().ShouldBe(119);

        var missing = expectedControlTokens.Except(coveredControlTokens).Select(static t => t.Name).ToArray();
        missing.ShouldBeEmpty();
    }

    [Fact]
    public void LanguageComplete_GlobalComplete_and_ControlComplete_write_every_derived_token_across_all_4_variants()
    {
        var language = new IntLanguage();
        var intTokenProps = GetWritableTokenProperties(typeof(IntToken));
        // Core supplies WindowFrameShadows before calling the language. Verify it through compiled resources below.
        var derivedGlobals = GlobalTokenSchema.Tokens
            .Where(static d => d.Stage is TokenStage.Map or TokenStage.Alias)
            .Where(static d => d.Name != nameof(DesignToken.WindowFrameShadows))
            .ToArray();
        var controlRules = DiscoverAllControlRules();

        foreach (var variant in AllVariants)
        {
            // 1. LanguageComplete (two-sample prefill on IntToken)
            var langA = RunDeriveLanguageWithPrefill(language, variant, intTokenProps, firstSample: true);
            var langB = RunDeriveLanguageWithPrefill(language, variant, intTokenProps, firstSample: false);
            foreach (var prop in intTokenProps)
            {
                var a = prop.GetValue(langA);
                var b = prop.GetValue(langB);
                a.ShouldNotBeNull($"IntToken.{prop.Name} was null in {variant}");
                ValuesEqual(a, b).ShouldBeTrue(
                    $"LanguageComplete failed: IntToken.{prop.Name} followed prefill value in {variant} (A={a}, B={b}).");
            }

            // 2. GlobalComplete (two-sample prefill on Map + Alias DesignTokens) + Pure check on IntToken
            var (globalA, pureLangBefore, pureLangAfter) = RunDeriveGlobalWithPrefill(language, variant, derivedGlobals, intTokenProps, firstSample: true);
            var (globalB, _, _) = RunDeriveGlobalWithPrefill(language, variant, derivedGlobals, intTokenProps, firstSample: false);

            foreach (var descriptor in derivedGlobals)
            {
                var a = descriptor.GetValue(globalA);
                var b = descriptor.GetValue(globalB);
                SameDescriptorValue(descriptor, a, b).ShouldBeTrue(
                    $"GlobalComplete failed: DesignToken.{descriptor.Name} followed prefill value in {variant} (A={a}, B={b}).");
            }

            for (var i = 0; i < intTokenProps.Length; i++)
            {
                ValuesEqual(pureLangBefore[i], pureLangAfter[i]).ShouldBeTrue(
                    $"Pure failed: DeriveGlobal mutated IntToken.{intTokenProps[i].Name} in {variant}.");
            }

            // 3. ControlComplete (two-sample prefill on all 119 control rules) + Pure check on IntToken
            var (baseGlobal, baseLang) = EvaluateLanguageAndGlobal(language, variant);
            var langBeforeSnapshot = CaptureValues(baseLang, intTokenProps);

            foreach (var (ruleType, controlTokenType) in controlRules)
            {
                var ownProps = GetWritableTokenProperties(controlTokenType);
                if (ownProps.Length == 0)
                {
                    continue;
                }

                var ruleInstance = Activator.CreateInstance(ruleType, nonPublic: true)!;

                var ownA = InvokeRuleWithPrefill(ruleInstance, controlTokenType, variant, baseLang, baseGlobal, ownProps, firstSample: true);
                var ownB = InvokeRuleWithPrefill(ruleInstance, controlTokenType, variant, baseLang, baseGlobal, ownProps, firstSample: false);

                foreach (var prop in ownProps)
                {
                    var a = prop.GetValue(ownA);
                    var b = prop.GetValue(ownB);
                    ValuesEqual(a, b).ShouldBeTrue(
                        $"ControlComplete failed: {controlTokenType.Name}.{prop.Name} followed prefill value in {variant} (A={a}, B={b}).");
                }

                // Pure check: rule must not mutate IntToken
                var langAfterSnapshot = CaptureValues(baseLang, intTokenProps);
                for (var i = 0; i < intTokenProps.Length; i++)
                {
                    ValuesEqual(langBeforeSnapshot[i], langAfterSnapshot[i]).ShouldBeTrue(
                        $"Pure failed: {ruleType.Name} mutated IntToken.{intTokenProps[i].Name} in {variant}.");
                }
            }
        }
    }

    [Theory]
    [InlineData(ThemeAppearance.Light)]
    [InlineData(ThemeAppearance.Dark)]
    public void Window_frame_shadow_follows_compiled_defaults_and_overrides(ThemeAppearance appearance)
    {
        const string globalOverride = "0 2 9 0 #34000000";
        const string windowOverride = "0 3 12 0 #45000000";
        var defaultShadow = BoxShadows.Parse("0 6 16 0 #1A000000, 0 3 6 -4 #1F000000, 0 9 28 8 #12000000");
        var cases = new (string? Global, string? Window)[]
        {
            (null, null), (globalOverride, null), (globalOverride, windowOverride),
            (globalOverride, "none"), ("none", null), (null, null)
        };

        AvaloniaTestApp.EnsureInitialized();
        var probe = new Border();
        var scope = new ThemeConfigProvider { Child = probe };
        var host = new Avalonia.Controls.Window { Content = scope };
        BoxShadows? titleBarShadow = null;
        BoxShadows? popupRootShadow = null;
        BoxShadows? popupOverlayShadow = null;

        try
        {
            host.Show();
            foreach (var (global, window) in cases)
            {
                var config = new ThemeConfigBuilder().WithLanguage("Int").WithAppearance(appearance);
                if (global is not null)
                {
                    config.WithToken(nameof(DesignToken.WindowFrameShadows), global);
                }
                if (window is not null)
                {
                    config.WithControl(WindowTokens.Identity, new ControlThemeConfigBuilder()
                        .WithToken(nameof(WindowToken.FrameShadows), window).Build());
                }

                scope.Config = config.Build();
                Dispatcher.UIThread.RunJobs();
                var windowTokens = ControlTokenAccessor.Capture<DesktopWindow>(probe);
                var popupTokens = ControlTokenAccessor.Capture<DesktopPopup>(probe);
                var appliedGlobal = windowTokens.GetGlobal<BoxShadows>(SharedTokenKind.WindowFrameShadows);
                var appliedFrame = windowTokens.GetOwn<BoxShadows, WindowTokenKind>(WindowTokenKind.FrameShadows);
                var currentTitleBar = windowTokens.GetOwn<BoxShadows, WindowTokenKind>(WindowTokenKind.FullscreenPopoverShadows);
                var currentPopupRoot = popupTokens.GetOwn<BoxShadows, PopupTokenKind>(PopupTokenKind.PopupRootShadow);
                var currentPopupOverlay = popupTokens.GetOwn<BoxShadows, PopupTokenKind>(PopupTokenKind.OverlayHostShadow);

                ValuesEqual(appliedGlobal, global is null ? defaultShadow : BoxShadows.Parse(global))
                    .ShouldBeTrue($"{appearance}, global={global ?? "default"}: got {appliedGlobal}");
                ValuesEqual(appliedFrame, window is null ? appliedGlobal : BoxShadows.Parse(window))
                    .ShouldBeTrue($"{appearance}, global={global ?? "default"}, window={window ?? "default"}: got {appliedFrame}");
                ValuesEqual(currentTitleBar, titleBarShadow ??= currentTitleBar).ShouldBeTrue();
                ValuesEqual(currentPopupRoot, popupRootShadow ??= currentPopupRoot).ShouldBeTrue();
                ValuesEqual(currentPopupOverlay, popupOverlayShadow ??= currentPopupOverlay).ShouldBeTrue();
            }
        }
        finally
        {
            host.Close();
            Dispatcher.UIThread.RunJobs();
        }
    }

    [Fact]
    public void Deterministic_and_cross_variant_purity_hold_for_all_4_variants()
    {
        var language = new IntLanguage();
        var intTokenProps = GetWritableTokenProperties(typeof(IntToken));
        var firstSnapshots = new Dictionary<DesignVariant, (object?[] Global, object?[] Lang)>();

        foreach (var variant in AllVariants)
        {
            var (g1, l1) = EvaluateLanguageAndGlobal(language, variant);
            var (g2, l2) = EvaluateLanguageAndGlobal(language, variant);

            var snapG1 = GlobalTokenSchema.Tokens.Select(d => d.GetValue(g1)).ToArray();
            var snapG2 = GlobalTokenSchema.Tokens.Select(d => d.GetValue(g2)).ToArray();
            var snapL1 = CaptureValues(l1, intTokenProps);
            var snapL2 = CaptureValues(l2, intTokenProps);

            for (var i = 0; i < GlobalTokenSchema.Tokens.Count; i++)
            {
                SameDescriptorValue(GlobalTokenSchema.Tokens[i], snapG1[i], snapG2[i])
                    .ShouldBeTrue($"Deterministic failed for global {GlobalTokenSchema.Tokens[i].Name} in {variant}");
            }

            for (var i = 0; i < intTokenProps.Length; i++)
            {
                ValuesEqual(snapL1[i], snapL2[i])
                    .ShouldBeTrue($"Deterministic failed for IntToken.{intTokenProps[i].Name} in {variant}");
            }

            firstSnapshots[variant] = (snapG1, snapL1);
        }

        // Re-evaluate every variant after all other variants have been compiled in between
        foreach (var variant in AllVariants)
        {
            var (g, l) = EvaluateLanguageAndGlobal(language, variant);
            var snapG = GlobalTokenSchema.Tokens.Select(d => d.GetValue(g)).ToArray();
            var snapL = CaptureValues(l, intTokenProps);

            for (var i = 0; i < GlobalTokenSchema.Tokens.Count; i++)
            {
                SameDescriptorValue(GlobalTokenSchema.Tokens[i], firstSnapshots[variant].Global[i], snapG[i])
                    .ShouldBeTrue($"Cross-variant Pure failed for global {GlobalTokenSchema.Tokens[i].Name} in {variant}");
            }

            for (var i = 0; i < intTokenProps.Length; i++)
            {
                ValuesEqual(firstSnapshots[variant].Lang[i], snapL[i])
                    .ShouldBeTrue($"Cross-variant Pure failed for IntToken.{intTokenProps[i].Name} in {variant}");
            }
        }
    }

    [Fact]
    public void Readable_and_Int_visual_invariants_hold_across_all_4_variants_and_custom_ColorPrimary()
    {
        var language = new IntLanguage();

        foreach (var variant in AllVariants)
        {
            var (global, lang) = EvaluateLanguageAndGlobal(language, variant);

            // Body text contrast >= 4.5:1 (WCAG AA) and text on solid primary >= 3.0:1 (AtomUI TextOnSolid)
            var containerBg = CompositeOverOpaque(global.ColorBgContainer, variant.IsDark ? Colors.Black : Colors.White);
            var bodyContrast = ComputeContrastRatio(global.ColorText, containerBg);
            bodyContrast.ShouldBeGreaterThanOrEqualTo(4.5,
                $"Body contrast failed in {variant}: {global.ColorText} on {containerBg} = {bodyContrast:F2}");

            var primaryBg = CompositeOverOpaque(global.ColorPrimary, containerBg);
            var solidContrast = ComputeContrastRatio(global.ColorTextLightSolid, primaryBg);
            solidContrast.ShouldBeGreaterThanOrEqualTo(3.0,
                $"Primary solid contrast failed in {variant}: {global.ColorTextLightSolid} on {primaryBg} = {solidContrast:F2}");

            // Core JetBrains Int UI geometric & visual invariants (Figma 305:26005, 733:46971, 7990:79465)
            global.FontSize.ShouldBe(13);
            global.FontSizeSM.ShouldBe(12);
            global.ControlHeight.ShouldBe(variant.Density == DesignDensity.Compact ? 24 : 28);
            global.BorderRadius.ShouldBe(new CornerRadius(4));
            global.BorderRadiusLG.ShouldBe(new CornerRadius(variant.Density == DesignDensity.Compact ? 6 : 8));
            global.LineWidth.ShouldBe(1);
            global.LineWidthFocus.ShouldBe(2);
            global.ControlOutlineWidth.ShouldBe(1);
            global.ColorControlOutline.ShouldBe(lang.FocusOutlineColor);
            global.InputActiveShadow.Count.ShouldBe(1);
            global.InputActiveShadow[0].Spread.ShouldBe(1);
            global.InputActiveShadow[0].Color.ShouldBe(lang.FocusOutlineColor);
            global.EnableMotion.ShouldBeFalse();
            global.EnableInteractionEffect.ShouldBeFalse();
            global.StateTransitionDuration.ShouldBe(TimeSpan.FromMilliseconds(80));
            global.MotionDurationEnter.ShouldBe(TimeSpan.FromMilliseconds(140));
            global.MotionDurationLeave.ShouldBe(TimeSpan.FromMilliseconds(100));
            language.GetInteractionEffect(null, in variant).ShouldBe(InteractionEffect.None);
            language.MotionScheme.ShouldNotBeNull();
            foreach (var slot in new[]
                     {
                         MotionSlot.DialogOpen, MotionSlot.DialogClose,
                         MotionSlot.SelectOpen, MotionSlot.SelectClose,
                         MotionSlot.DropdownOpen, MotionSlot.DropdownClose,
                         MotionSlot.PopoverOpen, MotionSlot.PopoverClose,
                         MotionSlot.TooltipOpen, MotionSlot.TooltipClose
                     })
            {
                language.MotionScheme!.TryGetMotion(slot, in variant, out var motion).ShouldBeTrue(slot.ToString());
                motion.ShouldNotBeNull(slot.ToString());
            }

            foreach (var slot in new[]
                     {
                         MotionSlot.MessageEnter, MotionSlot.MessageLeave,
                         MotionSlot.NotificationEnter, MotionSlot.NotificationLeave
                     })
            {
                language.MotionScheme!.TryGetMotion(slot, in variant, out var motion).ShouldBeFalse(slot.ToString());
                motion.ShouldBeNull(slot.ToString());
            }
            lang.FocusOutlineWidth.ShouldBe(2.0);
            lang.TabUnderlineHeight.ShouldBe(3.0);
            lang.BlueSelectionBg.ShouldNotBe(lang.BlueSelectionInactiveBg);
            lang.FontFamilyCode.ShouldNotBeNull();
            lang.FontFamilyCode!.Name.ShouldContain("JetBrains Mono");

            // Custom ColorPrimary derivation (#52C41A) must re-derive ramp and preserve readability
            var customSeed = new DesignToken();
            var customLang = new IntToken();
            language.DefineSeeds(variant, customSeed, customLang);
            customSeed.ColorPrimary = Color.Parse("#52C41A");
            language.DeriveLanguage(variant, customSeed, customLang);
            language.DeriveGlobal(new TokenEvaluationContext<IntToken>(variant, customLang), customSeed);

            customSeed.ColorPrimary.ShouldNotBe(global.ColorPrimary);
            customLang.BlueAccent.ShouldNotBe(lang.BlueAccent);
            var customPrimaryBg = CompositeOverOpaque(customSeed.ColorPrimary, containerBg);
            ComputeContrastRatio(customSeed.ColorTextLightSolid, customPrimaryBg)
                .ShouldBeGreaterThanOrEqualTo(3.0, $"Custom primary contrast failed in {variant}");
        }
    }

    [Theory]
    [InlineData("#14B8A6", "#147F73", "#88CFC7")]
    [InlineData("#06B6D4", "#0B7D91", "#7ECDDA")]
    public void DarkCyanAndTealUseWhiteOnTheirOwnSolidRamp(string brand, string solid, string accent)
    {
        var language = new IntLanguage();
        foreach (var variant in AllVariants.Where(value => value.IsDark))
        {
            var token = new DesignToken();
            var languageToken = new IntToken();
            language.DefineSeeds(variant, token, languageToken);
            token.ColorPrimary = Color.Parse(brand);
            language.DeriveLanguage(variant, token, languageToken);
            language.DeriveGlobal(new TokenEvaluationContext<IntToken>(variant, languageToken), token);

            token.ColorPrimary.ShouldBe(Color.Parse(solid));
            token.ColorTextLightSolid.ShouldBe(Colors.White);
            languageToken.BlueAccent.ShouldBe(Color.Parse(accent));
            ComputeContrastRatio(token.ColorPrimaryText, token.ColorBgContainer).ShouldBeGreaterThanOrEqualTo(4.5);

            var normal = ComputeContrastRatio(Colors.White, token.ColorPrimary);
            var hover = ComputeContrastRatio(Colors.White, token.ColorPrimaryHover);
            var pressed = ComputeContrastRatio(Colors.White, token.ColorPrimaryActive);
            normal.ShouldBeGreaterThanOrEqualTo(4.5);
            hover.ShouldBeGreaterThan(normal);
            pressed.ShouldBeGreaterThan(hover);
            (pressed / normal).ShouldBeLessThan(1.35);
        }
    }

    [Fact]
    public async Task ThemeManager_and_ThemeConfigProvider_support_Int_variants_custom_seeds_and_local_scope_isolation()
    {
        AvaloniaTestApp.EnsureInitialized();
        var themeManager = Application.Current!.GetThemeManager()!;

        var ct = TestContext.Current.CancellationToken;
        try
        {
            // Verify default Int theme applies cleanly in Light & Dark, Default & Compact
            foreach (var appearance in new[] { ThemeAppearance.Light, ThemeAppearance.Dark })
            {
                foreach (var density in new[] { DesignDensity.Default, DesignDensity.Compact })
                {
                    var selection = ThemeSelection.Of<IntLanguage>()
                        .WithAppearance(appearance)
                        .WithDensity(density);
                    var result = await themeManager.ApplyAsync(selection, ct);
                    result.Exception.ShouldBeNull($"{appearance}/{density}");
                    result.State.ShouldNotBeNull($"{appearance}/{density}");
                    themeManager.CurrentTheme.ShouldNotBeNull();
                    themeManager.CurrentTheme!.Language.ShouldBe("Int");
                    themeManager.CurrentTheme.Variant.Appearance.ShouldBe(appearance);
                    themeManager.CurrentTheme.Variant.Density.ShouldBe(density);
                }
            }

            // Verify custom ColorPrimary seed applies through ThemeSelection
            var greenResult = await themeManager.ApplyAsync(
                ThemeSelection.Of<IntLanguage>()
                    .WithAppearance(ThemeAppearance.Light)
                    .WithDensity(DesignDensity.Default)
                    .WithSeed(nameof(DesignToken.ColorPrimary), "#52C41A"),
                ct);
            greenResult.Exception.ShouldBeNull();
            greenResult.State.ShouldNotBeNull();

            // Verify ThemeConfigProvider local scope isolates explicit override without leaking to sibling outside
            // and automatically propagates scoped ColorText to plain TextBlock without manual TextElement.Foreground patches
            var outerButton = new AtomUI.Desktop.Controls.Button { Content = "Outer" };
            var outerSwitch = new AtomUI.Desktop.Controls.ToggleSwitch();
            var outerCombo = new AtomUI.Desktop.Controls.ComboBox();
            var outerProgress = new AtomUI.Desktop.Controls.ProgressBar { Value = 50 };
            var outerDialog = new AtomUI.Desktop.Controls.Dialog();
            var outerDrawer = new AtomUI.Desktop.Controls.Drawer();
            var outerSkeleton = new AtomUI.Desktop.Controls.Skeleton { IsActive = true };
            var innerButton = new AtomUI.Desktop.Controls.Button { Content = "Inner" };
            var innerPlainText = new Avalonia.Controls.TextBlock { Text = "Dark Scoped Text" };
            var scopedConfig = new ThemeConfigBuilder()
                .WithLanguage("Int")
                .WithAppearance(ThemeAppearance.Dark)
                .WithToken(nameof(DesignToken.BorderRadius), "6")
                .Build();

            var provider = new ThemeConfigProvider
            {
                Config = scopedConfig,
                Child  = new StackPanel { Children = { innerButton, innerPlainText } }
            };

            var host = new Avalonia.Controls.Window
            {
                Width   = 400,
                Height  = 200,
                Content = new StackPanel
                {
                    Children =
                    {
                        outerButton, outerSwitch, outerCombo, outerProgress, outerDialog, outerDrawer, outerSkeleton,
                        provider
                    }
                }
            };
            try
            {
                host.Show();
                Dispatcher.UIThread.RunJobs();
                host.UpdateLayout();

                outerButton.Bounds.Height.ShouldBeGreaterThan(0);
                innerButton.Bounds.Height.ShouldBeGreaterThan(0);
                (innerPlainText.Foreground as ISolidColorBrush)?.Color.ShouldBe(Color.Parse("#DFE1E5"));
                themeManager.CurrentTheme!.Variant.Appearance.ShouldBe(ThemeAppearance.Light);

                // Verify global EnableMotion is false by default for Int UI and propagates to UI transition controls
                outerButton.TryFindResource(AtomUI.Theme.Resources.SharedTokenKind.EnableMotion, outerButton.ActualThemeVariant, out var enableMotionVal).ShouldBeTrue();
                enableMotionVal.ShouldBe(false);
                outerButton.IsMotionEnabled.ShouldBeFalse();
                outerButton.IsInteractionEffectEnabled.ShouldBeFalse();
                outerSwitch.IsMotionEnabled.ShouldBeFalse();
                outerCombo.IsMotionEnabled.ShouldBeFalse();
                outerProgress.IsMotionEnabled.ShouldBeFalse();
                outerDialog.IsMotionEnabled.ShouldBeFalse();
                outerDrawer.IsMotionEnabled.ShouldBeFalse();
                outerSkeleton.MotionDuration.ShouldBeGreaterThan(TimeSpan.Zero);
                innerButton.IsMotionEnabled.ShouldBeFalse();
            }
            finally
            {
                host.Close();
                Dispatcher.UIThread.RunJobs();
            }

            // Verify Int UI control parity for ToggleSwitch, Segmented, and Separator.
            var lightDefault = new DesignVariant(IntStyles.Default, ThemeAppearance.Light, DesignDensity.Default, DesignIdiom.Desktop);
            var (lightGlobal, lightLang) = EvaluateLanguageAndGlobal(new IntLanguage(), lightDefault);
            var controlRules = DiscoverAllControlRules().ToDictionary(static r => r.ControlTokenType, static r => r.RuleType);

            var toggleToken = (ToggleSwitchToken)InvokeRuleWithPrefill(
                Activator.CreateInstance(controlRules[typeof(ToggleSwitchToken)], nonPublic: true)!,
                typeof(ToggleSwitchToken), lightDefault, lightLang, lightGlobal,
                GetWritableTokenProperties(typeof(ToggleSwitchToken)), firstSample: true);
            toggleToken.TrackCornerRadius.ShouldBe(new CornerRadius(3));
            toggleToken.HandleCornerRadius.ShouldBe(new CornerRadius(2));
            toggleToken.TrackMinWidth.ShouldBe(53.0);

            var segmentedToken = (SegmentedToken)InvokeRuleWithPrefill(
                Activator.CreateInstance(controlRules[typeof(SegmentedToken)], nonPublic: true)!,
                typeof(SegmentedToken), lightDefault, lightLang, lightGlobal,
                GetWritableTokenProperties(typeof(SegmentedToken)), firstSample: true);
            segmentedToken.TrackBorderThickness.ShouldBe(new Thickness(1));
            segmentedToken.ItemSelectedBorderThickness.ShouldBe(new Thickness(1));
            segmentedToken.TrackBorderColor.ShouldBe(Color.Parse("#C9CCD6"));
            segmentedToken.ItemSelectedBorderColor.ShouldBe(Color.Parse("#C9CCD6"));

            var separatorToken = (SeparatorToken)InvokeRuleWithPrefill(
                Activator.CreateInstance(controlRules[typeof(SeparatorToken)], nonPublic: true)!,
                typeof(SeparatorToken), lightDefault, lightLang, lightGlobal,
                GetWritableTokenProperties(typeof(SeparatorToken)), firstSample: true);
            separatorToken.VerticalMarginBlock.ShouldBe(new Thickness(0, 3));

            // Verify Int UI compact desktop density for Calendar and DateViewer across Default and Compact
            var lightCompact = new DesignVariant(IntStyles.Default, ThemeAppearance.Light, DesignDensity.Compact, DesignIdiom.Desktop);
            var (compactGlobal, compactLang) = EvaluateLanguageAndGlobal(new IntLanguage(), lightCompact);

            var calendarDefault = (CalendarToken)InvokeRuleWithPrefill(
                Activator.CreateInstance(controlRules[typeof(CalendarToken)], nonPublic: true)!,
                typeof(CalendarToken), lightDefault, lightLang, lightGlobal,
                GetWritableTokenProperties(typeof(CalendarToken)), firstSample: true);
            calendarDefault.MiniContentHeight.ShouldBe(208.0);
            calendarDefault.YearControlWidth.ShouldBe(74.0);
            calendarDefault.MonthControlWidth.ShouldBe(64.0);

            var calendarCompact = (CalendarToken)InvokeRuleWithPrefill(
                Activator.CreateInstance(controlRules[typeof(CalendarToken)], nonPublic: true)!,
                typeof(CalendarToken), lightCompact, compactLang, compactGlobal,
                GetWritableTokenProperties(typeof(CalendarToken)), firstSample: true);
            calendarCompact.MiniContentHeight.ShouldBe(172.0);

            var dateViewerDefault = (DateViewerToken)InvokeRuleWithPrefill(
                Activator.CreateInstance(controlRules[typeof(DateViewerToken)], nonPublic: true)!,
                typeof(DateViewerToken), lightDefault, lightLang, lightGlobal,
                GetWritableTokenProperties(typeof(DateViewerToken)), firstSample: true);
            dateViewerDefault.PanelWidth.ShouldBe(248.0);
            dateViewerDefault.CellRowHeight.ShouldBe(32.0);

            var dateViewerCompact = (DateViewerToken)InvokeRuleWithPrefill(
                Activator.CreateInstance(controlRules[typeof(DateViewerToken)], nonPublic: true)!,
                typeof(DateViewerToken), lightCompact, compactLang, compactGlobal,
                GetWritableTokenProperties(typeof(DateViewerToken)), firstSample: true);
            dateViewerCompact.PanelWidth.ShouldBe(198.0);
            dateViewerCompact.CellRowHeight.ShouldBe(26.0);
        }
        finally
        {
            await themeManager.ApplyAsync(
                ThemeSelection.Of<IntLanguage>()
                    .WithAppearance(ThemeAppearance.Light)
                    .WithDensity(DesignDensity.Default),
                ct);
            Dispatcher.UIThread.RunJobs();
        }
    }

    [Fact]
    public void Upstream_6_3_1_control_fixes_hold_for_ColorPicker_ProgressBar_Spin_and_Button_loading()
    {
        AvaloniaTestApp.EnsureInitialized();

        // P0-7: Small ColorPicker text vertically aligned with color swatch (no hardcoded ControlHeightXS)
        var smallPicker = new AtomUI.Desktop.Controls.ColorPicker
        {
            SizeType      = CustomizableSizeType.Small,
            IsTextVisible = true,
            Value         = Color.Parse("#3574F0")
        };

        // P0-8: ProgressBar & CircleProgress Value=100 Status=Success show green checkmark icon
        var successBar = new AtomUI.Desktop.Controls.ProgressBar
        {
            Value  = 100,
            Status = ProgressStatus.Success,
            Width  = 240
        };
        var successCircle = new CircleProgress
        {
            Value    = 100,
            Status   = ProgressStatus.Success,
            SizeType = SizeType.Small
        };

        // P0-9 & P0-11: Default Int (EnableMotion = false) keeps all functional activity animations active with
        // positive cycles while UI transitions stay off; opting into EnableMotion = true re-enables transitions.
        var optInSpin = new Spin { IsSpinning = true, SizeType = CustomizableSizeType.Middle };
        var optInScope = new ThemeConfigProvider
        {
            Config = new ThemeConfigBuilder()
                .WithLanguage("Int")
                .WithAppearance(ThemeAppearance.Light)
                .WithToken(nameof(DesignToken.EnableMotion), "true")
                .Build(),
            Child = optInSpin
        };
        var defaultIntSpin = new Spin { IsSpinning = true, SizeType = CustomizableSizeType.Middle };
        var defaultIntIndeterminateBar = new AtomUI.Desktop.Controls.ProgressBar { IsIndeterminate = true, Width = 240 };
        var defaultIntLoadingSwitch = new AtomUI.Desktop.Controls.ToggleSwitch { IsLoading = true };
        var defaultIntSkeleton = new AtomUI.Desktop.Controls.Skeleton { IsActive = true, IsLoading = true, IsShowParagraph = true };
        var defaultIntCarousel = new AtomUI.Desktop.Controls.Carousel
        {
            IsAutoPlay    = true,
            AutoPlaySpeed = TimeSpan.FromSeconds(3),
            Width         = 200,
            Height        = 60,
            ItemsSource   = new[] { "Slide 1", "Slide 2" }
        };

        // P0-10: Button loading icon matches IconWidth/IconHeight and rotates about exact center
        var smallBtn = new AtomUI.Desktop.Controls.Button { SizeType = CustomizableSizeType.Small, IsLoading = true, Content = "Checking..." };
        var midBtn   = new AtomUI.Desktop.Controls.Button { SizeType = CustomizableSizeType.Middle, IsLoading = true, Content = "Building..." };
        var largeBtn = new AtomUI.Desktop.Controls.Button { SizeType = CustomizableSizeType.Large, IsLoading = true, Content = "Large..." };

        var host = new Avalonia.Controls.Window
        {
            Width   = 600,
            Height  = 500,
            Content = new StackPanel
            {
                Spacing  = 12,
                Children =
                {
                    smallPicker, successBar, successCircle, optInScope,
                    defaultIntSpin, defaultIntIndeterminateBar, defaultIntLoadingSwitch, defaultIntSkeleton, defaultIntCarousel,
                    smallBtn, midBtn, largeBtn
                }
            }
        };

        try
        {
            host.Show();
            Dispatcher.UIThread.RunJobs();
            host.UpdateLayout();
            Dispatcher.UIThread.RunJobs();

            // Verify P0-7
            var colorText = smallPicker.GetVisualDescendants().OfType<Avalonia.Controls.TextBlock>().Single(t => t.Name == "PART_ColorText");
            var colorBlock = smallPicker.GetVisualDescendants().OfType<Control>().Single(c => c.Name == "PART_ColorIndicator");
            double.IsNaN(colorText.Height).ShouldBeTrue();
            var textTop = colorText.TranslatePoint(new Point(0, colorText.Bounds.Height / 2), smallPicker)!.Value.Y;
            var blockTop = colorBlock.TranslatePoint(new Point(0, colorBlock.Bounds.Height / 2), smallPicker)!.Value.Y;
            Math.Abs(textTop - blockTop).ShouldBeLessThan(1.0);
            smallPicker.OpenMotion.ShouldNotBeNull();
            smallPicker.CloseMotion.ShouldNotBeNull();

            // Verify P0-8
            foreach (var progress in new Control[] { successBar, successCircle })
            {
                var successIcon = progress.GetVisualDescendants().OfType<Control>().Single(c => c.Name == "PART_SuccessCompletedIconPresenter");
                var labelHost = progress.GetVisualDescendants().OfType<Control>().Single(c => c.Name == "PART_LayoutTransformControl");
                successIcon.IsVisible.ShouldBeTrue(progress.GetType().Name);
                labelHost.IsVisible.ShouldBeFalse(progress.GetType().Name);
            }

            // Verify P0-9 & P0-11: Default Int (EnableMotion = false) keeps functional animations running while transitions stay off
            var optInIndicator = optInSpin.GetVisualDescendants().OfType<SpinIndicator>().Single();
            optInSpin.IsMotionEnabled.ShouldBeTrue();
            optInIndicator.MotionDuration.ShouldBe(TimeSpan.FromMilliseconds(880));

            var defaultIntIndicator = defaultIntSpin.GetVisualDescendants().OfType<SpinIndicator>().Single();
            defaultIntSpin.IsMotionEnabled.ShouldBeFalse();
            defaultIntIndicator.MotionDuration.ShouldBe(TimeSpan.FromMilliseconds(880));

            defaultIntIndeterminateBar.IsMotionEnabled.ShouldBeFalse();
            defaultIntIndeterminateBar.IsIndeterminate.ShouldBeTrue();

            defaultIntLoadingSwitch.IsMotionEnabled.ShouldBeFalse();
            defaultIntLoadingSwitch.IsLoading.ShouldBeTrue();

            defaultIntSkeleton.IsActive.ShouldBeTrue();
            defaultIntSkeleton.MotionDuration.ShouldBe(TimeSpan.FromSeconds(1.4));

            defaultIntCarousel.IsMotionEnabled.ShouldBeFalse();
            defaultIntCarousel.IsAutoPlay.ShouldBeTrue();

            // Verify P0-10
            foreach (var (btn, expectedSize) in new[] { (smallBtn, 14.0), (midBtn, 16.0), (largeBtn, 20.0) })
            {
                var cp = btn.GetVisualDescendants().OfType<ContentPresenter>().Single(c => c.Name == "PART_LoadingIcon");
                var icon = cp.GetVisualDescendants().OfType<Icon>().Single();
                var visual = ElementComposition.GetElementVisual(icon);

                icon.Width.ShouldBe(expectedSize, btn.SizeType.ToString());
                icon.Height.ShouldBe(expectedSize, btn.SizeType.ToString());
                icon.Bounds.Size.ShouldBe(new Size(expectedSize, expectedSize), btn.SizeType.ToString());
                icon.DesiredSize.ShouldBe(new Size(expectedSize, expectedSize), btn.SizeType.ToString());
                visual.ShouldNotBeNull();
                visual!.CenterPoint.X.ShouldBe(expectedSize / 2.0, 0.01, btn.SizeType.ToString());
                visual.CenterPoint.Y.ShouldBe(expectedSize / 2.0, 0.01, btn.SizeType.ToString());
            }
        }
        finally
        {
            host.Close();
            Dispatcher.UIThread.RunJobs();
        }
    }

    [Fact]
    public void Upstream_6_3_1_P0_13_ComboBox_and_popup_inputs_preserve_focus_ring_without_flicker_under_EnableMotion()
    {
        AvaloniaTestApp.EnsureInitialized();

        var expectedFocusBlue = Color.Parse("#3574F0");

        var readOnlyCombo = new AtomUI.Desktop.Controls.ComboBox
        {
            Width         = 200,
            SelectedIndex = 0,
            ItemsSource   = new[] { "Int UI Light", "Int UI Dark", "High Contrast" }
        };

        var editableCombo = new AtomUI.Desktop.Controls.ComboBox
        {
            Width         = 200,
            IsEditable    = true,
            SelectedIndex = 0,
            ItemsSource   = new[] { "Int UI Light", "Int UI Dark", "High Contrast" }
        };

        var selectControl = new AtomUI.Desktop.Controls.Select
        {
            Width           = 200,
            PlaceholderText = "Select theme",
            OptionsSource   = new SelectOption[]
            {
                new() { Header = "Int UI Light" },
                new() { Header = "Int UI Dark" },
                new() { Header = "High Contrast" }
            }
        };

        var outsideInput = new LineEdit { Width = 200, Text = "Outside focus sink" };

        var motionScope = new ThemeConfigProvider
        {
            Config = new ThemeConfigBuilder()
                .WithLanguage("Int")
                .WithAppearance(ThemeAppearance.Light)
                .WithToken(nameof(DesignToken.EnableMotion), "true")
                .Build(),
            Child = new StackPanel
            {
                Margin   = new Thickness(24),
                Spacing  = 16,
                Children = { readOnlyCombo, editableCombo, selectControl, outsideInput }
            }
        };

        var host = new AtomUI.Desktop.Controls.Window
        {
            Width   = 640,
            Height  = 480,
            Content = motionScope
        };

        static Control FindInputFrame(Control owner) =>
            owner.GetVisualDescendants().OfType<Control>().Single(c => c.Name == "PART_AddOnDecoratedBox");

        static bool HasInputFocusWithin(Control frame) =>
            frame.Classes.Contains(":input-focus-within");

        static void AdvanceMotion(TopLevel window, int durationMs)
        {
            for (var i = 0; i < 2; i++)
            {
                Dispatcher.UIThread.RunJobs();
                window.UpdateLayout();
            }

            var elapsed = 0;
            while (elapsed < durationMs)
            {
                var step = Math.Min(25, durationMs - elapsed);
                Thread.Sleep(step);
                elapsed += step;
                AvaloniaHeadlessPlatform.ForceRenderTimerTick(1);
                Dispatcher.UIThread.RunJobs();
                window.UpdateLayout();
            }
        }

        try
        {
            host.Show();
            AdvanceMotion(host, 40);

            readOnlyCombo.IsMotionEnabled.ShouldBeTrue();
            editableCombo.IsMotionEnabled.ShouldBeTrue();
            selectControl.IsMotionEnabled.ShouldBeTrue();

            // 1. Read-only ComboBox (SelectedIndex = 0, EnableMotion = true):
            //    Clicking to open dropdown and clicking a ComboBoxItem to commit must never pulse
            //    :input-focus-within to false or reset the Int 2px #3574F0 focus ring / BoxShadow.
            var readOnlyFrame = FindInputFrame(readOnlyCombo);
            readOnlyCombo.Focus();
            // Advance past Int StateTransitionDuration (80ms) so focus ring reaches steady-state #3574F0
            AdvanceMotion(host, 140);

            HasInputFocusWithin(readOnlyFrame).ShouldBeTrue();
            ((readOnlyFrame as TemplatedControl)?.BorderBrush as ISolidColorBrush)?.Color.ShouldBe(expectedFocusBlue);
            var steadyShadow = readOnlyFrame.GetValue(Border.BoxShadowProperty);
            steadyShadow.Count.ShouldBe(1);
            steadyShadow[0].Color.ShouldBe(expectedFocusBlue);
            steadyShadow[0].Spread.ShouldBe(1);

            var readOnlyFocusDrops  = 0;
            var readOnlyBorderDrops = new List<Color?>();
            var readOnlyShadowDrops = new List<string>();
            ((INotifyCollectionChanged)readOnlyFrame.Classes).CollectionChanged += (_, _) =>
            {
                if (!HasInputFocusWithin(readOnlyFrame))
                {
                    readOnlyFocusDrops++;
                }
            };
            readOnlyFrame.PropertyChanged += (_, args) =>
            {
                if (args.Property == TemplatedControl.BorderBrushProperty)
                {
                    var color = (args.NewValue as ISolidColorBrush)?.Color;
                    if (color != expectedFocusBlue)
                    {
                        readOnlyBorderDrops.Add(color);
                    }
                }
                else if (args.Property == Border.BoxShadowProperty && args.NewValue is BoxShadows shadow)
                {
                    if (shadow.Count != 1 || shadow[0].Color != expectedFocusBlue)
                    {
                        readOnlyShadowDrops.Add(shadow.ToString());
                    }
                }
            };

            // Click ComboBox body to open dropdown and step across OpenMotion (140ms)
            var comboCenter = readOnlyCombo.TranslatePoint(
                new Point(readOnlyCombo.Bounds.Width / 2, readOnlyCombo.Bounds.Height / 2),
                host)!.Value;
            host.MouseDown(comboCenter, MouseButton.Left);
            host.MouseUp(comboCenter, MouseButton.Left);
            AdvanceMotion(host, 180);

            readOnlyCombo.IsDropDownOpen.ShouldBeTrue();
            HasInputFocusWithin(readOnlyFrame).ShouldBeTrue();
            readOnlyFocusDrops.ShouldBe(0);
            readOnlyBorderDrops.ShouldBeEmpty();
            readOnlyShadowDrops.ShouldBeEmpty();

            // Verify every realized ComboBoxItem has Focusable == false and click item #1 ("Int UI Dark")
            var popup = readOnlyCombo.GetVisualDescendants().OfType<AtomUI.Desktop.Controls.Popup>().Single(p => p.Name == "PART_Popup");
            var popupItems = (popup.Child as Visual)?.GetVisualDescendants().OfType<AtomUI.Desktop.Controls.ComboBoxItem>().ToArray() ?? [];
            popupItems.Length.ShouldBe(3);
            popupItems.ShouldAllBe(static item => !item.Focusable);

            var secondItemCenter = popupItems[1].TranslatePoint(
                new Point(popupItems[1].Bounds.Width / 2, popupItems[1].Bounds.Height / 2),
                host);
            secondItemCenter.HasValue.ShouldBeTrue("Expected realized ComboBoxItem inside OverlayPopupHost.");
            host.MouseDown(secondItemCenter!.Value, MouseButton.Left);
            host.MouseUp(secondItemCenter.Value, MouseButton.Left);
            // Step across CloseMotion (100ms) + StateTransitionDuration (80ms)
            AdvanceMotion(host, 220);

            readOnlyCombo.SelectedIndex.ShouldBe(1);
            readOnlyCombo.IsDropDownOpen.ShouldBeFalse();
            HasInputFocusWithin(readOnlyFrame).ShouldBeTrue();
            readOnlyFocusDrops.ShouldBe(0);
            readOnlyBorderDrops.ShouldBeEmpty();
            readOnlyShadowDrops.ShouldBeEmpty();

            // Verify keyboard navigation while open (Down -> Enter) still works without losing focus
            readOnlyCombo.IsDropDownOpen = true;
            AdvanceMotion(host, 160);
            host.KeyPress(Key.Down, RawInputModifiers.None, PhysicalKey.ArrowDown, null);
            host.KeyPress(Key.Enter, RawInputModifiers.None, PhysicalKey.Enter, null);
            AdvanceMotion(host, 220);

            readOnlyCombo.SelectedIndex.ShouldBe(2);
            readOnlyCombo.IsDropDownOpen.ShouldBeFalse();
            HasInputFocusWithin(readOnlyFrame).ShouldBeTrue();
            readOnlyFocusDrops.ShouldBe(0);
            readOnlyBorderDrops.ShouldBeEmpty();
            readOnlyShadowDrops.ShouldBeEmpty();

            // 2. Editable ComboBox (SelectedIndex = 0, EnableMotion = true):
            //    Opening dropdown keeps :input-focus-within continuously true, and moving focus to an
            //    outside control closes cleanly without base PopupClosed stealing focus back.
            var editableFrame = FindInputFrame(editableCombo);
            editableCombo.Focus();
            AdvanceMotion(host, 140);
            HasInputFocusWithin(editableFrame).ShouldBeTrue();

            var editableFocusDropsWhileOpen = 0;
            var monitorEditableDrops = true;
            ((INotifyCollectionChanged)editableFrame.Classes).CollectionChanged += (_, _) =>
            {
                if (monitorEditableDrops && !HasInputFocusWithin(editableFrame))
                {
                    editableFocusDropsWhileOpen++;
                }
            };

            editableCombo.IsDropDownOpen = true;
            AdvanceMotion(host, 180);
            editableCombo.IsDropDownOpen.ShouldBeTrue();
            HasInputFocusWithin(editableFrame).ShouldBeTrue();
            editableFocusDropsWhileOpen.ShouldBe(0);

            // Focus moves outside while popup closes -> outsideInput must keep focus
            monitorEditableDrops = false;
            outsideInput.Focus();
            editableCombo.IsDropDownOpen = false;
            AdvanceMotion(host, 220);

            outsideInput.IsKeyboardFocusWithin.ShouldBeTrue();
            HasInputFocusWithin(editableFrame).ShouldBeFalse();

            // 3. Select (EnableMotion = true): opening and closing popup never pulses :input-focus-within false
            var selectFrame = FindInputFrame(selectControl);
            selectControl.Focus();
            AdvanceMotion(host, 140);
            HasInputFocusWithin(selectFrame).ShouldBeTrue();

            var selectFocusDrops = 0;
            ((INotifyCollectionChanged)selectFrame.Classes).CollectionChanged += (_, _) =>
            {
                if (!HasInputFocusWithin(selectFrame))
                {
                    selectFocusDrops++;
                }
            };

            selectControl.IsDropDownOpen = true;
            AdvanceMotion(host, 180);
            HasInputFocusWithin(selectFrame).ShouldBeTrue();
            selectControl.IsDropDownOpen = false;
            AdvanceMotion(host, 220);
            HasInputFocusWithin(selectFrame).ShouldBeTrue();
            selectFocusDrops.ShouldBe(0);
        }
        finally
        {
            host.Close();
            Dispatcher.UIThread.RunJobs();
        }
    }

    [Fact]
    public void Upstream_6_3_1_P0_14_DatePicker_derives_compact_panel_height_centers_week_header_and_aligns_embedded_TimeView()
    {
        AvaloniaTestApp.EnsureInitialized();

        static void Pump(AtomUI.Desktop.Controls.Window window)
        {
            for (var i = 0; i < 6; i++)
            {
                Dispatcher.UIThread.RunJobs();
                window.UpdateLayout();
                AvaloniaHeadlessPlatform.ForceRenderTimerTick(1);
            }

            Dispatcher.UIThread.RunJobs();
        }

        static Visual OpenPickerPopup(AtomUI.Desktop.Controls.Window window, Control picker)
        {
            Pump(window);
            var clickPoint = picker.TranslatePoint(
                new Point(picker.Bounds.Width * 0.35, picker.Bounds.Height * 0.5),
                window)!.Value;
            window.MouseDown(clickPoint, MouseButton.Left);
            window.MouseUp(clickPoint, MouseButton.Left);
            Pump(window);

            var popup = picker.GetVisualDescendants()
                .OfType<AtomUI.Desktop.Controls.Popup>()
                .Single(p => p.Name == "PART_Popup");
            popup.IsOpen.ShouldBeTrue();
            popup.Child.ShouldBeAssignableTo<Visual>();
            return (Visual)popup.Child!;
        }

        static (double ViewerWidth, double ViewerHeight, double TimeViewHeight, double TimeHeaderHeight, double TimeContainerExplicitHeight, double WeekHeaderHeight, double WeekHeaderTopGap, double WeekHeaderBottomGap, double FirstWeekTextMinHeight, double CellHostHeight, int CellRows)
            InspectPopup(string language, DesignDensity density, Control picker)
        {
            var scope = new ThemeConfigProvider
            {
                Config = new ThemeConfigBuilder()
                    .WithLanguage(language)
                    .WithAppearance(ThemeAppearance.Light)
                    .WithDensity(density)
                    .Build(),
                Child = new Border
                {
                    Padding = new Thickness(24),
                    Child   = picker
                }
            };

            var host = new AtomUI.Desktop.Controls.Window
            {
                Width   = 680,
                Height  = 520,
                Content = scope
            };

            try
            {
                host.Show();
                var popupChild = OpenPickerPopup(host, picker);

                var viewer = popupChild.GetVisualDescendants()
                    .FirstOrDefault(v => v.Name is "PART_DateViewer" or "PART_RangeDateViewer");
                var timeView = popupChild.GetVisualDescendants()
                    .FirstOrDefault(v => v.Name == "PART_TimeView");
                var timeHeader = popupChild.GetVisualDescendants()
                    .FirstOrDefault(v => v.Name == "PART_HeaderLayout");
                var timeContainer = popupChild.GetVisualDescendants()
                    .FirstOrDefault(v => v.Name == "PART_PickerContainer") as Grid;
                var weekHeader = popupChild.GetVisualDescendants()
                    .FirstOrDefault(v => v.Name == "PART_WeekHeader") as Grid;
                var cellHost = popupChild.GetVisualDescendants()
                    .FirstOrDefault(v => v.Name == "PART_CellHost") as Grid;
                var firstWeekText = weekHeader?.Children.OfType<Avalonia.Controls.TextBlock>().FirstOrDefault();

                var topGap = firstWeekText is not null && weekHeader is not null
                    ? firstWeekText.Bounds.Top
                    : double.NaN;
                var bottomGap = firstWeekText is not null && weekHeader is not null
                    ? weekHeader.Bounds.Height - firstWeekText.Bounds.Bottom
                    : double.NaN;

                return (
                    viewer?.Bounds.Width ?? double.NaN,
                    viewer?.Bounds.Height ?? double.NaN,
                    timeView is { IsVisible: true } ? timeView.Bounds.Height : double.NaN,
                    timeHeader is { IsVisible: true } ? timeHeader.Bounds.Height : double.NaN,
                    timeContainer?.Height ?? double.NaN,
                    weekHeader?.Bounds.Height ?? double.NaN,
                    topGap,
                    bottomGap,
                    firstWeekText?.MinHeight ?? double.NaN,
                    cellHost?.Bounds.Height ?? double.NaN,
                    cellHost?.RowDefinitions.Count ?? 0);
            }
            finally
            {
                host.Close();
                Dispatcher.UIThread.RunJobs();
            }
        }

        // 1. Int UI Default DatePicker: 248x261 (no longer stretched to 301), 6 rows * 32 = 192, week header centered
        var intDefaultDate = InspectPopup(
            "Int",
            DesignDensity.Default,
            new AtomUI.Desktop.Controls.DatePicker
            {
                Width            = 180,
                SelectedDateTime = new DateTime(2026, 11, 26)
            });
        Math.Abs(intDefaultDate.ViewerWidth - 248.0).ShouldBeLessThanOrEqualTo(1.0);
        Math.Abs(intDefaultDate.ViewerHeight - 261.0).ShouldBeLessThanOrEqualTo(1.5);
        intDefaultDate.CellRows.ShouldBe(6);
        Math.Abs(intDefaultDate.CellHostHeight - 192.0).ShouldBeLessThanOrEqualTo(1.0);
        Math.Abs(intDefaultDate.WeekHeaderHeight - 32.0).ShouldBeLessThanOrEqualTo(1.0);
        intDefaultDate.FirstWeekTextMinHeight.ShouldBe(0.0);
        Math.Abs(intDefaultDate.WeekHeaderTopGap - intDefaultDate.WeekHeaderBottomGap).ShouldBeLessThanOrEqualTo(1.0);

        // 2. Int UI Default DatePicker (IsShowTime=True): TimeView matches DateViewer height flush and aligns header to ControlHeight (28)
        var intDefaultDateTime = InspectPopup(
            "Int",
            DesignDensity.Default,
            new AtomUI.Desktop.Controls.DatePicker
            {
                Width            = 220,
                IsShowTime       = true,
                SelectedDateTime = new DateTime(2026, 11, 26, 9, 15, 0)
            });
        Math.Abs(intDefaultDateTime.ViewerHeight - 261.0).ShouldBeLessThanOrEqualTo(1.5);
        Math.Abs(intDefaultDateTime.TimeViewHeight - intDefaultDateTime.ViewerHeight).ShouldBeLessThanOrEqualTo(1.0);
        Math.Abs(intDefaultDateTime.TimeHeaderHeight - 28.0).ShouldBeLessThanOrEqualTo(1.0);
        double.IsNaN(intDefaultDateTime.TimeContainerExplicitHeight).ShouldBeTrue();

        // 3. Int UI Compact DatePicker (Date & DateTime): strictly shorter (215 DIP vs 261 DIP) with aligned TimeView
        var intCompactDateTime = InspectPopup(
            "Int",
            DesignDensity.Compact,
            new AtomUI.Desktop.Controls.DatePicker
            {
                Width            = 220,
                IsShowTime       = true,
                SelectedDateTime = new DateTime(2026, 11, 26, 14, 30, 0)
            });
        Math.Abs(intCompactDateTime.ViewerWidth - 198.0).ShouldBeLessThanOrEqualTo(1.0);
        Math.Abs(intCompactDateTime.ViewerHeight - 215.0).ShouldBeLessThanOrEqualTo(1.5);
        intCompactDateTime.ViewerHeight.ShouldBeLessThan(intDefaultDateTime.ViewerHeight - 40.0);
        Math.Abs(intCompactDateTime.CellHostHeight - 156.0).ShouldBeLessThanOrEqualTo(1.0);
        Math.Abs(intCompactDateTime.WeekHeaderTopGap - intCompactDateTime.WeekHeaderBottomGap).ShouldBeLessThanOrEqualTo(1.0);
        Math.Abs(intCompactDateTime.TimeViewHeight - intCompactDateTime.ViewerHeight).ShouldBeLessThanOrEqualTo(1.0);
        Math.Abs(intCompactDateTime.TimeHeaderHeight - 24.0).ShouldBeLessThanOrEqualTo(1.0);
        double.IsNaN(intCompactDateTime.TimeContainerExplicitHeight).ShouldBeTrue();

        // 4. Int UI Default Quarter mode stays compact (69 DIP, 1 row) and expands when drilling up to Year
        var intDefaultQuarter = InspectPopup(
            "Int",
            DesignDensity.Default,
            new AtomUI.Desktop.Controls.DatePicker
            {
                Width            = 180,
                PickerMode       = DatePickerMode.Quarter,
                SelectedDateTime = new DateTime(2026, 11, 26)
            });
        Math.Abs(intDefaultQuarter.ViewerHeight - 69.0).ShouldBeLessThanOrEqualTo(1.5);
        intDefaultQuarter.CellRows.ShouldBe(1);

        // 5. Int UI Default RangeDatePicker (IsShowTime=True): TimeView matches RangeDateViewer height flush
        var intDefaultRangeDateTime = InspectPopup(
            "Int",
            DesignDensity.Default,
            new AtomUI.Desktop.Controls.RangeDatePicker
            {
                Width                  = 320,
                IsShowTime             = true,
                RangeStartSelectedDate = new DateTime(2026, 11, 10, 8, 0, 0),
                RangeEndSelectedDate   = new DateTime(2026, 11, 26, 18, 30, 0)
            });
        Math.Abs(intDefaultRangeDateTime.ViewerHeight - 260.0).ShouldBeLessThanOrEqualTo(2.0);
        Math.Abs(intDefaultRangeDateTime.TimeViewHeight - intDefaultRangeDateTime.ViewerHeight).ShouldBeLessThanOrEqualTo(1.0);

        // 6. Standalone TimePicker remains unaffected (explicit container height preserved)
        var intStandaloneTime = InspectPopup(
            "Int",
            DesignDensity.Default,
            new AtomUI.Desktop.Controls.TimePicker
            {
                Width        = 160,
                SelectedTime = new TimeSpan(10, 20, 30)
            });
        double.IsNaN(intStandaloneTime.TimeContainerExplicitHeight).ShouldBeFalse();
        intStandaloneTime.TimeContainerExplicitHeight.ShouldBeGreaterThan(150.0);

        // 7. AntDesign Default zero-regression check (remains 288x301 with flush TimeView)
        var antDefaultDateTime = InspectPopup(
            "AntDesign",
            DesignDensity.Default,
            new AtomUI.Desktop.Controls.DatePicker
            {
                Width            = 220,
                IsShowTime       = true,
                SelectedDateTime = new DateTime(2026, 11, 26, 0, 0, 0)
            });
        Math.Abs(antDefaultDateTime.ViewerWidth - 288.0).ShouldBeLessThanOrEqualTo(1.0);
        Math.Abs(antDefaultDateTime.ViewerHeight - 301.0).ShouldBeLessThanOrEqualTo(1.5);
        Math.Abs(antDefaultDateTime.TimeViewHeight - antDefaultDateTime.ViewerHeight).ShouldBeLessThanOrEqualTo(1.0);
    }

    [Fact]
    public void NotificationCard_close_button_uses_dark_balloon_hover_and_pressed_chrome_in_both_Light_and_Dark()
    {
        AvaloniaTestApp.EnsureInitialized();

        var lightInfoCard = new NotificationCard
        {
            NotificationType = NotificationType.Information,
            Title            = "3,652 files updated in 844 commits",
            Content          = "Branch release/6.0 synced successfully."
        };
        var lightDefaultCard = new NotificationCard
        {
            NotificationType = NotificationType.Default,
            Title            = "Default notification",
            Content          = "Always-dark balloon readability check."
        };
        var darkInfoCard = new NotificationCard
        {
            NotificationType = NotificationType.Information,
            Title            = "3,652 files updated in 844 commits",
            Content          = "Branch release/6.0 synced successfully."
        };

        var lightScopeProbe = new Border();
        var lightScope = new ThemeConfigProvider
        {
            Config = new ThemeConfigBuilder()
                .WithLanguage("Int")
                .WithAppearance(ThemeAppearance.Light)
                .Build(),
            Child = new StackPanel
            {
                Spacing  = 10,
                Children = { lightInfoCard, lightDefaultCard, lightScopeProbe }
            }
        };

        var darkScope = new ThemeConfigProvider
        {
            Config = new ThemeConfigBuilder()
                .WithLanguage("Int")
                .WithAppearance(ThemeAppearance.Dark)
                .Build(),
            Child = darkInfoCard
        };

        var host = new Avalonia.Controls.Window
        {
            Width   = 820,
            Height  = 320,
            Content = new StackPanel
            {
                Orientation = Avalonia.Layout.Orientation.Horizontal,
                Spacing     = 20,
                Children    = { lightScope, darkScope }
            }
        };

        try
        {
            host.Show();
            Dispatcher.UIThread.RunJobs();
            host.UpdateLayout();
            Dispatcher.UIThread.RunJobs();

            static Color RequireSolidColor(IBrush? brush, string label)
            {
                var solid = brush as ISolidColorBrush;
                solid.ShouldNotBeNull(label);
                return solid!.Color;
            }

            static void VerifyCard(
                NotificationCard card,
                Color expectedBg,
                Color expectedHoverBg,
                Color expectedPressedBg,
                string label)
            {
                var cardBg = RequireSolidColor(card.Background, $"{label}.Background");
                cardBg.ShouldBe(expectedBg, $"{label}.Background");

                var title = card.GetVisualDescendants().OfType<AtomUI.Desktop.Controls.SelectableTextBlock>().Single(t => t.Name == "HeaderTitle");
                var content = card.GetVisualDescendants().OfType<ContentPresenter>().Single(c => c.Name == "Content");
                var closeButton = card.GetVisualDescendants().OfType<IconButton>().Single(b => b.Name == "PART_CloseButton");

                RequireSolidColor(title.Foreground, $"{label}.Title.Foreground").ShouldBe(Colors.White);
                RequireSolidColor(content.Foreground, $"{label}.Content.Foreground").ShouldBe(Color.Parse("#DFE1E5"));

                // Resting state: transparent hover box + muted Gray9 icon
                RequireSolidColor(closeButton.Background, $"{label}.Close.Idle.Bg").A.ShouldBe((byte)0);
                RequireSolidColor(closeButton.IconBrush, $"{label}.Close.Idle.Icon").ShouldBe(Color.Parse("#9DA0A8"));

                // Vertical alignment with title row and flush right edge with card padding (12 DIP)
                var titleCenterY = title.TranslatePoint(new Point(0, title.Bounds.Height / 2.0), card)!.Value.Y;
                var closeCenterY = closeButton.TranslatePoint(new Point(0, closeButton.Bounds.Height / 2.0), card)!.Value.Y;
                Math.Abs(titleCenterY - closeCenterY).ShouldBeLessThanOrEqualTo(1.0, $"{label}.Close.VerticalAlign");

                var closeRightEdge = closeButton.TranslatePoint(new Point(closeButton.Bounds.Width, 0), card)!.Value.X;
                Math.Abs((card.Bounds.Width - closeRightEdge) - 12.0).ShouldBeLessThanOrEqualTo(1.0, $"{label}.Close.RightAlign");

                // Hover (:pointerover) state: elevated dark pill distinct from balloon bg + crisp white icon (>= 7:1)
                var classes = (IPseudoClasses)closeButton.Classes;
                classes.Set(":pointerover", true);
                Dispatcher.UIThread.RunJobs();

                var hoverBg   = RequireSolidColor(closeButton.Background, $"{label}.Close.Hover.Bg");
                var hoverIcon = RequireSolidColor(closeButton.IconBrush, $"{label}.Close.Hover.Icon");
                hoverBg.ShouldBe(expectedHoverBg, $"{label}.Close.Hover.Bg");
                hoverBg.ShouldNotBe(expectedBg, $"{label}.Close.Hover.Bg must differ from balloon surface");
                hoverIcon.ShouldBe(Colors.White, $"{label}.Close.Hover.Icon");
                ComputeContrastRatio(hoverIcon, hoverBg).ShouldBeGreaterThanOrEqualTo(7.0, $"{label}.Close.Hover.Contrast");

                // Pressed (:pressed) state: further elevated dark pill + crisp white icon (>= 6.5:1)
                classes.Set(":pressed", true);
                Dispatcher.UIThread.RunJobs();

                var pressedBg   = RequireSolidColor(closeButton.Background, $"{label}.Close.Pressed.Bg");
                var pressedIcon = RequireSolidColor(closeButton.IconBrush, $"{label}.Close.Pressed.Icon");
                pressedBg.ShouldBe(expectedPressedBg, $"{label}.Close.Pressed.Bg");
                pressedBg.ShouldNotBe(hoverBg, $"{label}.Close.Pressed.Bg must differ from hover bg");
                pressedIcon.ShouldBe(Colors.White, $"{label}.Close.Pressed.Icon");
                ComputeContrastRatio(pressedIcon, pressedBg).ShouldBeGreaterThanOrEqualTo(6.5, $"{label}.Close.Pressed.Contrast");

                classes.Set(":pressed", false);
                classes.Set(":pointerover", false);
                Dispatcher.UIThread.RunJobs();
            }

            VerifyCard(lightInfoCard, Color.Parse("#27282E"), Color.Parse("#393B40"), Color.Parse("#43454A"), "Light.Info");
            VerifyCard(lightDefaultCard, Color.Parse("#27282E"), Color.Parse("#393B40"), Color.Parse("#43454A"), "Light.Default");
            VerifyCard(darkInfoCard, Color.Parse("#393B40"), Color.Parse("#4E5157"), Color.Parse("#5A5D63"), "Dark.Info");

            // Ensure outer Light global tokens remain untouched by NotificationCard's control-scoped overrides
            lightScopeProbe.TryFindResource(
                AtomUI.Theme.Resources.SharedTokenKind.ColorBgTextHover,
                lightScopeProbe.ActualThemeVariant,
                out var sharedHover).ShouldBeTrue();
            ((sharedHover as ISolidColorBrush)?.Color ?? (sharedHover is Color c ? c : default))
                .ShouldBe(Color.Parse("#EBECF0"));
        }
        finally
        {
            host.Close();
            Dispatcher.UIThread.RunJobs();
        }
    }

    [Fact]
    public async Task MessageCard_and_NotificationCard_animations_match_AntDesign_while_preserving_Int_global_motion_isolation()
    {
        AvaloniaTestApp.EnsureInitialized();
        var themeManager = Application.Current!.GetThemeManager()!;
        var ct           = TestContext.Current.CancellationToken;

        static TimeSpan GetOpenCloseMotionDuration(Control card)
        {
            var prop = card.GetType().GetProperty("OpenCloseMotionDuration", BindingFlags.Instance | BindingFlags.NonPublic);
            prop.ShouldNotBeNull(card.GetType().Name);
            return (TimeSpan)prop!.GetValue(card)!;
        }

        static void AssertTransitionsMatch(Transitions? actual, Transitions? expected, string label)
        {
            actual.ShouldNotBeNull($"{label}.Transitions");
            expected.ShouldNotBeNull($"{label}.ExpectedTransitions");
            actual!.Count.ShouldBe(expected!.Count, $"{label}.Transitions.Count");

            for (var i = 0; i < expected.Count; i++)
            {
                var actualBase   = actual[i].ShouldBeAssignableTo<TransitionBase>($"{label}[{i}]")!;
                var expectedBase = expected[i].ShouldBeAssignableTo<TransitionBase>($"{label}.Expected[{i}]")!;

                actualBase.GetType().ShouldBe(expectedBase.GetType(), $"{label}[{i}].Type");
                actualBase.Property.ShouldBe(expectedBase.Property, $"{label}[{i}].Property");
                actualBase.Duration.ShouldBe(expectedBase.Duration, $"{label}[{i}].Duration");
                actualBase.Duration.ShouldBe(TimeSpan.FromMilliseconds(200), $"{label}[{i}].Duration == 200ms");
                actualBase.Easing.GetType().ShouldBe(expectedBase.Easing.GetType(), $"{label}[{i}].Easing.Type");

                foreach (var t in new[] { 0.2, 0.5, 0.8 })
                {
                    actualBase.Easing.Ease(t).ShouldBe(expectedBase.Easing.Ease(t), 1e-6, $"{label}[{i}].Easing({t})");
                }
            }
        }

        static void AssertPlacementAwareMotionMatches(AbstractMotion? actual, AbstractMotion? expected, string label)
        {
            actual.ShouldNotBeNull($"{label}.Actual");
            expected.ShouldNotBeNull($"{label}.Expected");
            actual!.GetType().ShouldBe(expected!.GetType(), $"{label}.MotionType");
            actual.GetType().Name.ShouldBe("FeedbackCardMotion", label);
            actual.ShouldBeAssignableTo<IPlacementAwareMotion>(label);
            actual.Duration.ShouldBe(expected.Duration, $"{label}.Duration");
            actual.DurationToken.ShouldBe(expected.DurationToken, $"{label}.DurationToken");
            actual.EasingToken.ShouldBe(expected.EasingToken, $"{label}.EasingToken");
            actual.FillMode.ShouldBe(expected.FillMode, $"{label}.FillMode");
            actual.Easing.ShouldNotBeNull($"{label}.Easing");
            expected.Easing.ShouldNotBeNull($"{label}.ExpectedEasing");
            foreach (var t in new[] { 0.2, 0.5, 0.8 })
            {
                actual.Easing!.Ease(t).ShouldBe(expected.Easing!.Ease(t), 1e-6, $"{label}.Easing({t})");
            }
        }

        var intMsgCard   = new MessageCard { MessageType = MessageType.Information, Message = "Int toast" };
        var intNotifCard = new NotificationCard { NotificationType = NotificationType.Information, Title = "Int", Content = "Balloon" };
        var intProbe     = new Border();

        var antMsgCard   = new MessageCard { MessageType = MessageType.Information, Message = "Ant toast" };
        var antNotifCard = new NotificationCard { NotificationType = NotificationType.Information, Title = "Ant", Content = "Balloon" };

        var intNoMotionMsgCard   = new MessageCard { MessageType = MessageType.Information, Message = "Int static toast" };
        var intNoMotionNotifCard = new NotificationCard { NotificationType = NotificationType.Information, Title = "Int static", Content = "Static balloon" };

        var intMotionScope = new ThemeConfigProvider
        {
            Config = new ThemeConfigBuilder()
                .WithLanguage("Int")
                .WithAppearance(ThemeAppearance.Light)
                .WithToken(nameof(DesignToken.EnableMotion), "true")
                .Build(),
            Child = new StackPanel
            {
                Spacing  = 8,
                Children = { intMsgCard, intNotifCard, intProbe }
            }
        };

        var antMotionScope = new ThemeConfigProvider
        {
            Config = new ThemeConfigBuilder()
                .WithLanguage("AntDesign")
                .WithAppearance(ThemeAppearance.Light)
                .WithToken(nameof(DesignToken.EnableMotion), "true")
                .Build(),
            Child = new StackPanel
            {
                Spacing  = 8,
                Children = { antMsgCard, antNotifCard }
            }
        };

        var intDefaultScope = new ThemeConfigProvider
        {
            Config = new ThemeConfigBuilder()
                .WithLanguage("Int")
                .WithAppearance(ThemeAppearance.Light)
                .Build(),
            Child = new StackPanel
            {
                Spacing  = 8,
                Children = { intNoMotionMsgCard, intNoMotionNotifCard }
            }
        };

        var host = new AtomUI.Desktop.Controls.Window
        {
            Width   = 900,
            Height  = 640,
            Content = new StackPanel
            {
                Spacing  = 12,
                Children = { intMotionScope, antMotionScope, intDefaultScope }
            }
        };

        try
        {
            host.Show();
            Dispatcher.UIThread.RunJobs();
            host.UpdateLayout();
            Dispatcher.UIThread.RunJobs();

            // 1. Int (EnableMotion = true) matches AntDesign exactly on MessageCard
            intMsgCard.IsMotionEnabled.ShouldBeTrue();
            antMsgCard.IsMotionEnabled.ShouldBeTrue();
            AssertPlacementAwareMotionMatches(intMsgCard.EnterMotion, antMsgCard.EnterMotion, "MessageCard.EnterMotion");
            AssertPlacementAwareMotionMatches(intMsgCard.LeaveMotion, antMsgCard.LeaveMotion, "MessageCard.LeaveMotion");
            GetOpenCloseMotionDuration(intMsgCard).ShouldBe(GetOpenCloseMotionDuration(antMsgCard));
            GetOpenCloseMotionDuration(intMsgCard).ShouldBe(TimeSpan.FromMilliseconds(200));
            AssertTransitionsMatch(intMsgCard.Transitions, antMsgCard.Transitions, "MessageCard");

            // 2. Int (EnableMotion = true) matches AntDesign exactly on NotificationCard
            intNotifCard.IsMotionEnabled.ShouldBeTrue();
            antNotifCard.IsMotionEnabled.ShouldBeTrue();
            AssertPlacementAwareMotionMatches(intNotifCard.EnterMotion, antNotifCard.EnterMotion, "NotificationCard.EnterMotion");
            AssertPlacementAwareMotionMatches(intNotifCard.LeaveMotion, antNotifCard.LeaveMotion, "NotificationCard.LeaveMotion");
            GetOpenCloseMotionDuration(intNotifCard).ShouldBe(GetOpenCloseMotionDuration(antNotifCard));
            GetOpenCloseMotionDuration(intNotifCard).ShouldBe(TimeSpan.FromMilliseconds(200));
            AssertTransitionsMatch(intNotifCard.Transitions, antNotifCard.Transitions, "NotificationCard");

            // 3. Outer Int global motion tokens remain isolated (150ms / 80ms / Int MotionEaseInOut)
            intProbe.TryFindResource(AtomUI.Theme.Resources.SharedTokenKind.MotionDurationMid, intProbe.ActualThemeVariant, out var sharedMid).ShouldBeTrue();
            sharedMid.ShouldBe(TimeSpan.FromMilliseconds(150));
            intProbe.TryFindResource(AtomUI.Theme.Resources.SharedTokenKind.StateTransitionDuration, intProbe.ActualThemeVariant, out var sharedState).ShouldBeTrue();
            sharedState.ShouldBe(TimeSpan.FromMilliseconds(80));
            intProbe.TryFindResource(AtomUI.Theme.Resources.SharedTokenKind.MotionEaseInOut, intProbe.ActualThemeVariant, out var sharedEase).ShouldBeTrue();
            var intGlobalEase = sharedEase.ShouldBeAssignableTo<Easing>()!;
            var expectedIntEase = new SplineEasing(0.4, 0, 0.2, 1);
            intGlobalEase.Ease(0.5).ShouldBe(expectedIntEase.Ease(0.5), 1e-6);

            // 4. Default Int (EnableMotion = false) keeps MessageCard and NotificationCard motion disabled with 0ms durations
            intNoMotionMsgCard.IsMotionEnabled.ShouldBeFalse();
            GetOpenCloseMotionDuration(intNoMotionMsgCard).ShouldBe(TimeSpan.Zero);
            intNoMotionMsgCard.Transitions.ShouldBeNull();

            intNoMotionNotifCard.IsMotionEnabled.ShouldBeFalse();
            GetOpenCloseMotionDuration(intNoMotionNotifCard).ShouldBe(TimeSpan.Zero);
            intNoMotionNotifCard.Transitions.ShouldBeNull();
        }
        finally
        {
            host.Close();
            Dispatcher.UIThread.RunJobs();
        }

        // 5. Live WindowMessageManager & WindowNotificationManager playback under Int (EnableMotion = true):
        //    verify directional slide + fade on entry and exit (TopCenter Y < 0 for Message, TopRight X > 0 for Notification).
        var liveHost = new AtomUI.Desktop.Controls.Window
        {
            Width   = 800,
            Height  = 520,
            Content = new Border()
        };
        WindowMessageManager? messageManager           = null;
        WindowNotificationManager? notificationManager = null;

        try
        {
            var enableMotionResult = await themeManager.ApplyAsync(
                ThemeSelection.Of<IntLanguage>()
                    .WithAppearance(ThemeAppearance.Light)
                    .WithDensity(DesignDensity.Default)
                    .WithSeed(nameof(DesignToken.EnableMotion), "true"),
                ct);
            enableMotionResult.Exception.ShouldBeNull();
            Dispatcher.UIThread.RunJobs();

            liveHost.Show();
            Dispatcher.UIThread.RunJobs();
            liveHost.UpdateLayout();

            messageManager = new WindowMessageManager(liveHost) { Position = NotificationPosition.TopCenter };
            notificationManager = new WindowNotificationManager(liveHost) { Position = NotificationPosition.TopRight };
            Dispatcher.UIThread.RunJobs();
            liveHost.UpdateLayout();

            messageManager.Show(new Message("Live Int toast", MessageType.Information, expiration: TimeSpan.FromSeconds(10)));
            notificationManager.Show(new Notification("Live Int", "Balloon slide test", NotificationType.Information, expiration: TimeSpan.FromSeconds(10)));
            Dispatcher.UIThread.RunJobs();
            liveHost.UpdateLayout();

            var liveMsgCard   = liveHost.GetVisualDescendants().OfType<MessageCard>().Single();
            var liveNotifCard = liveHost.GetVisualDescendants().OfType<NotificationCard>().Single();
            var msgFrame      = liveMsgCard.GetVisualDescendants().OfType<Control>().Single(c => c.Name == "PART_Frame" && ReferenceEquals(c.TemplatedParent, liveMsgCard));
            var notifFrame    = liveNotifCard.GetVisualDescendants().OfType<Control>().Single(c => c.Name == "Frame" && ReferenceEquals(c.TemplatedParent, liveNotifCard));

            var sawMsgSlideY   = false;
            var sawNotifSlideX = false;
            for (var i = 0; i < 16; i++)
            {
                Thread.Sleep(20);
                AvaloniaHeadlessPlatform.ForceRenderTimerTick(1);
                Dispatcher.UIThread.RunJobs();
                liveHost.UpdateLayout();

                var msgVisual   = ElementComposition.GetElementVisual(msgFrame);
                var notifVisual = ElementComposition.GetElementVisual(notifFrame);
                if (msgVisual is not null && msgVisual.Translation.Y < -1.0)
                {
                    sawMsgSlideY = true;
                }
                if (notifVisual is not null && notifVisual.Translation.X > 1.0)
                {
                    sawNotifSlideX = true;
                }
            }

            sawMsgSlideY.ShouldBeTrue("MessageCard at TopCenter should slide vertically from -64 DIP like AntDesign.");
            sawNotifSlideX.ShouldBeTrue("NotificationCard at TopRight should slide horizontally from +64 DIP like AntDesign.");
            msgFrame.Opacity.ShouldBe(1.0, 0.01);
            notifFrame.Opacity.ShouldBe(1.0, 0.01);

            // Trigger close and verify directional slide-out + completion
            liveMsgCard.Close();
            liveNotifCard.Close();
            Dispatcher.UIThread.RunJobs();

            var sawMsgExitSlideY   = false;
            var sawNotifExitSlideX = false;
            for (var i = 0; i < 18; i++)
            {
                Thread.Sleep(20);
                AvaloniaHeadlessPlatform.ForceRenderTimerTick(1);
                Dispatcher.UIThread.RunJobs();
                liveHost.UpdateLayout();

                var msgVisual   = ElementComposition.GetElementVisual(msgFrame);
                var notifVisual = ElementComposition.GetElementVisual(notifFrame);
                if (msgVisual is not null && msgVisual.Translation.Y < -1.0)
                {
                    sawMsgExitSlideY = true;
                }
                if (notifVisual is not null && notifVisual.Translation.X > 1.0)
                {
                    sawNotifExitSlideX = true;
                }
            }

            sawMsgExitSlideY.ShouldBeTrue("MessageCard exit at TopCenter should slide back toward -64 DIP like AntDesign.");
            sawNotifExitSlideX.ShouldBeTrue("NotificationCard exit at TopRight should slide back toward +64 DIP like AntDesign.");
            liveMsgCard.IsClosed.ShouldBeTrue();
            liveNotifCard.IsClosed.ShouldBeTrue();
        }
        finally
        {
            messageManager?.Dispose();
            notificationManager?.Dispose();
            liveHost.Close();
            await themeManager.ApplyAsync(
                ThemeSelection.Of<IntLanguage>()
                    .WithAppearance(ThemeAppearance.Light)
                    .WithDensity(DesignDensity.Default),
                ct);
            Dispatcher.UIThread.RunJobs();
        }
    }

    private static (Type RuleType, Type ControlTokenType)[] DiscoverAllControlRules()
    {
        var openRuleInterface = typeof(IControlTokenRule<,>);
        var results = new List<(Type, Type)>();
        foreach (var asm in ValuePackageAssemblies)
        {
            foreach (var type in asm.GetTypes())
            {
                if (type.IsAbstract || !type.IsClass)
                {
                    continue;
                }

                var ruleInterface = type.GetInterfaces().FirstOrDefault(i =>
                    i.IsGenericType &&
                    i.GetGenericTypeDefinition() == openRuleInterface &&
                    i.GetGenericArguments()[0] == typeof(IntToken));
                if (ruleInterface is not null)
                {
                    results.Add((type, ruleInterface.GetGenericArguments()[1]));
                }
            }
        }

        return results.OrderBy(static r => r.Item2.FullName, StringComparer.Ordinal).ToArray();
    }

    private static PropertyInfo[] GetWritableTokenProperties(Type tokenType)
    {
        var basePropNames = typeof(AbstractDesignToken)
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Concat(typeof(LanguageDesignToken).GetProperties(BindingFlags.Public | BindingFlags.Instance))
            .Concat(typeof(AbstractControlDesignToken).GetProperties(BindingFlags.Public | BindingFlags.Instance))
            .Select(static p => p.Name)
            .ToHashSet(StringComparer.Ordinal);

        return tokenType.GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.CanRead && p.CanWrite && p.GetIndexParameters().Length == 0 && !basePropNames.Contains(p.Name))
            .OrderBy(static p => p.Name, StringComparer.Ordinal)
            .ToArray();
    }

    private static (DesignToken Global, IntToken Language) EvaluateLanguageAndGlobal(IntLanguage language, DesignVariant variant)
    {
        var global = new DesignToken();
        var lang   = new IntToken();
        language.DefineSeeds(variant, global, lang);
        language.DeriveLanguage(variant, global, lang);
        language.DeriveGlobal(new TokenEvaluationContext<IntToken>(variant, lang), global);
        return (global, lang);
    }

    private static IntToken RunDeriveLanguageWithPrefill(
        IntLanguage language,
        DesignVariant variant,
        PropertyInfo[] props,
        bool firstSample)
    {
        var seed = new DesignToken();
        var lang = new IntToken();
        language.DefineSeeds(variant, seed, lang);
        foreach (var prop in props)
        {
            prop.SetValue(lang, GetSampleValue(prop.PropertyType, firstSample));
        }

        language.DeriveLanguage(variant, seed, lang);
        return lang;
    }

    private static (DesignToken Global, object?[] LangBefore, object?[] LangAfter) RunDeriveGlobalWithPrefill(
        IntLanguage language,
        DesignVariant variant,
        TokenDescriptor[] derivedGlobals,
        PropertyInfo[] intTokenProps,
        bool firstSample)
    {
        var global = new DesignToken();
        var lang   = new IntToken();
        language.DefineSeeds(variant, global, lang);
        language.DeriveLanguage(variant, global, lang);

        foreach (var descriptor in derivedGlobals)
        {
            descriptor.SetValue(global, GetSampleValue(descriptor.ValueType, firstSample));
        }

        var before = CaptureValues(lang, intTokenProps);
        language.DeriveGlobal(new TokenEvaluationContext<IntToken>(variant, lang), global);
        var after = CaptureValues(lang, intTokenProps);
        return (global, before, after);
    }

    private static readonly MethodInfo s_invokeRuleTypedMethod =
        typeof(IntDesignLanguageContractTests).GetMethod(
            nameof(InvokeRuleTyped),
            BindingFlags.Static | BindingFlags.NonPublic)!;

    private static object InvokeRuleWithPrefill(
        object ruleInstance,
        Type controlTokenType,
        DesignVariant variant,
        IntToken languageToken,
        DesignToken baseGlobal,
        PropertyInfo[] ownProps,
        bool firstSample)
    {
        return s_invokeRuleTypedMethod
            .MakeGenericMethod(controlTokenType)
            .Invoke(null, [ruleInstance, variant, languageToken, baseGlobal, ownProps, firstSample])!;
    }

    private static TToken InvokeRuleTyped<TToken>(
        IControlTokenRule<IntToken, TToken> rule,
        DesignVariant variant,
        IntToken languageToken,
        DesignToken baseGlobal,
        PropertyInfo[] ownProps,
        bool firstSample)
        where TToken : AbstractControlDesignToken, new()
    {
        var ownToken = new TToken();
        foreach (var prop in ownProps)
        {
            prop.SetValue(ownToken, GetSampleValue(prop.PropertyType, firstSample));
        }

        var globalCopy = CloneGlobal(baseGlobal);
        var target     = new ControlTokenTarget<TToken>(ownToken, globalCopy);
        var context    = new TokenEvaluationContext<IntToken>(variant, languageToken);
        rule.Apply(in context, target);
        return ownToken;
    }

    private static DesignToken CloneGlobal(DesignToken source)
    {
        var copy = new DesignToken();
        foreach (var descriptor in GlobalTokenSchema.Tokens)
        {
            descriptor.SetValue(copy, descriptor.GetValue(source));
        }

        foreach (var kv in source.ColorPalettes)
        {
            copy.ColorPalettes[kv.Key] = kv.Value with { };
        }

        return copy;
    }

    private static object?[] CaptureValues(object instance, PropertyInfo[] props) =>
        props.Select(p => p.GetValue(instance)).ToArray();

    private static object GetSampleValue(Type valueType, bool first)
    {
        var t = Nullable.GetUnderlyingType(valueType) ?? valueType;
        if (t == typeof(Color))        return first ? Color.FromArgb(0xFF, 0x12, 0x34, 0x56) : Color.FromArgb(0x80, 0x65, 0x43, 0x21);
        if (t == typeof(double))       return first ? 1.25d : 2.75d;
        if (t == typeof(float))        return first ? 1.25f : 2.75f;
        if (t == typeof(int))          return first ? 3 : 7;
        if (t == typeof(bool))         return first;
        if (t == typeof(string))       return first ? "contract-a" : "contract-b";
        if (t == typeof(CornerRadius)) return first ? new CornerRadius(1.25) : new CornerRadius(2.75);
        if (t == typeof(Thickness))    return first ? new Thickness(1.25) : new Thickness(2.75);
        if (t == typeof(TimeSpan))     return first ? TimeSpan.FromMilliseconds(125) : TimeSpan.FromMilliseconds(275);
        if (t == typeof(FontFamily))   return first ? new FontFamily("Contract A") : new FontFamily("Contract B");
        if (t == typeof(BoxShadows))   return first ? new BoxShadows(new BoxShadow { Blur = 1.25 }) : new BoxShadows(new BoxShadow { Blur = 2.75 });
        if (t == typeof(BoxShadow))    return first ? new BoxShadow { Blur = 1.25 } : new BoxShadow { Blur = 2.75 };
        if (t == typeof(IBrush))       return first ? new SolidColorBrush(Color.FromRgb(0x12, 0x34, 0x56)) : new SolidColorBrush(Color.FromRgb(0x65, 0x43, 0x21));
        if (t == typeof(SolidColorBrush)) return first ? new SolidColorBrush(Color.FromRgb(0x12, 0x34, 0x56)) : new SolidColorBrush(Color.FromRgb(0x65, 0x43, 0x21));
        if (t == typeof(IImmutableBrush)) return first
            ? new Avalonia.Media.Immutable.ImmutableSolidColorBrush(Color.FromRgb(0x12, 0x34, 0x56))
            : new Avalonia.Media.Immutable.ImmutableSolidColorBrush(Color.FromRgb(0x65, 0x43, 0x21));
        if (t == typeof(TextDecorationInfo)) return first ? new TextDecorationInfo { Thickness = 3 } : new TextDecorationInfo { Thickness = 7 };
        if (t == typeof(Dimension))    return first ? new Dimension(1.25) : new Dimension(2.75);
        if (t == typeof(Size))         return first ? new Size(1.25, 1.25) : new Size(2.75, 2.75);
        if (t == typeof(Point))        return first ? new Point(1.25, 1.25) : new Point(2.75, 2.75);
        if (t == typeof(Avalonia.Media.Immutable.ImmutableTransform)) return first
            ? new Avalonia.Media.Immutable.ImmutableTransform(Matrix.CreateTranslation(1, 2))
            : new Avalonia.Media.Immutable.ImmutableTransform(Matrix.CreateTranslation(3, 4));
        if (t == typeof(Avalonia.Animation.Easings.Easing)) return first
            ? new Avalonia.Animation.Easings.LinearEasing()
            : new Avalonia.Animation.Easings.CubicEaseIn();
        if (t.IsEnum && Enum.GetValues(t) is { Length: >= 2 } values)
        {
            return first ? values.GetValue(0)! : values.GetValue(1)!;
        }

        throw new InvalidOperationException($"No sample pair registered for token value type '{valueType}'.");
    }

    private static bool SameDescriptorValue(TokenDescriptor descriptor, object? left, object? right)
    {
        if (Equals(left, right))
        {
            return true;
        }

        return left is not null && right is not null &&
               string.Equals(descriptor.Format(left), descriptor.Format(right), StringComparison.Ordinal);
    }

    private static bool ValuesEqual(object? left, object? right)
    {
        if (Equals(left, right))
        {
            return true;
        }

        if (left is ISolidColorBrush lb && right is ISolidColorBrush rb)
        {
            return lb.Color == rb.Color && Math.Abs(lb.Opacity - rb.Opacity) < 1e-6;
        }

        if (left is ILinearGradientBrush lg && right is ILinearGradientBrush rg)
        {
            return lg.StartPoint == rg.StartPoint &&
                   lg.EndPoint == rg.EndPoint &&
                   lg.GradientStops.Count == rg.GradientStops.Count &&
                   lg.GradientStops.Zip(rg.GradientStops).All(static pair =>
                       pair.First.Color == pair.Second.Color && Math.Abs(pair.First.Offset - pair.Second.Offset) < 1e-6);
        }

        if (left is BoxShadows ls && right is BoxShadows rs)
        {
            return string.Equals(ls.ToString(), rs.ToString(), StringComparison.Ordinal);
        }

        if (left is FontFamily lf && right is FontFamily rf)
        {
            return string.Equals(lf.Name, rf.Name, StringComparison.Ordinal);
        }

        if (left is ITransform lt && right is ITransform rt)
        {
            return lt.Value == rt.Value;
        }

        if (left is Avalonia.Animation.Easings.Easing le && right is Avalonia.Animation.Easings.Easing re)
        {
            return le.GetType() == re.GetType();
        }

        return false;
    }

    private static Color CompositeOverOpaque(Color fg, Color bg)
    {
        var a = fg.A / 255.0;
        if (a >= 0.999)
        {
            return fg;
        }

        return Color.FromRgb(
            (byte)Math.Round(fg.R * a + bg.R * (1.0 - a)),
            (byte)Math.Round(fg.G * a + bg.G * (1.0 - a)),
            (byte)Math.Round(fg.B * a + bg.B * (1.0 - a)));
    }

    private static double ComputeContrastRatio(Color foreground, Color background)
    {
        var fg = CompositeOverOpaque(foreground, background);
        var l1 = RelativeLuminance(fg);
        var l2 = RelativeLuminance(background);
        var lighter = Math.Max(l1, l2);
        var darker  = Math.Min(l1, l2);
        return (lighter + 0.05) / (darker + 0.05);
    }

    private static double RelativeLuminance(Color color)
    {
        static double Linearize(byte channel)
        {
            var c = channel / 255.0;
            return c <= 0.04045 ? c / 12.92 : Math.Pow((c + 0.055) / 1.055, 2.4);
        }

        return 0.2126 * Linearize(color.R) + 0.7152 * Linearize(color.G) + 0.0722 * Linearize(color.B);
    }
}
