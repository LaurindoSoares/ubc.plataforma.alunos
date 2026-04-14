namespace Alunos.Plataforma.Domain.Entities.Validations
{
    public class ResultValidation
    {
        public bool Success { get => Erros == null || !Erros.Any(); }

        public IList<string> Erros { get; set; }
    }
}
