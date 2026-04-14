using Alunos.Plataforma.Domain.Entities.Students;
using Microsoft.EntityFrameworkCore;
using StudentManager.Infrastructure;
using System.Globalization;

namespace Alunos.Plataforma.Infrastructure.Data.Seed;

public static class StudentSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        Console.WriteLine("SEED EXECUTANDO...");
        if (await context.Students.AnyAsync())
            return;

        var path = Path.Combine(AppContext.BaseDirectory, "Data", "students.csv");

        if (!File.Exists(path))
            return;

        var lines = await File.ReadAllLinesAsync(path);

        var students = new List<Student>();

        foreach (var line in lines.Skip(1)) // pula header
        {
            var data = line.Split(',');

            var student = new Student
            {
                Nome = data[0],
                Idade = int.Parse(data[1]),
                Serie = int.Parse(data[2]),
                NotaMedia = double.Parse(data[3], CultureInfo.InvariantCulture),
                Endereco = data[4].Replace("\"", ""),
                NomePai = data[5].Replace("\"", ""),
                NomeMae = data[6].Replace("\"", ""),
                DataNascimento = DateTime.Parse(data[7].Replace("\"", ""))
            };

            students.Add(student);
        }

        await context.Students.AddRangeAsync(students);
        await context.SaveChangesAsync();
    }
}