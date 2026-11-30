using ReactiveUI;

namespace ThemeIntGallery.Features.ShowCases;

/// <summary>
/// ViewModel for <see cref="CheckBoxPage"/> implementing pure MVVM tri-state parent/child synchronization.
/// </summary>
public sealed class CheckBoxPageViewModel : ShowCasePageViewModel
{
    private bool _verifyFocusRing = true;
    private bool _enforceWcagContrast;

    public bool? AllInspectionRulesChecked
    {
        get => (_verifyFocusRing, _enforceWcagContrast) switch
        {
            (true, true)   => true,
            (false, false) => false,
            _              => null
        };
        set
        {
            // When user toggles a tri-state parent, null or true selects all children; false clears all.
            var target = value != false;
            var changed = _verifyFocusRing != target || _enforceWcagContrast != target;
            _verifyFocusRing     = target;
            _enforceWcagContrast = target;
            if (changed)
            {
                this.RaisePropertyChanged(nameof(VerifyFocusRing));
                this.RaisePropertyChanged(nameof(EnforceWcagContrast));
            }

            this.RaisePropertyChanged();
        }
    }

    public bool VerifyFocusRing
    {
        get => _verifyFocusRing;
        set
        {
            if (_verifyFocusRing == value)
            {
                return;
            }

            this.RaiseAndSetIfChanged(ref _verifyFocusRing, value);
            this.RaisePropertyChanged(nameof(AllInspectionRulesChecked));
        }
    }

    public bool EnforceWcagContrast
    {
        get => _enforceWcagContrast;
        set
        {
            if (_enforceWcagContrast == value)
            {
                return;
            }

            this.RaiseAndSetIfChanged(ref _enforceWcagContrast, value);
            this.RaisePropertyChanged(nameof(AllInspectionRulesChecked));
        }
    }

    public CheckBoxPageViewModel(IScreen hostScreen)
        : base(hostScreen, CheckBoxPage.Route)
    {
    }
}
