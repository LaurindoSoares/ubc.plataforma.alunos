using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Alunos.Plataforma.Domain.Entities.Authentications
{
    public class User
    {
        [JsonIgnore] public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
    }
}
