namespace PlataformaCursos.Pagamentos
{
    // Classe abstrata: implementa a interface e compartilha lógica comum entre pagamentos
    public abstract class Pagamento : IPagamento
    {
        public string CodigoTransacao { get; protected set; } = string.Empty;
        public bool Aprovado { get; protected set; }
        public decimal Valor { get; set; }

        protected Pagamento(decimal valor)
        {
            Valor = valor;
        }

        // Gera um código de transação aleatório para simular uma resposta de gateway
        protected string GerarCodigoTransacao()
        {
            return $"TXN-{Guid.NewGuid().ToString("N").Substring(0, 10).ToUpper()}";
        }

        // Cada subclasse implementa o método Processar() de forma diferente (polimorfismo)
        public abstract void Processar();

        public override string ToString()
        {
            return $"Código: {CodigoTransacao} | Aprovado: {(Aprovado ? "Sim" : "Não")} | Valor: R$ {Valor:F2}";
        }
    }
}
