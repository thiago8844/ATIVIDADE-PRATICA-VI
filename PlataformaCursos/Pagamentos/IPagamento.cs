namespace PlataformaCursos.Pagamentos
{
    // Interface: define o contrato que todo pagamento deve cumprir
    public interface IPagamento
    {
        string CodigoTransacao { get; }
        bool Aprovado { get; }

        // Método polimórfico: cada forma de pagamento implementa sua própria lógica
        void Processar();
    }
}
