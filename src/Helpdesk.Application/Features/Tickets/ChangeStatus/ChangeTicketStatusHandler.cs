using Helpdesk.Application.Abstractions.Persistence;

namespace Helpdesk.Application.Features.Tickets.ChangeStatus;

public class ChangeTicketStatusHandler
{
    private readonly ITicketRepository ticketsRepository;
    private readonly IUnitOfWork unitOfWork;

    public ChangeTicketStatusHandler(ITicketRepository tickets, IUnitOfWork unitOfWork)
    {
        this.ticketsRepository = tickets;
        this.unitOfWork = unitOfWork;
    }

    public async Task Handle(ChangeTicketStatusCommand request, CancellationToken cancellationToken) 
    {
        var ticket = ticketsRepository.GetById(request.Id);
        if (ticket == null)
        {
            throw new TicketNotFoundException(request.Id);
        }

        await ticketsRepository.ChangeStatusAsync(request.Id, request.Status, cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
