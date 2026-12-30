using MassVis.Business.DTOs;
using MassVis.Data.Entities;
using MassVis.Data.Enums;

namespace MassVis.Business.Interfaces;

public interface IConfigurationService
{
    bool IsEnabled(FeatureCode feature);
    bool CanAccess(UserRole role, FeatureCode feature);
    bool IsMethodEnabled(MeasurementMethodCode method);
    bool RequireMeasurementBeforeDelivery { get; }
    IReadOnlyList<MaterialType> GetMaterialTypes();
    void SetFeature(Actor actor, FeatureCode feature, bool enabled, string correlationId);
    void SetMeasurementMethod(Actor actor, MeasurementMethodCode method, bool enabled, string correlationId);
    void SetMeasurementRequirement(Actor actor, bool required, string correlationId);
    void AddMaterialType(Actor actor, string name, QuantityUnit unit, string correlationId);
}
