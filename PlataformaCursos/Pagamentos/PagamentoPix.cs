namespace PlataformaCursos.Pagamentos
{
    // Herança: PagamentoPix herda de Pagamento e implementa Processar()
    public class PagamentoPix : Pagamento
    {
        public string ChavePix { get; set; }

        public PagamentoPix(decimal valor, string chavePix)
            : base(valor)
        {
            ChavePix = chavePix;
        }

        // Polimorfismo: comportamento específico de pagamento via Pix
        public override void Processar()
        {
            Console.WriteLine($"\n  Processando pagamento via Pix para chave: {ChavePix}...");
            Thread.Sleep(300); // Pix é mais rápido na simulação

            Aprovado = true;
            CodigoTransacao = GerarCodigoTransacao();

            Console.WriteLine($"  Pagamento APROVADO!");
            Console.WriteLine($"  {this}");
        }
    }
}
