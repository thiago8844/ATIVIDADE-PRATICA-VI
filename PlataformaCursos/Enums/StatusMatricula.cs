namespace PlataformaCursos.Enums
{
    // Representa os possíveis estados de uma matrícula
    public enum StatusMatricula
    {
        Pendente,       // Matrícula criada, aguardando pagamento (para cursos pagos)
        Ativa,          // Aluno com acesso liberado ao curso
        Concluida,      // Aluno concluiu todas as aulas
        Cancelada       // Matrícula cancelada
    }
}
