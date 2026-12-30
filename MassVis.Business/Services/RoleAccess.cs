using MassVis.Data.Enums;

namespace MassVis.Business.Services;

// Capabilities, not hierarchies. Role policy is separate from feature activation.
public static class RoleAccess
{
    public static bool Allows(UserRole role, FeatureCode feature) => role switch
    {
        UserRole.Administrator => Enum.IsDefined(feature),
        UserRole.FacilityManager => Enum.IsDefined(feature)
            && feature is not (FeatureCode.Configuration or FeatureCode.Users or FeatureCode.Audit),
        UserRole.Driver => feature is FeatureCode.DriverWorkspace,
        UserRole.Sampler => feature is FeatureCode.Sampling,
        UserRole.ReportViewer => feature is FeatureCode.Statistics or FeatureCode.Reports,
        _ => false
    };
}
