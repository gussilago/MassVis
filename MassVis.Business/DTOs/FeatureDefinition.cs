using MassVis.Data.Enums;

namespace MassVis.Business.DTOs;

public sealed record FeatureDefinition(FeatureCode Code, string Name, string Description, bool Required = false);
