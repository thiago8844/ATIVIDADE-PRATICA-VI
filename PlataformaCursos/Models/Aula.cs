namespace PlataformaCursos.Models
{
    // Representa uma aula dentro de um curso
    public class Aula
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Conteudo { get; set; }
        public int Ordem { get; set; }  // Posição da aula dentro do curso

        public Aula(int id, string titulo, string conteudo, int ordem)
        {
            Id = id;
            Titulo = titulo;
            Conteudo = conteudo;
            Ordem = ordem;
        }

        public override string ToString()
        {
            return $"  Aula {Ordem}: [{Id}] {Titulo}";
        }
    }
}
