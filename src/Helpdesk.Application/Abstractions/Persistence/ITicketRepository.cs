using Helpdesk.Domain.Entities;
using Helpdesk.Domain.Enums;

namespace Helpdesk.Application.Abstractions.Persistence;

public interface ITicketRepository
{
    Ticket? GetById(int id);

    Task<List<Ticket>> GetAllAsync();

    Task<Ticket> AddAsync(Ticket ticket, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(Ticket ticket, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);

    Task ChangeStatusAsync(int id, TicketStatus status, CancellationToken cancellationToken = default);
}
