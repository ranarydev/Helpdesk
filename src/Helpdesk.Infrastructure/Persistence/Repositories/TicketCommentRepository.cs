using Helpdesk.Application.Abstractions.Persistence;
using Helpdesk.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Helpdesk.Infrastructure.Persistence.Repositories;

public class TicketCommentRepository(HelpdeskDbContext dbContext, IUnitOfWork unitOfWork) : ITicketCommentRepository
{
    private readonly HelpdeskDbContext _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    private readonly IUnitOfWork _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));

    public async Task<List<TicketComment>> GetAllTicketCommentsAsync(int ticketId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.TicketComments
            .AsNoTracking()
            .Include(x => x.Author)
            .Where(tc => tc.TicketId == ticketId)
            .ToListAsync(cancellationToken);
    }

    public async Task<TicketComment> AddAsync(int ticketId, TicketComment ticketComment, CancellationToken cancellationToken = default)
    {
        ticketComment.TicketId = ticketId;
        _dbContext.TicketComments.Add(ticketComment);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return ticketComment;
    }

    public async Task<bool> UpdateAsync(int ticketId, TicketComment ticketComment, CancellationToken cancellationToken = default)
    {
        var existingTicketComment = await _dbContext.TicketComments.FirstOrDefaultAsync(tc => tc.Id == ticketComment.Id && tc.TicketId == ticketId, cancellationToken);
        if (existingTicketComment == null)
        {
            return false;
        }

        existingTicketComment.Body = ticketComment.Body;
        existingTicketComment.CreatedAt = DateTime.UtcNow;

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var ticketComment = await _dbContext.TicketComments.FirstOrDefaultAsync(tc => tc.Id == id, cancellationToken);
        if (ticketComment == null)
        {
            return false;
        }

        _dbContext.TicketComments.Remove(ticketComment);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}
