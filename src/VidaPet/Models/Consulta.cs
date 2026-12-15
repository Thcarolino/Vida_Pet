// Aluno: Thiago Carolino de Carvalho
// Disciplina: 26E4_5

using VidaPet.Enums;

namespace VidaPet.Models
{
    public class Consulta
    {
        // Atributos privados
        private int id;
        private Animal animal;
        private Veterinario veterinario;
        private DateTime dataHora;
        private SituacaoConsulta situacao;
        private string observacoes;

        public const int DURACAO_MINUTOS = 30;

        // Construtor
        internal Consulta(int id, Animal animal,
                          Veterinario veterinario, DateTime dataHora)
        {
            if (id <= 0)
                throw new ArgumentException("ID inválido.");

            ArgumentNullException.ThrowIfNull(animal);
            ArgumentNullException.ThrowIfNull(veterinario);

            this.id = id;
            this.animal = animal;
            this.veterinario = veterinario;
            this.dataHora = dataHora;
            this.situacao = SituacaoConsulta.Agendada;
            this.observacoes = string.Empty;
        }

        // Propriedades públicas 
        public int Id => id;
        public Animal Animal => animal;
        public Veterinario Veterinario => veterinario;
        public DateTime DataHora => dataHora;
        public SituacaoConsulta Situacao => situacao;
        public string Observacoes => observacoes;

        // Calcular horário de término
        public DateTime ObterHorarioFim()
        {
            return dataHora.AddMinutes(DURACAO_MINUTOS);
        }

        // Cancelar consulta
        public void Cancelar()
        {
            if (situacao != SituacaoConsulta.Agendada)
                throw new InvalidOperationException(
                    "Somente consultas agendadas podem ser canceladas.");

            situacao = SituacaoConsulta.Cancelada;
        }

        // Registrar consulta realizada
        public void Realizar(Veterinario veterinario, string observacoes)
        {
            ArgumentNullException.ThrowIfNull(veterinario);

            if (this.veterinario.Id != veterinario.Id)
                throw new UnauthorizedAccessException(
                    "Somente o veterinário responsável pode realizar esta consulta.");

            if (situacao != SituacaoConsulta.Agendada)
                throw new InvalidOperationException(
                    "Somente consultas agendadas podem ser realizadas.");

            this.observacoes = observacoes?.Trim() ?? string.Empty;
            situacao = SituacaoConsulta.Realizada;
        }

        // Sobrescrita do método ToString
        public override string ToString()
        {
            return $"ID: {Id} | Animal: {Animal.Nome} | " +
                   $"Veterinário: {Veterinario.Nome} | " +
                   $"Data: {DataHora:dd/MM/yyyy HH:mm} | " +
                   $"Situação: {Situacao}";
        }
    }
}