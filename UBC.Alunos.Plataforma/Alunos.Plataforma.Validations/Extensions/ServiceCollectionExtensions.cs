using Alunos.Plataforma.Domain.Entities.Authentications;
using Alunos.Plataforma.Domain.Entities.Students;
using Alunos.Plataforma.Validations.Implementations;
using Alunos.Plataforma.Validations.Interfaces;
using Alunos.Plataforma.Validations.Validations;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Alunos.Plataforma.Validations.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddValidationFactory(this IServiceCollection services)
        {
            services.AddValidatorsFromAssemblyContaining<StudentValidator>();
            services.AddValidatorsFromAssemblyContaining<UserValidator>();
            services.AddScoped(typeof(IValidationFactory<>), typeof(ValidationFactory<>));
            return services;
        }
    }
}
