using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Alunos.Plataforma.Domain.Entities.Authentications
{
    public class AuthenticationOutput
    {
        public string AccessToken { get; set; }

        [JsonIgnore]
        public string Message { get; set; }

        [JsonIgnore]
        public bool Success { get; set; }
    }
}
