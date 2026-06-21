# MAPEAMENTO DE CLASSES E RELACIONAMENTOS

## Diagrama de classes (simplificado)

```
                        ┌──────────────────┐
                        │   <<interface>>  │
                        │   IPagamento     │
                        │──────────────────│
                        │ + CodigoTransacao│
                        │ + Aprovado       │
                        │ + Processar()    │
                        └────────┬─────────┘
                                 │ implementa
                        ┌────────▼─────────┐
                        │  <<abstract>>    │
                        │   Pagamento      │
                        │──────────────────│
                        │ + Valor          │
                        │ # GerarCodigo()  │
                        │ + Processar()    │
                        └────────┬─────────┘
                   herda ┌───────┴────────┐ herda
                         │               │
              ┌──────────▼───┐     ┌──────▼────────────┐
              │ PagamentoCartao│    │  PagamentoPix     │
              │──────────────│     │──────────────────  │
              │ NumeroCartao  │    │  ChavePix          │
              │ Processar()   │    │  Processar()       │
              └──────────────┘     └───────────────────┘


 ┌────────────┐        ┌──────────────────────┐
 │   Aluno    │        │     <<abstract>>     │
 │────────────│        │        Curso         │
 │ Id         │        │──────────────────────│
 │ Nome       │        │ Id                   │
 │ Email      │        │ Titulo               │
 │ Matriculas │        │ Descricao            │
 │ AdicionarM.│        │ Aulas                │
 └─────┬──────┘        │ AdicionarAula()      │
       │               │ Tipo  (abstract)     │
       │ possui        │ Preco (abstract)     │
       │               └──────┬───────────────┘
       │                herda ┌┴──────────────┐
       │              ┌───────▼───┐   ┌────────▼────────┐
       │              │CursoGrat. │   │  CursoPago      │
       │              │───────────│   │─────────────────│
       │              │Tipo=Grat. │   │ Tipo=Pago       │
       │              │Preco=0    │   │ Preco=informado │
       │              └───────────┘   └─────────────────┘
       │
       │ 1..*       ┌──────────────────────────────┐
       └────────────►          Matricula            │
                    │──────────────────────────────│
                    │ Id                            │
                    │ Aluno  ◄──────────────────────┤
                    │ Curso  ◄──── associação        │
                    │ DataMatricula                 │
                    │ Status (StatusMatricula enum) │
                    │ Pagamento (IPagamento?)       │
                    │ Progressos                    │
                    │ RegistrarConclusaoAula()      │
                    │ CalcularProgressoPercentual() │
                    └──────────────┬────────────────┘
                                   │ contém
                        ┌──────────▼───────────┐
                        │    ProgressoAula     │
                        │──────────────────────│
                        │ Aula                 │
                        │ Concluida            │
                        │ DataConclusao        │
                        │ Concluir()           │
                        └──────────────────────┘

                        ┌──────────────────────┐
                        │       Aula           │
                        │──────────────────────│
                        │ Id                   │
                        │ Titulo               │
                        │ Conteudo             │
                        │ Ordem                │
                        └──────────────────────┘

                        ┌──────────────────────┐
                        │   StatusMatricula    │
                        │     <<enum>>         │
                        │──────────────────────│
                        │ Pendente             │
                        │ Ativa                │
                        │ Concluida            │
                        │ Cancelada            │
                        └──────────────────────┘
```

---

## Descrição detalhada das classes

### `Aluno`

- **Responsabilidade:** Representa um estudante da plataforma.
- **Encapsulamento:** A lista de matrículas é privada; o acesso externo é somente-leitura via `IReadOnlyList<Matricula>`.
- **Método `AdicionarMatricula`:** único ponto de entrada para associar uma matrícula ao aluno.

### `Aula`

- **Responsabilidade:** Representa uma aula dentro de um curso.
- **Atributo `Ordem`:** define a sequência das aulas no curso.

### `Curso` _(classe abstrata)_

- **Responsabilidade:** Define o contrato base de todos os cursos.
- **Propriedades abstratas `Tipo` e `Preco`:** obrigam as subclasses a definir seu tipo e valor.
- **Encapsulamento:** A lista de aulas é privada, manipulada somente via `AdicionarAula`.

### `CursoGratuito` _(herda de Curso)_

- **Polimorfismo:** sobrescreve `Tipo` retornando `"Gratuito"` e `Preco` retornando `0`.
- Matrículas neste curso ficam imediatamente **Ativas**.

### `CursoPago` _(herda de Curso)_

- **Polimorfismo:** sobrescreve `Tipo` retornando `"Pago"` e `Preco` com o valor do construtor.
- Matrículas neste curso ficam com status **Pendente** até o pagamento ser processado.

### `Matricula`

- **Associação:** liga `Aluno`, `Curso` e `IPagamento`.
- **Progresso:** ao ser criada, gera um `ProgressoAula` para cada aula do curso.
- **`RegistrarConclusaoAula`:** marca uma aula como concluída e verifica se o curso todo foi finalizado.
- **`CalcularProgressoPercentual`:** retorna `(aulas concluídas / total de aulas) * 100`.

### `ProgressoAula`

- **Responsabilidade:** Rastreia se uma aula específica foi concluída pelo aluno em determinada matrícula.
- **`DataConclusao`:** nula até a aula ser concluída.

### `IPagamento` _(interface)_

- **Contrato:** garante que qualquer forma de pagamento possui `CodigoTransacao`, `Aprovado` e `Processar()`.

### `Pagamento` _(classe abstrata)_

- **Responsabilidade:** Compartilha atributos comuns (`Valor`, `CodigoTransacao`, `Aprovado`) e o método `GerarCodigoTransacao()` entre todas as formas de pagamento.
- Implementa `IPagamento` mas delega `Processar()` às subclasses.

### `PagamentoCartao` _(herda de Pagamento)_

- **Polimorfismo:** `Processar()` simula aprovação via cartão de crédito.

### `PagamentoPix` _(herda de Pagamento)_

- **Polimorfismo:** `Processar()` simula aprovação via Pix.

### `StatusMatricula` _(enum)_

- `Pendente` → aguardando pagamento (cursos pagos)
- `Ativa` → acesso liberado
- `Concluida` → todas as aulas concluídas
- `Cancelada` → matrícula cancelada

### `PlataformaService`

- **Responsabilidade:** Camada de serviço que centraliza todas as listas (`_alunos`, `_cursos`, `_matriculas`) e as operações de negócio.
- Cada método valida os dados, executa a lógica e exibe mensagens de retorno no console.

---

## Relacionamentos

| De                | Para            | Tipo                                |
| ----------------- | --------------- | ----------------------------------- |
| `CursoGratuito`   | `Curso`         | Herança                             |
| `CursoPago`       | `Curso`         | Herança                             |
| `PagamentoCartao` | `Pagamento`     | Herança                             |
| `PagamentoPix`    | `Pagamento`     | Herança                             |
| `Pagamento`       | `IPagamento`    | Implementação de interface          |
| `Aluno`           | `Matricula`     | Associação (1 aluno → N matrículas) |
| `Matricula`       | `Aluno`         | Associação                          |
| `Matricula`       | `Curso`         | Associação                          |
| `Matricula`       | `IPagamento`    | Associação opcional                 |
| `Matricula`       | `ProgressoAula` | Composição (1 → N)                  |
| `ProgressoAula`   | `Aula`          | Associação                          |
| `Curso`           | `Aula`          | Composição (1 → N)                  |
