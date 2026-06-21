using PlataformaCursos.Models;

namespace PlataformaCursos.Models
{
    // Representa um aluno da plataforma
    public class Aluno
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }

        // Encapsulamento: lista privada, acessada somente pelo método AdicionarMatricula
        private List<Matricula> _matriculas = new List<Matricula>();
        public IReadOnlyList<Matricula> Matriculas => _matriculas.AsReadOnly();

        public Aluno(int id, string nome, string email)
        {
            Id = id;
            Nome = nome;
            Email = email;
        }

        // Método para vincular uma matrícula ao aluno
        public void AdicionarMatricula(Matricula matricula)
        {
            _matriculas.Add(matricula);
        }

        public override string ToString()
        {
            return $"[{Id}] {Nome} | {Email} | Matrículas: {_matriculas.Count}";
        }
    }
}
