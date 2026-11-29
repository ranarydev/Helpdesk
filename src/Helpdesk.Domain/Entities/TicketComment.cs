namespace Helpdesk.Domain.Entities;

public class TicketComment
{
    public int Id { get; set; }
    public int TicketId { get; set; }
    public int AuthorId { get; set; }
    public string Body { get; set; }
    public DateTime CreatedAt { get; set; }
    public virtual Ticket? Ticket { get; set; }
    public virtual Employee? Author { get; set; }
}
