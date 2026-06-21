namespace PlataformaCursos.Models
{
    // Herança: CursoPago herda de Curso e recebe o preço no construtor
    public class CursoPago : Curso
    {
        // Armazena o preço informado no cadastro do curso
        private readonly decimal _preco;

        // Polimorfismo: sobrescreve as propriedades abstratas da classe base
        public override string Tipo => "Pago";
        public override decimal Preco => _preco;

        public CursoPago(int id, string titulo, string descricao, decimal preco)
            : base(id, titulo, descricao)
        {
            _preco = preco;
        }
    }
}
