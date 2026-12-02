using Helpdesk.Domain.Entities;

namespace Helpdesk.Application.Abstractions.Persistence;

public interface ITicketCommentRepository
{
    Task<List<TicketComment>> GetAllTicketCommentsAsync(int ticketId, CancellationToken cancellationToken = default);

    Task<TicketComment> AddAsync(int ticketId, TicketComment ticketComment, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(int ticketId, TicketComment ticketComment, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
