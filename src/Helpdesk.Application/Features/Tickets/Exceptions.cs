namespace Helpdesk.Application.Features.Tickets;

public sealed class TicketNotFoundException(int id) : Exception($"Ticket with ID {id} not found.")
{
    public int Id { get; } = id;
}
