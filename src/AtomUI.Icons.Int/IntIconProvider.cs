using System.Diagnostics.CodeAnalysis;
using AtomUI.Controls;

namespace AtomUI.Icons.Int;

/// <summary>
/// Markup extension and icon factory for <see cref="IntIconKind"/> icons.
/// </summary>
public partial class IntIconProvider : IconProvider<IntIconKind>
{
    public IntIconProvider()
    {
    }

    public IntIconProvider(IntIconKind kind) : base(kind)
    {
    }

    protected override Icon GetIcon(IntIconKind kind)
    {
        try
        {
            return CreateIcon(kind);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Create icon {kind} failed", ex);
        }
    }

    [return: DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor)]
    protected override Type GetTypeForKind(IntIconKind kind)
    {
        return GetIconType(kind);
    }
}
