using Alunos.Plataforma.Application.Interfaces;
using Alunos.Plataforma.Domain.Entities.Authentications;
using Alunos.Plataforma.Domain.Entities.Settings;
using Alunos.Plataforma.Validations.Interfaces;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Alunos.Plataforma.Application.Implementations
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly Configurations _configuration;
        private readonly IValidationFactory<User> _validator;
        public AuthenticationService(IOptions<Configurations> configuration, IValidationFactory<User> validator)
        {
            _configuration = configuration.Value;
            _validator = validator;
        }

        public async Task<AuthenticationOutput> LoginUserAsync(bool generateToken, User userLogin)
        {
            AuthenticationOutput result = new();

            // 1. Validação (FluentValidation)
            var resultValidator = await _validator.Validation(userLogin);

            if (!resultValidator.Success)
            {
                result.Message = string.Join(", ", resultValidator.Erros);
                return result;
            }

            // 2. Validação de usuário (simples - mock ou repositório)
            // 👉 Ajuste aqui depois para banco (ex: _userRepository)
            if (userLogin.Username != "admin" || userLogin.Password != "123456")
            {
                result.Message = "Usuário ou senha inválidos";
                return result;
            }

            // 3. Gerar token
            if (generateToken)
            {
                result.AccessToken = await GenerateJwtAsync(userLogin);
            }

            return result;
        }






        private async Task<string> GenerateJwtAsync(User input)
        {

            var claims = new List<Claim>
            {
                //new Claim(ClaimTypes.Email, input.Email)
                //new Claim(ClaimTypes.Name, input.NomeCompleto)
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_configuration.JwtSettings.Secret);
            var token = tokenHandler.CreateToken(new SecurityTokenDescriptor
            {
                //Subject = new ClaimsIdentity(claims),
                Issuer = _configuration.JwtSettings.Issuer,
                Audience = _configuration.JwtSettings.Audience,
                Expires = DateTime.UtcNow.AddHours(_configuration.JwtSettings.ExpirationInHours),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key),
                SecurityAlgorithms.HmacSha256Signature)
            });
            var encodedToken = tokenHandler.WriteToken(token);
            return await Task.FromResult(encodedToken);
        }
    }
}
