// Aluno: Thiago Carolino de Carvalho
// Disciplina: 26E4_5

namespace VidaPet.Models
{
    public abstract class Funcionario
    {
        // Atributos privados
        private int id;
        private string nome;

        // Construtor protegido
        protected Funcionario(int id, string nome)
        {
            if (id <= 0)
                throw new ArgumentException("ID inválido.");

            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException("Informe o nome do funcionário.");

            this.id = id;
            this.nome = nome.Trim();
        }

        // Propriedades públicas
        public int Id => id;
        public string Nome => nome;

        // Método abstrato
        public abstract void ExibirMenu(Clinica clinica);

protected void ExibirDetalhesConsulta(Consulta consulta){
    
    Console.WriteLine($"\nID: {consulta.Id}");
    Console.WriteLine($"Animal: {consulta.Animal.Nome}");
    Console.WriteLine($"Veterinário: {consulta.Veterinario.Nome}");
    Console.WriteLine($"Data: {consulta.DataHora:dd/MM/yyyy}");
    Console.WriteLine($"Horário: {consulta.DataHora:HH:mm}");
    Console.WriteLine($"Situação: {consulta.Situacao}");

    Console.WriteLine(
        $"Observações: {(string.IsNullOrWhiteSpace(consulta.Observacoes)
            ? "Nenhuma observação registrada."
            : consulta.Observacoes)}");
}
    }
}