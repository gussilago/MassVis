using MassVis.Business.DTOs;
using MassVis.Business.Interfaces;
using MassVis.Data.Entities;
using MassVis.Data.Enums;
using MassVis.Data.Interfaces;

namespace MassVis.Business.Services;

public sealed class ConfigurationService : IConfigurationService
{
    private readonly IConfigurationRepository _repository;
    private readonly IAuditService _audit;

    public ConfigurationService(IConfigurationRepository repository, IAuditService audit)
    {
        _repository = repository;
        _audit = audit;
    }

    private readonly object _gate = new();

    public bool IsEnabled(FeatureCode feature) =>
        Enum.IsDefined(feature) && (FeatureCatalog.Get(feature).Required || _repository.IsFeatureEnabled(feature));

    public bool CanAccess(UserRole role, FeatureCode feature) =>
        RoleAccess.Allows(role, feature) && IsEnabled(feature);

    public bool IsMethodEnabled(MeasurementMethodCode method) =>
        Enum.IsDefined(method) && _repository.IsMeasurementMethodEnabled(method);

    public bool RequireMeasurementBeforeDelivery => _repository.RequireMeasurementBeforeDelivery;
    public IReadOnlyList<MaterialType> GetMaterialTypes() => _repository.GetMaterialTypes();

    public void SetFeature(Actor actor, FeatureCode feature, bool enabled, string correlationId)
    {
        RequireAdministrator(actor);
        if (!Enum.IsDefined(feature)) throw new ArgumentException("Okänd funktion.");
        if (FeatureCatalog.Get(feature).Required && !enabled)
            throw new InvalidOperationException("Grundfunktioner kan inte inaktiveras.");

        lock (_gate)
        {
            var old = _repository.SetFeature(feature, enabled);
            if (old != enabled)
                _audit.Record(actor, enabled ? AuditAction.Enable : AuditAction.Disable, "Feature", feature.ToString(),
                    correlationId, oldValue: old.ToString(), newValue: enabled.ToString());
        }
    }

    public void SetMeasurementMethod(Actor actor, MeasurementMethodCode method, bool enabled, string correlationId)
    {
        RequireAdministrator(actor);
        if (!Enum.IsDefined(method)) throw new ArgumentException("Okänd mätmetod.");

        lock (_gate)
        {
            if (!enabled && _repository.RequireMeasurementBeforeDelivery
                && Enum.GetValues<MeasurementMethodCode>().Count(_repository.IsMeasurementMethodEnabled) <= 1
                && _repository.IsMeasurementMethodEnabled(method))
                throw new InvalidOperationException("Minst en mätmetod måste vara aktiv när mätning är obligatorisk.");
            var old = _repository.SetMeasurementMethod(method, enabled);
            if (old != enabled)
                _audit.Record(actor, enabled ? AuditAction.Enable : AuditAction.Disable, "MeasurementMethod",
                    method.ToString(), correlationId, oldValue: old.ToString(), newValue: enabled.ToString());
        }
    }

    public void SetMeasurementRequirement(Actor actor, bool required, string correlationId)
    {
        RequireAdministrator(actor);
        lock (_gate)
        {
            if (required && !Enum.GetValues<MeasurementMethodCode>().Any(_repository.IsMeasurementMethodEnabled))
                throw new InvalidOperationException("Aktivera minst en mätmetod innan mätning görs obligatorisk.");
            bool old = _repository.RequireMeasurementBeforeDelivery;
            if (old == required) return;
            _repository.RequireMeasurementBeforeDelivery = required;
            _audit.Record(actor, AuditAction.Update, "WorkflowSetting", "RequireMeasurementBeforeDelivery",
                correlationId, oldValue: old.ToString(), newValue: required.ToString());
        }
    }

    public void AddMaterialType(Actor actor, string name, QuantityUnit unit, string correlationId)
    {
        RequireAdministrator(actor);
        name = name.Trim();
        if (name.Length is < 1 or > 100 || !Enum.IsDefined(unit))
            throw new ArgumentException("Ange ett giltigt namn och enhet.");

        lock (_gate)
        {
            var material = new MaterialType { Name = name, DefaultUnit = unit };
            _repository.AddMaterialType(material);
            _audit.Record(actor, AuditAction.Create, "MaterialType", material.Id.ToString(), correlationId,
                newValue: material.Name + " (" + material.DefaultUnit + ")");
        }
    }

    private static void RequireAdministrator(Actor actor)
    {
        if (actor.Role != UserRole.Administrator) throw new UnauthorizedAccessException();
    }
}
