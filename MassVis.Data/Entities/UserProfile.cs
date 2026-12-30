using MassVis.Data.Enums;

namespace MassVis.Data.Entities;

// Preliminary domain contract; persistence mapping is deliberately deferred.
public class UserProfile
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string ExternalUserId { get; set; } = "";
    public string DisplayName { get; set; } = "";
    public UserRole Role { get; set; }
    public bool IsActive { get; set; } = true;
}
