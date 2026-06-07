using Microsoft.EntityFrameworkCore;
using Nauka3.Data;
using Nauka3.DTOs;
using Nauka3.Exceptions;
using Nauka3.Infrastructure;

namespace Nauka3.Service;

public class StudentService(AppDbContext context) : IStudentService
{
    public async Task<IEnumerable<StudentResponse>> GetAllAsync(CancellationToken cancellationToken)
    {

        return await context.Students.Select( st => new StudentResponse(
            st.Id,
            st.FirstName,
            st.LastName,
            st.Pesel,
            st.Phone
            
        )).ToListAsync(cancellationToken);

    }

    public async Task<StudentDetailsResponse> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await context.Students.Where(s => s.Id == id)
                   .Select(st => new StudentDetailsResponse(
                       st.Id,
                       st.FirstName,
                       st.LastName,
                       st.Pesel,
                       st.Phone,
                       st.StudentCourses.Select(sc => new CurseResponse(
                           sc.CourseId,
                           sc.Course.Name
                       ))
                   )).FirstOrDefaultAsync(cancellationToken)
               ?? throw new NotFoundException($"Student with id {id} not found");
    }
    public async Task<StudentResponse> AddAsync(CreateStudentRequest request, CancellationToken cancellationToken)
    {
        var student = new Student
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Pesel = request.Pesel,
            Phone = request.Phone
        };
        
        context.Add(student);
        await context.SaveChangesAsync(cancellationToken);

        return new StudentResponse(student.Id, student.FirstName, student.LastName, student.Pesel, student.Phone);
    }

    public async Task UpdateAsync(int id, UpdateStudentRequest request, CancellationToken cancellationToken)
    {
        var student = await context.Students.FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

        if (student is null)
        {
            throw new NotFoundException($"Studenci z id {id} nie istnieje");
        }

        student.FirstName = request.FirstName;
        student.LastName = request.LastName;
        student.Pesel = request.Pesel;
        student.Phone = request.Phone;
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var student = await context.Students.FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
        if (student is null)
        {
            throw new NotFoundException($"Studenci z id {id} nie istnieje");
        }
        
        context.Students.Remove(student);
        await context.SaveChangesAsync(cancellationToken);
    }
}