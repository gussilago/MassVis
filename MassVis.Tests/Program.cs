using MassVis.Business.DTOs;
using MassVis.Business.Services;
using MassVis.Data.Enums;
using MassVis.Data.Repositories;

var auditRepository = new PreviewAuditRepository();
var audit = new AuditService(auditRepository);
var config = new ConfigurationService(new PreviewConfigurationRepository(), audit);
var admin = new Actor("admin-preview", "Admin", UserRole.Administrator);
var driver = new Actor("driver-preview", "Driver", UserRole.Driver);
var sampler = new Actor("sampler-preview", "Sampler", UserRole.Sampler);
var viewer = new Actor("viewer-preview", "Viewer", UserRole.ReportViewer);
var count = 0;

Check(config.CanAccess(driver.Role, FeatureCode.DriverWorkspace), "Driver workspace");
Check(!config.CanAccess(driver.Role, FeatureCode.Audit), "Driver cannot access audit");
Check(config.CanAccess(sampler.Role, FeatureCode.Sampling), "Sampler can sample");
Check(!config.CanAccess(sampler.Role, FeatureCode.Orders), "Sampler cannot manage orders");
Check(config.CanAccess(viewer.Role, FeatureCode.Reports) && !config.CanAccess(viewer.Role, FeatureCode.Inventory), "Report viewer access");
Check(config.CanAccess(admin.Role, FeatureCode.Configuration), "Admin configuration access");
config.SetFeature(admin, FeatureCode.Treatment, false, "test-1");
Check(!config.CanAccess(admin.Role, FeatureCode.Treatment), "Disabled feature blocked");
config.SetFeature(admin, FeatureCode.Treatment, true, "test-2");
Check(config.CanAccess(admin.Role, FeatureCode.Treatment), "Feature reactivated");
Throws<InvalidOperationException>(() => config.SetFeature(admin, FeatureCode.Audit, false, "test"), "Audit cannot be disabled");
Throws<UnauthorizedAccessException>(() => config.SetFeature(driver, FeatureCode.Orders, false, "test"), "Feature mutation requires admin");
config.SetMeasurementMethod(admin, MeasurementMethodCode.Weighbridge, false, "test-3");
Check(!config.IsMethodEnabled(MeasurementMethodCode.Weighbridge), "Method disabled");
config.SetMeasurementRequirement(admin, true, "test-4");
Check(config.RequireMeasurementBeforeDelivery, "Delivery measurement setting");
config.AddMaterialType(admin, "Synthetic material", QuantityUnit.Tonne, "test-5");
Check(config.GetMaterialTypes().Count == 1, "Material type stored");
Throws<InvalidOperationException>(() => config.AddMaterialType(admin, "synthetic material", QuantityUnit.Tonne, "test"), "Duplicate material rejected");
Throws<UnauthorizedAccessException>(() => config.AddMaterialType(sampler, "Blocked", QuantityUnit.Tonne, "test"), "Sampler cannot change register");
audit.Record(sampler, AuditAction.View, "Page", "Sampling/Index", "test-6");
Check(audit.Search(admin, new AuditQuery(Actor: "sampler")).Count == 1, "Audit search by actor");
Check(audit.Search(admin, new AuditQuery(Target: "Synthetic material", Action: AuditAction.Create)).Count == 1, "Audit search by material name");
Check(audit.Search(admin, new AuditQuery(Target: "Treatment")).Count == 2, "Both enable and disable preserved");
Check(audit.Search(admin, new AuditQuery()).Count == 6, "All preview changes and view recorded");
Throws<UnauthorizedAccessException>(() => audit.Search(driver, new AuditQuery()), "Audit read restricted");
var guard = new ConfigurationService(new PreviewConfigurationRepository(), new AuditService(new PreviewAuditRepository()));
foreach (var method in Enum.GetValues<MeasurementMethodCode>()) guard.SetMeasurementMethod(admin, method, false, "guard");
Throws<InvalidOperationException>(() => guard.SetMeasurementRequirement(admin, true, "guard"), "Mandatory measurement requires a method");
guard.SetMeasurementMethod(admin, MeasurementMethodCode.Weighbridge, true, "guard");
guard.SetMeasurementRequirement(admin, true, "guard");
Throws<InvalidOperationException>(() => guard.SetMeasurementMethod(admin, MeasurementMethodCode.Weighbridge, false, "guard"), "Last required method cannot be disabled");
Console.WriteLine($"{count} preview checks passed.");

void Check(bool condition, string name)
{
    if (!condition) throw new Exception("FAIL: " + name);
    Console.WriteLine("PASS: " + name);
    count++;
}

void Throws<T>(Action action, string name) where T : Exception
{
    try { action(); }
    catch (T) { Check(true, name); return; }
    throw new Exception("FAIL: " + name);
}
