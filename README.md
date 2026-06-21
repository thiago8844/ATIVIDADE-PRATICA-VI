# ATIVIDADE-PRATICA-III – Plataforma de Cursos Online

**Disciplina:** Programação Orientada a Objetos II  
**Linguagem:** C# (.NET 8) – Console Application  
**Paradigma:** Orientação a Objetos (POO)

---

## Descrição

Simulação de uma plataforma de cursos online com gerenciamento de alunos, cursos, aulas, matrículas e pagamentos. Todo o armazenamento é feito em memória usando `List<T>`, sem banco de dados.

---

## Pré-requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) instalado

Para verificar:

```bash
dotnet --version
```

---

## Como executar

1. Acesse a pasta do projeto:

```bash
cd ATIVIDADE-PRATICA-III/PlataformaCursos
```

2. Execute o projeto:

```bash
dotnet run
```

---

## Estrutura de pastas

```
ATIVIDADE-PRATICA-III/
├── README.md
├── MAPEAMENTO.md
└── PlataformaCursos/
    ├── PlataformaCursos.csproj
    ├── Program.cs              ← Menu principal
    ├── Models/
    │   ├── Aluno.cs
    │   ├── Aula.cs
    │   ├── Curso.cs            ← Classe abstrata
    │   ├── CursoGratuito.cs    ← Herda de Curso
    │   ├── CursoPago.cs        ← Herda de Curso
    │   ├── Matricula.cs
    │   └── ProgressoAula.cs
    ├── Pagamentos/
    │   ├── IPagamento.cs       ← Interface
    │   ├── Pagamento.cs        ← Classe abstrata
    │   ├── PagamentoCartao.cs  ← Herda de Pagamento
    │   └── PagamentoPix.cs     ← Herda de Pagamento
    ├── Services/
    │   └── PlataformaService.cs
    └── Enums/
        └── StatusMatricula.cs
```

---

## Funcionalidades do menu

| Opção | Descrição                       |
| ----- | ------------------------------- |
| 1     | Cadastrar aluno                 |
| 2     | Cadastrar curso gratuito        |
| 3     | Cadastrar curso pago            |
| 4     | Adicionar aula a curso          |
| 5     | Matricular aluno em curso       |
| 6     | Realizar pagamento de matrícula |
| 7     | Registrar conclusão de aula     |
| 8     | Listar alunos                   |
| 9     | Listar cursos                   |
| 10    | Listar matrículas com progresso |
| 0     | Sair                            |

---

## Conceitos de POO aplicados

| Conceito          | Onde é usado                                                                                              |
| ----------------- | --------------------------------------------------------------------------------------------------------- |
| Classes e Objetos | Todas as classes do projeto                                                                               |
| Encapsulamento    | Listas privadas em `Aluno`, `Curso`, `Matricula`                                                          |
| Herança           | `CursoGratuito` e `CursoPago` herdam de `Curso`; `PagamentoCartao` e `PagamentoPix` herdam de `Pagamento` |
| Classe Abstrata   | `Curso` e `Pagamento`                                                                                     |
| Interface         | `IPagamento`                                                                                              |
| Polimorfismo      | Propriedades `Tipo`/`Preco` sobrepostas; método `Processar()` sobrepostos                                 |
| Enum              | `StatusMatricula`                                                                                         |
| Associação        | `Matricula` associa `Aluno`, `Curso` e `IPagamento`                                                       |
| Listas em memória | `List<Aluno>`, `List<Curso>`, `List<Matricula>` em `PlataformaService`                                    |
