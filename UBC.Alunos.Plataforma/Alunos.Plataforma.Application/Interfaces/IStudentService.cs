using Alunos.Plataforma.Domain.Entities.Students;

namespace Alunos.Plataforma.Application.Interfaces
{
    public interface IStudentService
    {
        Task<List<Student>> GetAll();
        Task<Student> GetById(int id);
        Task<Student> Create(Student student);
        Task Update(Student student);
        Task Delete(int id);

    }
}
