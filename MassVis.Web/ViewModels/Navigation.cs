using MassVis.Business.DTOs;
using MassVis.Business.Services;
using MassVis.Data.Enums;

namespace MassVis.Web.ViewModels;

public sealed record NavigationItem(FeatureCode Feature, string Controller, string Group)
{
    public FeatureDefinition Definition => FeatureCatalog.Get(Feature);
}

public static class Navigation
{
    public static IReadOnlyList<NavigationItem> Items { get; } = Array.AsReadOnly(new NavigationItem[]
    {
        new(FeatureCode.DriverWorkspace, "Driver", "Arbete"),
        new(FeatureCode.Orders, "Orders", "Arbete"),
        new(FeatureCode.Facilities, "Facilities", "Arbete"),
        new(FeatureCode.Zones, "Zones", "Arbete"),
        new(FeatureCode.PickupSites, "PickupSites", "Arbete"),
        new(FeatureCode.Inventory, "Inventory", "Material"),
        new(FeatureCode.Traceability, "Traceability", "Material"),
        new(FeatureCode.Measurements, "Measurements", "Material"),
        new(FeatureCode.Sampling, "Sampling", "Material"),
        new(FeatureCode.Approvals, "Approvals", "Material"),
        new(FeatureCode.Treatment, "Treatment", "Material"),
        new(FeatureCode.Needs, "Needs", "Material"),
        new(FeatureCode.WasteLimits, "WasteLimits", "Uppföljning"),
        new(FeatureCode.Prices, "Prices", "Uppföljning"),
        new(FeatureCode.Statistics, "Statistics", "Uppföljning"),
        new(FeatureCode.Reports, "Reports", "Uppföljning"),
        new(FeatureCode.Configuration, "Configuration", "Administration"),
        new(FeatureCode.Users, "Users", "Administration"),
        new(FeatureCode.Audit, "Audit", "Administration")
    });

    public static string RoleName(UserRole role) => role switch
    {
        UserRole.Driver => "Transportör",
        UserRole.Sampler => "Provtagare",
        UserRole.FacilityManager => "Anläggningsansvarig",
        UserRole.ReportViewer => "Rapportläsare",
        UserRole.Administrator => "Administratör",
        _ => "Okänd"
    };

    public static string MethodName(MeasurementMethodCode method) => method switch
    {
        MeasurementMethodCode.Weighbridge => "Fordonsvåg",
        MeasurementMethodCode.LoaderScale => "Hjullastarvåg",
        MeasurementMethodCode.OnboardScale => "Ombordvägning",
        MeasurementMethodCode.TruckBedEstimate => "Uppskattad lastvolym",
        MeasurementMethodCode.ManualVolume => "Manuell volymmätning",
        MeasurementMethodCode.PhotoSurvey => "Fotografering / skanning",
        MeasurementMethodCode.ManualEstimate => "Manuell uppskattning",
        _ => "Annan metod"
    };

    public static string AuditName(AuditAction action) => action switch
    {
        AuditAction.View => "Visning",
        AuditAction.Create => "Skapad",
        AuditAction.Update => "Ändrad",
        AuditAction.Disable => "Inaktiverad",
        AuditAction.Enable => "Aktiverad",
        AuditAction.Approve => "Godkänd",
        AuditAction.Reject => "Avslagen",
        AuditAction.Export => "Export",
        AuditAction.AccessDenied => "Åtkomst nekad",
        AuditAction.SignInPreview => "Val av demoroll",
        AuditAction.SignOutPreview => "Avslutad förhandsvisning",
        AuditAction.Adjustment => "Justering",
        _ => action.ToString()
    };

    public static string UnitName(QuantityUnit unit) => unit switch
    {
        QuantityUnit.Tonne => "ton",
        QuantityUnit.Kilogram => "kg",
        QuantityUnit.CubicMetre => "m³",
        QuantityUnit.Litre => "liter",
        QuantityUnit.Metre => "m",
        QuantityUnit.SquareMetre => "m²",
        QuantityUnit.Piece => "st",
        _ => unit.ToString()
    };
}
