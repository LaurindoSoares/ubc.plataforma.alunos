using Alunos.Plataforma.Domain.Entities.Authentications;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Alunos.Plataforma.Validations.Validations
{
    public class UserValidator : AbstractValidator<User>
    {
        public UserValidator()
        {
           RuleFor(x => x.Username)
            .NotNull()
            .WithMessage("Username não pode ser nulo")
            .NotEmpty()
            .WithMessage("Username é obrigatório")
            .MaximumLength(100);

            RuleFor(x => x.Password)
                .NotNull()
                .WithMessage("Password não pode ser nulo")
                .NotEmpty()
                .WithMessage("Password é obrigatório")
                .MinimumLength(6)
                .WithMessage("Password deve ter no mínimo 6 caracteres");

        }        
        
    }
}
