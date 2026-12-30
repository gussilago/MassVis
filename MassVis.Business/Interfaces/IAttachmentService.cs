using MassVis.Business.DTOs;
using MassVis.Data.Entities;
using MassVis.Data.Enums;

namespace MassVis.Business.Interfaces;

// Provisional contract, not yet registered in dependency injection.
public interface IAttachmentService
{
    Task<Attachment?> GetAttachmentAsync(Guid attachmentId, Actor actor, CancellationToken cancellationToken = default);
}
