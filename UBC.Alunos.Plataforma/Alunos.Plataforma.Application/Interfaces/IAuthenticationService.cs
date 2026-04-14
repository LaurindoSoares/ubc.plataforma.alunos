using Alunos.Plataforma.Domain.Entities.Authentications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Alunos.Plataforma.Application.Interfaces
{
    public interface IAuthenticationService
    {
        Task<AuthenticationOutput> LoginUserAsync(bool gerarToken, User loginUsuario);
    }
}
