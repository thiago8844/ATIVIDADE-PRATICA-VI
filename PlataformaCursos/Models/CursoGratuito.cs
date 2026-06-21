namespace PlataformaCursos.Models
{
    // Herança: CursoGratuito herda de Curso e implementa as propriedades abstratas
    public class CursoGratuito : Curso
    {
        // Polimorfismo: sobrescreve as propriedades abstratas da classe base
        public override string Tipo => "Gratuito";
        public override decimal Preco => 0;

        public CursoGratuito(int id, string titulo, string descricao)
            : base(id, titulo, descricao)
        {
        }
    }
}
