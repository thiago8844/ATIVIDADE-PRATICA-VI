using PlataformaCursos.Enums;
using PlataformaCursos.Pagamentos;

namespace PlataformaCursos.Models
{
    // Associação entre classes: Matricula liga Aluno + Curso + Pagamento
    public class Matricula
    {
        public int Id { get; set; }
        public Aluno Aluno { get; set; }
        public Curso Curso { get; set; }
        public DateTime DataMatricula { get; set; }
        public StatusMatricula Status { get; set; }

        // Pagamento é opcional (nulo para cursos gratuitos)
        public IPagamento? Pagamento { get; private set; }

        // Lista que acompanha o progresso de cada aula do curso
        private List<ProgressoAula> _progressos = new List<ProgressoAula>();
        public IReadOnlyList<ProgressoAula> Progressos => _progressos.AsReadOnly();

        public Matricula(int id, Aluno aluno, Curso curso)
        {
            Id = id;
            Aluno = aluno;
            Curso = curso;
            DataMatricula = DateTime.Now;

            // Cursos gratuitos ficam ativos imediatamente; pagos ficam pendentes
            Status = curso is CursoGratuito ? StatusMatricula.Ativa : StatusMatricula.Pendente;

            // Inicializa o progresso com todas as aulas do curso
            foreach (var aula in curso.Aulas)
                _progressos.Add(new ProgressoAula(aula));
        }

        // Vincula um pagamento e ativa a matrícula
        public void RegistrarPagamento(IPagamento pagamento)
        {
            Pagamento = pagamento;
            Status = StatusMatricula.Ativa;
        }

        // Marca uma aula como concluída e atualiza o status se necessário
        public void RegistrarConclusaoAula(int aulaId)
        {
            var progresso = _progressos.FirstOrDefault(p => p.Aula.Id == aulaId);

            if (progresso == null)
            {
                Console.WriteLine("Aula não encontrada nesta matrícula.");
                return;
            }

            if (progresso.Concluida)
            {
                Console.WriteLine("Esta aula já foi concluída anteriormente.");
                return;
            }

            progresso.Concluir();

            // Se todas as aulas foram concluídas, marca a matrícula como concluída
            if (_progressos.All(p => p.Concluida))
                Status = StatusMatricula.Concluida;
        }

        // Calcula o percentual de aulas concluídas
        public double CalcularProgressoPercentual()
        {
            if (_progressos.Count == 0) return 0;
            int concluidas = _progressos.Count(p => p.Concluida);
            return (double)concluidas / _progressos.Count * 100;
        }

        public override string ToString()
        {
            return $"[{Id}] {Aluno.Nome} → {Curso.Titulo} | Status: {Status} | Progresso: {CalcularProgressoPercentual():F1}% | Data: {DataMatricula:dd/MM/yyyy}";
        }
    }
}
