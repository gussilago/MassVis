using MassVis.Data.Enums;

namespace MassVis.Web.ViewModels;

public sealed record ModuleOperation(string Key, string Name, string Description);
public sealed record ModulePageViewModel(FeatureCode Feature, string Controller, string Title,
    string Description, IReadOnlyList<ModuleOperation> Operations, ModuleOperation? Current = null);
