using MassVis.Business.DTOs;
using MassVis.Data.Entities;
using MassVis.Data.Enums;

namespace MassVis.Web.ViewModels;

public sealed record FeatureOption(FeatureDefinition Definition, bool Enabled);
public sealed record MeasurementMethodOption(MeasurementMethodCode Code, bool Enabled);
public sealed record ConfigurationViewModel(IReadOnlyList<FeatureOption> Features,
    IReadOnlyList<MeasurementMethodOption> MeasurementMethods, bool RequireMeasurementBeforeDelivery,
    IReadOnlyList<MaterialType> MaterialTypes);
