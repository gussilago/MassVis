using MassVis.Data.Entities;
using MassVis.Data.Enums;
using MassVis.Data.Interfaces;

namespace MassVis.Data.Repositories;

// Synthetic, process-local preview. No external service or database.
public sealed class PreviewConfigurationRepository : IConfigurationRepository
{
    private readonly object _gate = new();
    private readonly Dictionary<FeatureCode, bool> _features = Enum.GetValues<FeatureCode>().ToDictionary(x => x, _ => true);
    private readonly Dictionary<MeasurementMethodCode, bool> _methods = Enum.GetValues<MeasurementMethodCode>().ToDictionary(x => x, _ => true);
    private readonly List<MaterialType> _materials = new();
    private bool _requiresMeasurement;

    public bool IsFeatureEnabled(FeatureCode feature)
    {
        lock (_gate) { return _features.GetValueOrDefault(feature); }
    }

    public bool SetFeature(FeatureCode feature, bool enabled)
    {
        lock (_gate) { var old = _features[feature]; _features[feature] = enabled; return old; }
    }

    public bool IsMeasurementMethodEnabled(MeasurementMethodCode method)
    {
        lock (_gate) { return _methods.GetValueOrDefault(method); }
    }

    public bool SetMeasurementMethod(MeasurementMethodCode method, bool enabled)
    {
        lock (_gate) { var old = _methods[method]; _methods[method] = enabled; return old; }
    }

    public bool RequireMeasurementBeforeDelivery
    {
        get { lock (_gate) { return _requiresMeasurement; } }
        set { lock (_gate) { _requiresMeasurement = value; } }
    }

    public IReadOnlyList<MaterialType> GetMaterialTypes()
    {
        lock (_gate) { return _materials.Select(Copy).ToArray(); }
    }

    public MaterialType? FindMaterialType(string name)
    {
        lock (_gate)
        {
            var match = _materials.FirstOrDefault(x => string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase));
            return match is null ? null : Copy(match);
        }
    }

    public void AddMaterialType(MaterialType materialType)
    {
        lock (_gate)
        {
            if (_materials.Any(x => string.Equals(x.Name, materialType.Name, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("Materialtypen finns redan.");
            _materials.Add(Copy(materialType));
        }
    }

    private static MaterialType Copy(MaterialType x) => new()
    {
        Id = x.Id, Name = x.Name, DefaultUnit = x.DefaultUnit, IsActive = x.IsActive, Description = x.Description
    };
}
