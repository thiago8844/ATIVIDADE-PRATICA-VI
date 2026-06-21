namespace PlataformaCursos.Models
{
    // Registra se o aluno concluiu uma aula específica dentro de uma matrícula
    public class ProgressoAula
    {
        public Aula Aula { get; set; }
        public bool Concluida { get; private set; }
        public DateTime? DataConclusao { get; private set; }  // Nulo enquanto não concluída

        public ProgressoAula(Aula aula)
        {
            Aula = aula;
            Concluida = false;
            DataConclusao = null;
        }

        // Marca a aula como concluída e registra a data/hora
        public void Concluir()
        {
            Concluida = true;
            DataConclusao = DateTime.Now;
        }

        public override string ToString()
        {
            string status = Concluida ? $"Concluída em {DataConclusao:dd/MM/yyyy HH:mm}" : "Pendente";
            return $"    [{(Concluida ? "X" : " ")}] Aula {Aula.Ordem}: {Aula.Titulo} - {status}";
        }
    }
}
