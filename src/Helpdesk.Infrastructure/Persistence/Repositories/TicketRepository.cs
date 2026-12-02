using Helpdesk.Application.Abstractions.Persistence;
using Helpdesk.Domain.Entities;
using Helpdesk.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Helpdesk.Infrastructure.Persistence.Repositories;

public  class TicketRepository(HelpdeskDbContext dbContext, IUnitOfWork unitOfWork) : ITicketRepository
{
    private readonly HelpdeskDbContext _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    private readonly IUnitOfWork _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));

    public async Task<Ticket> AddAsync(Ticket ticket, CancellationToken cancellationToken = default)
    {
        _dbContext.Tickets.Add(ticket);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return ticket;
    }

    public async Task ChangeStatusAsync(int id, TicketStatus status, CancellationToken cancellationToken = default)
    {
        var ticket = _dbContext.Tickets.FirstOrDefault(t => t.Id == id);
        if (ticket != null)
        {
            ticket.Status = status;
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var ticket = _dbContext.Tickets.FirstOrDefault(t => t.Id == id);
        if (ticket == null)
        {
            return false;
        }

        _dbContext.Tickets.Remove(ticket);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<List<Ticket>> GetAllAsync()
    {
        return await _dbContext.Tickets
            .AsNoTracking()
            .Include(t => t.AssignedTo)
            .Include(t => t.Requester)
            .ToListAsync();
    }

    public Ticket? GetById(int id)
    {
        var ticket =  _dbContext.Tickets
            .AsNoTracking()
            .Include(t => t.AssignedTo)
            .Include(t => t.Requester)
            .Where(t => t.Id == id).FirstOrDefault();
        return ticket;
    }

    public async Task<bool> UpdateAsync(Ticket ticket, CancellationToken cancellationToken = default)
    {
        var existingTicket = _dbContext.Tickets.FirstOrDefault(t => t.Id == ticket.Id);
        if (existingTicket == null)
        {
            return false;
        }

        _dbContext.Entry(existingTicket).CurrentValues.SetValues(ticket);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}
