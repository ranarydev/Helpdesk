using Helpdesk.Domain.Enums;

namespace Helpdesk.Application.Features.Tickets.ChangeStatus;

public class ChangeTicketStatusCommand
{
    public int Id { get; set; }
    public TicketStatus Status { get; set; }
}
