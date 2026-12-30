using MassVis.Data.Enums;

namespace MassVis.Data.Entities;

// Preliminary domain contract; persistence mapping is deliberately deferred.
public class Attachment
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string TargetType { get; set; } = "";
    public Guid TargetId { get; set; }
    public string FileName { get; set; } = "";
    public string? StorageReference { get; set; }
    public string? ContentType { get; set; }
    public DateTimeOffset UploadedAt { get; set; }
    public string UploadedByUserId { get; set; } = "";
}
