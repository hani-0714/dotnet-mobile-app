using Cbt.Domain.Enums;

namespace Cbt.Application.Helpers;

public static class StepHelper
{
    public static string? GetUiLabel(FlowType flow, OnboardingStep step) => flow switch
    {
        FlowType.Registration => step switch
        {
            OnboardingStep.ContactDetails => "STEP 1 OF 4",
            OnboardingStep.Terms => "STEP 2 OF 4",
            OnboardingStep.PinCreate or OnboardingStep.PinConfirm => "STEP 3 OF 4",
            OnboardingStep.Biometric => "STEP 4 OF 4",
            _ => null
        },
        _ => null
    };

    public static void EnsureStep(OnboardingStep expected, OnboardingStep actual)
    {
        if (expected != actual)
            throw new Common.AppException(Common.ErrorCodes.InvalidStep,
                $"Expected step {expected} but current step is {actual}.", 409);
    }
}
