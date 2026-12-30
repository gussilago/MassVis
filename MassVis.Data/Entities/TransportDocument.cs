using MassVis.Data.Enums;

namespace MassVis.Data.Entities;

// Preliminary domain contract; persistence mapping is deliberately deferred.
public class TransportDocument
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid DeliveryId { get; set; }
    public string WasteResponsibleParty { get; set; } = "";
    public string Origin { get; set; } = "";
    public string Destination { get; set; } = "";
    public string TransporterName { get; set; } = "";
    public string? TransporterAddress { get; set; }
    public string? TransporterRegistration { get; set; }
    public DateOnly TransportDate { get; set; }
    public Guid? AttachmentId { get; set; }
}
