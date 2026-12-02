using Helpdesk.Domain.Enums;
using MediatR;

namespace Helpdesk.Application.Features.Tickets.Create;

public sealed record CreateTicketCommand(
    string Title,
    string Description,
    int RequesterId,
    TicketPriority Priority
): IRequest<int>
{
}
