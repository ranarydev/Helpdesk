using Helpdesk.Domain.Entities;

namespace Helpdesk.Application.Abstractions.Persistence;

public interface IEmployeeRepository
{
    Employee? GetById(int id);

    Task<Employee> AddAsync(Employee employee, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(Employee employee, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}