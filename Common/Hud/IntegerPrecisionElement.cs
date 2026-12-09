using AnakinsQoL.Internal;
using Terraria.UI;

namespace SummonBuffManager.Common.Hud;

public sealed class IntegerPrecisionElement : NativeIntegerPrecisionElement
{
    protected override UIElement CreateStepButton(bool plus) => new StepButton(plus);
}
