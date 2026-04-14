using Alunos.Plataforma.Application.Interfaces;
using Alunos.Plataforma.Domain.Entities.Settings;
using Alunos.Plataforma.Domain.Entities.Students;
using Alunos.Plataforma.Validations.Interfaces;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using StudentManager.Infrastructure;

public class StudentService : IStudentService
{
    private readonly AppDbContext _context;
    private readonly Configurations _configuration;
    private readonly IValidationFactory<Student> _validationFactory;

    public StudentService(
        AppDbContext context,
        IOptions<Configurations> configuration,
        IValidationFactory<Student> validationFactory)
    {
        _context = context;
        _configuration = configuration.Value;
        _validationFactory = validationFactory;
    }

    public async Task<List<Student>> GetAll()
        => await _context.Students.ToListAsync();

    public async Task<Student> GetById(int id)
        => await _context.Students.FindAsync(id);

    public async Task<Student> Create(Student student)
    {
        var validation = await _validationFactory.Validation(student);

        if (validation.Erros?.Any() == true)
            throw new ValidationException(validation.Erros.Select(e => new FluentValidation.Results.ValidationFailure("", e)));

        _context.Students.Add(student);
        await _context.SaveChangesAsync();

        return student;
    }

    public async Task Update(Student student)
    {
        var validation = await _validationFactory.Validation(student);

        if (validation.Erros?.Any() == true)
            throw new ValidationException(validation.Erros.Select(e => new FluentValidation.Results.ValidationFailure("", e)));

        _context.Students.Update(student);
        await _context.SaveChangesAsync();
    }

    public async Task Delete(int id)
    {
        var s = await _context.Students.FindAsync(id);

        if (s != null)
        {
            _context.Students.Remove(s);
            await _context.SaveChangesAsync();
        }
    }

   
}