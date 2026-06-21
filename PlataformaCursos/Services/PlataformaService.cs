using PlataformaCursos.Enums;
using PlataformaCursos.Models;
using PlataformaCursos.Pagamentos;

namespace PlataformaCursos.Services
{
    // Serviço central: controla todas as listas em memória e operações da plataforma
    public class PlataformaService
    {
        // Listas em memória substituindo um banco de dados
        private List<Aluno> _alunos = new List<Aluno>();
        private List<Curso> _cursos = new List<Curso>();
        private List<Matricula> _matriculas = new List<Matricula>();

        // Contadores de IDs para garantir unicidade
        private int _nextAlunoId = 1;
        private int _nextCursoId = 1;
        private int _nextAulaId = 1;
        private int _nextMatriculaId = 1;

        // ──────────────────────────────────────────────
        // ALUNOS
        // ──────────────────────────────────────────────

        public Aluno CadastrarAluno(string nome, string email)
        {
            // Verifica e-mail duplicado
            if (_alunos.Any(a => a.Email.Equals(email, StringComparison.OrdinalIgnoreCase)))
            {
                Console.WriteLine("  Já existe um aluno com este e-mail.");
                return null!;
            }

            var aluno = new Aluno(_nextAlunoId++, nome, email);
            _alunos.Add(aluno);
            Console.WriteLine($"  Aluno cadastrado: {aluno}");
            return aluno;
        }

        public List<Aluno> ObterAlunos() => _alunos;

        public Aluno? BuscarAlunoPorId(int id) =>
            _alunos.FirstOrDefault(a => a.Id == id);

        // ──────────────────────────────────────────────
        // CURSOS
        // ──────────────────────────────────────────────

        public Curso CadastrarCursoGratuito(string titulo, string descricao)
        {
            var curso = new CursoGratuito(_nextCursoId++, titulo, descricao);
            _cursos.Add(curso);
            Console.WriteLine($"  Curso gratuito cadastrado: {curso}");
            return curso;
        }

        public Curso CadastrarCursoPago(string titulo, string descricao, decimal preco)
        {
            var curso = new CursoPago(_nextCursoId++, titulo, descricao, preco);
            _cursos.Add(curso);
            Console.WriteLine($"  Curso pago cadastrado: {curso}");
            return curso;
        }

        public List<Curso> ObterCursos() => _cursos;

        public Curso? BuscarCursoPorId(int id) =>
            _cursos.FirstOrDefault(c => c.Id == id);

        // ──────────────────────────────────────────────
        // AULAS
        // ──────────────────────────────────────────────

        public Aula? AdicionarAula(int cursoId, string titulo, string conteudo)
        {
            var curso = BuscarCursoPorId(cursoId);
            if (curso == null)
            {
                Console.WriteLine("  Curso não encontrado.");
                return null;
            }

            int ordem = curso.Aulas.Count + 1;
            var aula = new Aula(_nextAulaId++, titulo, conteudo, ordem);
            curso.AdicionarAula(aula);
            Console.WriteLine($"  Aula adicionada: {aula}");
            return aula;
        }

        // ──────────────────────────────────────────────
        // MATRÍCULAS
        // ──────────────────────────────────────────────

        public Matricula? MatricularAluno(int alunoId, int cursoId)
        {
            var aluno = BuscarAlunoPorId(alunoId);
            if (aluno == null) { Console.WriteLine("  Aluno não encontrado."); return null; }

            var curso = BuscarCursoPorId(cursoId);
            if (curso == null) { Console.WriteLine("  Curso não encontrado."); return null; }

            // Impede matrícula duplicada no mesmo curso
            bool jaMatriculado = _matriculas.Any(m =>
                m.Aluno.Id == alunoId && m.Curso.Id == cursoId &&
                m.Status != StatusMatricula.Cancelada);

            if (jaMatriculado)
            {
                Console.WriteLine("  Aluno já está matriculado neste curso.");
                return null;
            }

            // Avisa que o curso pago exige pagamento
            if (curso is CursoPago)
                Console.WriteLine($"  Atenção: este curso custa R$ {curso.Preco:F2}. Registre o pagamento para ativar a matrícula.");

            var matricula = new Matricula(_nextMatriculaId++, aluno, curso);
            _matriculas.Add(matricula);
            aluno.AdicionarMatricula(matricula);

            Console.WriteLine($"  Matrícula criada: {matricula}");
            return matricula;
        }

        public List<Matricula> ObterMatriculas() => _matriculas;

        public Matricula? BuscarMatriculaPorId(int id) =>
            _matriculas.FirstOrDefault(m => m.Id == id);

        // ──────────────────────────────────────────────
        // PAGAMENTOS
        // ──────────────────────────────────────────────

        public void ProcessarPagamento(int matriculaId, IPagamento pagamento)
        {
            var matricula = BuscarMatriculaPorId(matriculaId);
            if (matricula == null)
            {
                Console.WriteLine("  Matrícula não encontrada.");
                return;
            }

            if (matricula.Curso is not CursoPago)
            {
                Console.WriteLine("  Esta matrícula é de um curso gratuito, não requer pagamento.");
                return;
            }

            if (matricula.Status == StatusMatricula.Ativa)
            {
                Console.WriteLine("  Esta matrícula já está ativa (pagamento já realizado).");
                return;
            }

            pagamento.Processar();

            if (pagamento.Aprovado)
            {
                matricula.RegistrarPagamento(pagamento);
                Console.WriteLine($"  Matrícula ativada com sucesso!");
            }
            else
            {
                Console.WriteLine("  Pagamento não aprovado. Tente novamente.");
            }
        }

        // ──────────────────────────────────────────────
        // PROGRESSO
        // ──────────────────────────────────────────────

        public void RegistrarConclusaoAula(int matriculaId, int aulaId)
        {
            var matricula = BuscarMatriculaPorId(matriculaId);
            if (matricula == null) { Console.WriteLine("  Matrícula não encontrada."); return; }

            if (matricula.Status != StatusMatricula.Ativa)
            {
                Console.WriteLine($"  Matrícula com status '{matricula.Status}'. Apenas matrículas ativas podem registrar progresso.");
                return;
            }

            matricula.RegistrarConclusaoAula(aulaId);
            Console.WriteLine($"  Progresso atualizado: {matricula.CalcularProgressoPercentual():F1}% concluído.");

            if (matricula.Status == StatusMatricula.Concluida)
                Console.WriteLine("  Parabéns! O curso foi concluído!");
        }
    }
}
