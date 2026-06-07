using Nauka3.Data;
using Nauka3.DTOs;

namespace Nauka3.Service;

public interface IStudentService
{
    Task<IEnumerable<StudentResponse>> GetAllAsync(CancellationToken cancellationToken);
    Task<StudentDetailsResponse> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<StudentResponse> AddAsync(CreateStudentRequest request, CancellationToken cancellationToken);
    Task UpdateAsync(int id, UpdateStudentRequest request, CancellationToken cancellationToken);
    Task DeleteAsync(int id, CancellationToken cancellationToken);
}