using System.ComponentModel.DataAnnotations;

namespace Helpdesk.Domain.Entities;

public class Employee
{
    public int Id { get; set; }
    [Required]
    public string Email { get; set; }
    [Required]
    public string LastName { get; set; }
    [Required]
    public string FirstName { get; set; }
}
