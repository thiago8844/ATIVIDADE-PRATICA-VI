namespace PlataformaCursos.Pagamentos
{
    // Herança: PagamentoCartao herda de Pagamento e implementa Processar()
    public class PagamentoCartao : Pagamento
    {
        public string NumeroCartao { get; set; }  // Apenas os últimos 4 dígitos (simulação)

        public PagamentoCartao(decimal valor, string numeroCartao)
            : base(valor)
        {
            NumeroCartao = numeroCartao;
        }

        // Polimorfismo: comportamento específico de pagamento por cartão
        public override void Processar()
        {
            Console.WriteLine($"\n  Processando pagamento via Cartão de Crédito **** {NumeroCartao}...");
            Thread.Sleep(500); // Simula latência de processamento

            Aprovado = true;
            CodigoTransacao = GerarCodigoTransacao();

            Console.WriteLine($"  Pagamento APROVADO!");
            Console.WriteLine($"  {this}");
        }
    }
}
