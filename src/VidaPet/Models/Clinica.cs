// Aluno: Thiago Carolino de Carvalho
// Disciplina: 26E4_5

using VidaPet.Enums;

namespace VidaPet.Models
{
    public class Clinica
    {
        // Coleções privadas
        private List<Animal> animais;
        private List<Veterinario> veterinarios;
        private List<Consulta> consultas;

        // Construtor
        public Clinica()
        {
            animais = new List<Animal>();
            veterinarios = new List<Veterinario>();
            consultas = new List<Consulta>();
        }

        // UC01 - Cadastrar animal
        public void CadastrarAnimal(Animal animal)
        {
            ArgumentNullException.ThrowIfNull(animal);

            if (animais.Any(a => a.Id == animal.Id))
                throw new InvalidOperationException(
                    "Já existe um animal com esse ID.");

            animais.Add(animal);
        }

        // UC02 - Cadastrar veterinário
        public void CadastrarVeterinario(Veterinario veterinario)
        {
            ArgumentNullException.ThrowIfNull(veterinario);

            if (veterinarios.Any(v => v.Id == veterinario.Id))
                throw new InvalidOperationException(
                    "Já existe um veterinário com esse ID.");

            if (veterinarios.Any(v => string.Equals(
                v.CRMV, veterinario.CRMV,
                StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException(
                    "Já existe um veterinário com esse CRMV.");
            }

            veterinarios.Add(veterinario);
        }

        // Buscar animal
        public Animal BuscarAnimal(int id)
        {
            return animais.FirstOrDefault(a => a.Id == id)
                ?? throw new KeyNotFoundException(
                    "Animal não encontrado.");
        }

        // Buscar veterinário
        public Veterinario BuscarVeterinario(int id)
        {
            return veterinarios.FirstOrDefault(v => v.Id == id)
                ?? throw new KeyNotFoundException(
                    "Veterinário não encontrado.");
        }

        // Buscar consulta
        public Consulta BuscarConsulta(int id)
        {
            return consultas.FirstOrDefault(c => c.Id == id)
                ?? throw new KeyNotFoundException(
                    "Consulta não encontrada.");
        }

        // Validar agendamento
        public void ValidarAgendamento(
            int animalId, int veterinarioId, DateTime dataHora)
        {
            BuscarAnimal(animalId);
            BuscarVeterinario(veterinarioId);

            ValidarHorario(dataHora);
            VerificarConflito(veterinarioId, dataHora);
        }

        // UC03 - Agendar consulta
        public Consulta AgendarConsulta(
            int animalId, int veterinarioId, DateTime dataHora)
        {
            ValidarAgendamento(animalId, veterinarioId, dataHora);

            Animal animal = BuscarAnimal(animalId);
            Veterinario veterinario = BuscarVeterinario(veterinarioId);

            int id = consultas.Count == 0
                ? 1
                : consultas.Max(c => c.Id) + 1;

            Consulta consulta = new Consulta(
                id, animal, veterinario, dataHora);

            consultas.Add(consulta);

            return consulta;
        }

        // UC04 - Cancelar consulta
        public void CancelarConsulta(int id)
        {
            Consulta consulta = BuscarConsulta(id);

            consulta.Cancelar();
        }

        // UC05 - Consultar agenda
        public List<Consulta> ConsultarAgenda(
            int veterinarioId, DateTime data)
        {
            BuscarVeterinario(veterinarioId);

            return consultas
                .Where(c => c.Veterinario.Id == veterinarioId
                         && c.DataHora.Date == data.Date)
                .OrderBy(c => c.DataHora)
                .ToList();
        }

        // UC06 - Registrar consulta realizada
        public void RealizarConsulta(
            int id, Veterinario veterinario, string observacoes)
        {
            Consulta consulta = BuscarConsulta(id);

            consulta.Realizar(veterinario, observacoes);
        }

        // Listar animais
        public List<Animal> ListarAnimais()
        {
            return new List<Animal>(animais);
        }

        // Listar veterinários
        public List<Veterinario> ListarVeterinarios()
        {
            return new List<Veterinario>(veterinarios);
        }

        // Listar consultas
        public List<Consulta> ListarConsultas()
        {
            return new List<Consulta>(consultas);
        }

        // Validar horário de funcionamento
        private void ValidarHorario(DateTime dataHora)
        {
            if (dataHora < DateTime.Now)
                throw new ArgumentException(
                    "Não é permitido agendar consultas no passado.");

            if (dataHora.DayOfWeek == DayOfWeek.Saturday ||
                dataHora.DayOfWeek == DayOfWeek.Sunday)
            {
                throw new ArgumentException(
                    "A clínica funciona de segunda a sexta-feira.");
            }

            TimeSpan abertura = new TimeSpan(8, 0, 0);
            TimeSpan fechamento = new TimeSpan(18, 0, 0);

            if (dataHora.TimeOfDay < abertura ||
                dataHora.TimeOfDay.Add(TimeSpan.FromMinutes(Consulta.DURACAO_MINUTOS))
                    > fechamento)
            {
                throw new ArgumentException(
                    "As consultas devem ocorrer entre 08h00 e 18h00.");
            }
        }

        // Verificar conflitos de horário
        private void VerificarConflito(
            int veterinarioId, DateTime dataHora)
        {
            DateTime horarioFim = dataHora.AddMinutes(Consulta.DURACAO_MINUTOS);

            bool conflito = consultas.Any(c =>
                c.Veterinario.Id == veterinarioId &&
                c.Situacao != SituacaoConsulta.Cancelada &&
                dataHora < c.ObterHorarioFim() &&
                horarioFim > c.DataHora);

            if (conflito)
                throw new InvalidOperationException(
                    "O veterinário já possui uma consulta nesse horário.");
        }
    }
}