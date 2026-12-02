using Helpdesk.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Helpdesk.Infrastructure.Persistence;

public class HelpdeskDbContext : DbContext
{
    public DbSet<Employee> Employees { get; set; }
    public DbSet<Ticket> Tickets { get; set; }
    public DbSet<TicketComment> TicketComments { get; set; }

    public HelpdeskDbContext(DbContextOptions<HelpdeskDbContext> options) : base(options){ }
}