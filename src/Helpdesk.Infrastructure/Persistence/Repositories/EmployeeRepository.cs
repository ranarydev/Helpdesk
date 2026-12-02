using Helpdesk.Application.Abstractions.Persistence;
using Helpdesk.Domain.Entities;

namespace Helpdesk.Infrastructure.Persistence.Repositories;

public class EmployeeRepository(HelpdeskDbContext dbContext, IUnitOfWork unitOfWork) : IEmployeeRepository
{
    private readonly HelpdeskDbContext _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    private readonly IUnitOfWork _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));

    public async Task<Employee> AddAsync(Employee employee, CancellationToken cancellationToken = default)
    {
        _dbContext.Employees.Add(employee);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return employee;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var employee = _dbContext.Employees.FirstOrDefault(e => e.Id == id);
        if (employee == null)
        {
            return false;
        }

        _dbContext.Employees.Remove(employee);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }

    public Employee? GetById(int id)
    {
        var employee =  _dbContext.Employees.Where(e => e.Id == id).FirstOrDefault();
        return employee;
    }

    public async Task<bool> UpdateAsync(Employee employee, CancellationToken cancellationToken = default)
    {
        var existingEmployee = _dbContext.Employees.FirstOrDefault(e => e.Id == employee.Id);
        if (existingEmployee == null)
        {
            return false;
        }

        _dbContext.Entry(existingEmployee).CurrentValues.SetValues(employee);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}
