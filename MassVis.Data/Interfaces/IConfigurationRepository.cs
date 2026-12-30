using MassVis.Data.Entities;
using MassVis.Data.Enums;

namespace MassVis.Data.Interfaces;

public interface IConfigurationRepository
{
    bool IsFeatureEnabled(FeatureCode feature);
    bool SetFeature(FeatureCode feature, bool enabled);
    bool IsMeasurementMethodEnabled(MeasurementMethodCode method);
    bool SetMeasurementMethod(MeasurementMethodCode method, bool enabled);
    bool RequireMeasurementBeforeDelivery { get; set; }
    IReadOnlyList<MaterialType> GetMaterialTypes();
    MaterialType? FindMaterialType(string name);
    void AddMaterialType(MaterialType materialType);
}
