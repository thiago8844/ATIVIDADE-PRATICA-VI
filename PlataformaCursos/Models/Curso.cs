namespace PlataformaCursos.Models
{
    // Classe abstrata: define o contrato comum a todos os tipos de curso
    public abstract class Curso
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Descricao { get; set; }

        // Encapsulamento: aulas acessíveis somente via AdicionarAula
        private List<Aula> _aulas = new List<Aula>();
        public IReadOnlyList<Aula> Aulas => _aulas.AsReadOnly();

        // Propriedades abstratas: cada subclasse define seu tipo e preço
        public abstract string Tipo { get; }
        public abstract decimal Preco { get; }

        protected Curso(int id, string titulo, string descricao)
        {
            Id = id;
            Titulo = titulo;
            Descricao = descricao;
        }

        // Método para adicionar uma aula ao curso
        public void AdicionarAula(Aula aula)
        {
            _aulas.Add(aula);
        }

        public override string ToString()
        {
            return $"[{Id}] {Titulo} | Tipo: {Tipo} | Preço: R$ {Preco:F2} | Aulas: {_aulas.Count}";
        }
    }
}
