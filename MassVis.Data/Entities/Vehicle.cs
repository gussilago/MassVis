using MassVis.Data.Enums;

namespace MassVis.Data.Entities;

// Preliminary domain contract; persistence mapping is deliberately deferred.
public class Vehicle
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string RegistrationNumber { get; set; } = "";
    public string? Description { get; set; }
    public decimal? BedCapacityCubicMetres { get; set; }
    public decimal? PayloadTonnes { get; set; }
    public bool IsActive { get; set; } = true;
}
