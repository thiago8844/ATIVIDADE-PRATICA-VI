using PlataformaCursos.Pagamentos;
using PlataformaCursos.Services;

// ─── PLATAFORMA DE CURSOS ─────────────────────────────────────────────────────
// Atividade Prática III – Programação Orientada a Objetos II
// ─────────────────────────────────────────────────────────────────────────────

var service = new PlataformaService();
bool executando = true;

while (executando)
{
    ExibirMenu();
    string opcao = Console.ReadLine()?.Trim() ?? "";

    switch (opcao)
    {
        case "1":  CadastrarAluno();          break;
        case "2":  CadastrarCursoGratuito();  break;
        case "3":  CadastrarCursoPago();      break;
        case "4":  AdicionarAula();           break;
        case "5":  MatricularAluno();         break;
        case "6":  RealizarPagamento();       break;
        case "7":  RegistrarConclusaoAula();  break;
        case "8":  ListarAlunos();            break;
        case "9":  ListarCursos();            break;
        case "10": ListarMatriculas();        break;
        case "0":  executando = false; Console.WriteLine("\n  Até logo!"); break;
        default:   Console.WriteLine("\n  Opção inválida. Tente novamente."); break;
    }

    if (executando)
    {
        Console.WriteLine("\n  Pressione ENTER para continuar...");
        Console.ReadLine();
    }
}

// ─── MENU ─────────────────────────────────────────────────────────────────────

void ExibirMenu()
{
    Console.Clear();
    Console.WriteLine("╔══════════════════════════════════════════════╗");
    Console.WriteLine("║         PLATAFORMA DE CURSOS ONLINE          ║");
    Console.WriteLine("╠══════════════════════════════════════════════╣");
    Console.WriteLine("║  [1]  Cadastrar aluno                        ║");
    Console.WriteLine("║  [2]  Cadastrar curso gratuito               ║");
    Console.WriteLine("║  [3]  Cadastrar curso pago                   ║");
    Console.WriteLine("║  [4]  Adicionar aula a curso                 ║");
    Console.WriteLine("║  [5]  Matricular aluno em curso              ║");
    Console.WriteLine("║  [6]  Realizar pagamento de matrícula        ║");
    Console.WriteLine("║  [7]  Registrar conclusão de aula            ║");
    Console.WriteLine("║  [8]  Listar alunos                          ║");
    Console.WriteLine("║  [9]  Listar cursos                          ║");
    Console.WriteLine("║  [10] Listar matrículas com progresso        ║");
    Console.WriteLine("║  [0]  Sair                                   ║");
    Console.WriteLine("╚══════════════════════════════════════════════╝");
    Console.Write("\n  Escolha uma opção: ");
}

// ─── AÇÕES DO MENU ────────────────────────────────────────────────────────────

void CadastrarAluno()
{
    Console.WriteLine("\n── Cadastrar Aluno ──");
    string nome  = LerString("  Nome: ");
    string email = LerString("  E-mail: ");
    service.CadastrarAluno(nome, email);
}

void CadastrarCursoGratuito()
{
    Console.WriteLine("\n── Cadastrar Curso Gratuito ──");
    string titulo   = LerString("  Título: ");
    string descricao = LerString("  Descrição: ");
    service.CadastrarCursoGratuito(titulo, descricao);
}

void CadastrarCursoPago()
{
    Console.WriteLine("\n── Cadastrar Curso Pago ──");
    string titulo    = LerString("  Título: ");
    string descricao = LerString("  Descrição: ");
    decimal preco    = LerDecimal("  Preço (R$): ");
    service.CadastrarCursoPago(titulo, descricao, preco);
}

void AdicionarAula()
{
    Console.WriteLine("\n── Adicionar Aula a Curso ──");
    ListarCursos(silencioso: false);
    int cursoId  = LerInteiro("  ID do curso: ");
    string titulo = LerString("  Título da aula: ");
    string conteudo = LerString("  Conteúdo: ");
    service.AdicionarAula(cursoId, titulo, conteudo);
}

void MatricularAluno()
{
    Console.WriteLine("\n── Matricular Aluno em Curso ──");
    ListarAlunos(silencioso: false);
    int alunoId = LerInteiro("  ID do aluno: ");
    ListarCursos(silencioso: false);
    int cursoId = LerInteiro("  ID do curso: ");
    service.MatricularAluno(alunoId, cursoId);
}

void RealizarPagamento()
{
    Console.WriteLine("\n── Realizar Pagamento ──");
    ListarMatriculas(silencioso: false);
    int matriculaId = LerInteiro("  ID da matrícula: ");

    Console.WriteLine("  Forma de pagamento:");
    Console.WriteLine("    [1] Cartão de Crédito");
    Console.WriteLine("    [2] Pix");
    string forma = LerString("  Escolha: ");

    var matricula = service.BuscarMatriculaPorId(matriculaId);
    if (matricula == null) { Console.WriteLine("  Matrícula não encontrada."); return; }

    decimal valor = matricula.Curso.Preco;
    IPagamento? pagamento = null;

    if (forma == "1")
    {
        string ultimos4 = LerString("  Últimos 4 dígitos do cartão: ");
        pagamento = new PagamentoCartao(valor, ultimos4);
    }
    else if (forma == "2")
    {
        string chave = LerString("  Chave Pix (CPF/e-mail/celular): ");
        pagamento = new PagamentoPix(valor, chave);
    }
    else
    {
        Console.WriteLine("  Forma de pagamento inválida.");
        return;
    }

    service.ProcessarPagamento(matriculaId, pagamento);
}

void RegistrarConclusaoAula()
{
    Console.WriteLine("\n── Registrar Conclusão de Aula ──");
    ListarMatriculas(silencioso: false);
    int matriculaId = LerInteiro("  ID da matrícula: ");

    var matricula = service.BuscarMatriculaPorId(matriculaId);
    if (matricula == null) { Console.WriteLine("  Matrícula não encontrada."); return; }

    Console.WriteLine($"\n  Aulas do curso \"{matricula.Curso.Titulo}\":");
    foreach (var progresso in matricula.Progressos)
        Console.WriteLine(progresso);

    int aulaId = LerInteiro("\n  ID da aula concluída: ");
    service.RegistrarConclusaoAula(matriculaId, aulaId);
}

void ListarAlunos(bool silencioso = true)
{
    var alunos = service.ObterAlunos();
    Console.WriteLine("\n── Alunos Cadastrados ──");
    if (alunos.Count == 0) { Console.WriteLine("  Nenhum aluno cadastrado."); return; }
    foreach (var aluno in alunos)
        Console.WriteLine($"  {aluno}");
}

void ListarCursos(bool silencioso = true)
{
    var cursos = service.ObterCursos();
    Console.WriteLine("\n── Cursos Cadastrados ──");
    if (cursos.Count == 0) { Console.WriteLine("  Nenhum curso cadastrado."); return; }
    foreach (var curso in cursos)
    {
        Console.WriteLine($"  {curso}");
        foreach (var aula in curso.Aulas)
            Console.WriteLine(aula);
    }
}

void ListarMatriculas(bool silencioso = true)
{
    var matriculas = service.ObterMatriculas();
    Console.WriteLine("\n── Matrículas com Progresso ──");
    if (matriculas.Count == 0) { Console.WriteLine("  Nenhuma matrícula registrada."); return; }

    foreach (var m in matriculas)
    {
        Console.WriteLine($"\n  {m}");
        foreach (var p in m.Progressos)
            Console.WriteLine(p);
    }
}

// ─── HELPERS DE LEITURA ───────────────────────────────────────────────────────

string LerString(string prompt)
{
    string? valor;
    do
    {
        Console.Write(prompt);
        valor = Console.ReadLine()?.Trim();
    } while (string.IsNullOrWhiteSpace(valor));
    return valor;
}

int LerInteiro(string prompt)
{
    int resultado;
    while (true)
    {
        Console.Write(prompt);
        if (int.TryParse(Console.ReadLine(), out resultado))
            return resultado;
        Console.WriteLine("  Entrada inválida. Digite um número inteiro.");
    }
}

decimal LerDecimal(string prompt)
{
    decimal resultado;
    while (true)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine()?.Replace(',', '.');
        if (decimal.TryParse(input, System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out resultado) && resultado >= 0)
            return resultado;
        Console.WriteLine("  Entrada inválida. Digite um valor decimal positivo.");
    }
}
