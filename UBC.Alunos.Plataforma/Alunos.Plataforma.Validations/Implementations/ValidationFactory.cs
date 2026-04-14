using Alunos.Plataforma.Domain.Entities.Validations;
using Alunos.Plataforma.Validations.Interfaces;
using FluentValidation;
using System.ComponentModel.DataAnnotations;

namespace Alunos.Plataforma.Validations.Implementations
{
    public class ValidationFactory<T> : IValidationFactory<T>
    {
        private readonly IValidator<T> _validator;
        public ValidationFactory(IValidator<T> validator)
        {
            _validator = validator;

        }
        public async Task<ResultValidation> Validation(T input)
        {
            var resultValidation = await _validator.ValidateAsync(input);

            ResultValidation output = new ResultValidation();
            if (!resultValidation.IsValid)
            {
                output.Erros = (from x in resultValidation.Errors
                                select x.ErrorMessage).ToList();
            }

            return output;
        }
    }
}
