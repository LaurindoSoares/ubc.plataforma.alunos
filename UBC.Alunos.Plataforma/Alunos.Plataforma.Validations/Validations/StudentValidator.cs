using Alunos.Plataforma.Domain.Entities.Students;
using FluentValidation;

namespace Alunos.Plataforma.Validations.Validations
{
    public class StudentValidator : AbstractValidator<Student>
    {
        public StudentValidator()
        {
            RuleFor(x => x.Nome)
                .NotNull()
                .WithMessage("Nome não pode ser nulo")
                .NotEmpty()
                .WithMessage("Nome é obrigatório")
                .MaximumLength(150);

            RuleFor(x => x.DataNascimento)
                .NotNull()
                .WithMessage("Data de nascimento não pode ser nula")
                .LessThan(DateTime.Today)
                .WithMessage("Data de nascimento inválida");

            RuleFor(x => x.Serie)
                .GreaterThan(0)
                .WithMessage("Série deve ser maior que zero");

            RuleFor(x => x.Endereco)
                .NotNull()
                .WithMessage("Endereço não pode ser nulo")
                .NotEmpty()
                .WithMessage("Endereço é obrigatório");

            RuleFor(x => x.NomeMae)
                .NotNull()
                .WithMessage("Nome da mãe não pode ser nulo")
                .NotEmpty()
                .WithMessage("Nome da mãe é obrigatório");

            RuleFor(x => x.NotaMedia)
                .InclusiveBetween(0, 10)
                .WithMessage("Nota deve estar entre 0 e 10");

            RuleFor(x => x.Idade)
                .GreaterThan(0)
                .WithMessage("Idade deve ser maior que zero");

            RuleFor(x => x.NomePai)
                .MaximumLength(150)
                .When(x => !string.IsNullOrEmpty(x.NomePai));
        }
    }
}
