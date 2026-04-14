using Alunos.Plataforma.Domain.Entities.Students;

public static class StudentMapper
{
    public static Student ToEntity(this StudentRequestDto dto)
    {
        return new Student
        {
            Nome = dto.Nome,
            Idade = dto.Idade,
            Serie = dto.Serie,
            NotaMedia = dto.NotaMedia,
            Endereco = dto.Endereco,
            NomePai = dto.NomePai,
            NomeMae = dto.NomeMae,
            DataNascimento = dto.DataNascimento
        };
    }

    public static StudentResponseDto ToResponse(this Student s)
    {
        return new StudentResponseDto
        {
            Id = s.Id,
            Nome = s.Nome,
            Idade = s.Idade,
            Serie = s.Serie,
            NotaMedia = s.NotaMedia,
            Endereco = s.Endereco,
            NomePai = s.NomePai,
            NomeMae = s.NomeMae,
            DataNascimento = s.DataNascimento
        };
    }
}