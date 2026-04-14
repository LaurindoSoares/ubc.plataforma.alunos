using Alunos.Plataforma.Domain.Entities.Validations;
using System.ComponentModel.DataAnnotations;

namespace Alunos.Plataforma.Validations.Interfaces
{
    public interface IValidationFactory<T>
    {
        Task<ResultValidation> Validation(T input);
    }
}
