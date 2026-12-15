// Aluno: Thiago Carolino de Carvalho
// Disciplina: 26E4_5

using System.Globalization;
using VidaPet.Enums;

namespace VidaPet.Models
{
    public class Veterinario : Funcionario
    {
        private string crmv;

        // Construtor
        public Veterinario(int id, string nome, string crmv)
            : base(id, nome)
        {
            if (string.IsNullOrWhiteSpace(crmv))
                throw new ArgumentException("Informe o CRMV.");

            this.crmv = crmv.Trim();
        }

        public string CRMV => crmv;

        // Sobrescrita do método abstrato
        public override void ExibirMenu(Clinica clinica)
        {
            while (true)
            {
                Console.WriteLine("\n=== MENU DO VETERINÁRIO ===");
                Console.WriteLine($"Veterinário: {Nome}");
                Console.WriteLine($"CRMV: {CRMV}");

                Console.WriteLine("1 - Consultar agenda");
                Console.WriteLine("2 - Registrar consulta realizada");
                Console.WriteLine("3 - Consultar detalhes da consulta");
                Console.WriteLine("0 - Voltar");

                Console.Write("\nEscolha uma opção: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        ConsultarAgenda(clinica);
                        break;

                    case "2":
                        RegistrarConsultaRealizada(clinica);
                        break;
                    case "3":
                        ConsultarDetalhesConsulta(clinica);
                        break;

                    case "0":
                    case null:
                        return;

                    default:
                        Console.WriteLine("Opção inválida.");
                        break;
                }
            }
        }

        // UC05 - Consultar agenda
        private void ConsultarAgenda(Clinica clinica)
        {
            Console.WriteLine("\n=== CONSULTAR AGENDA ===");

            try
            {
                Console.Write("Informe a data (dd/MM/yyyy): ");

                if (!DateTime.TryParseExact(
                    Console.ReadLine(),
                    "dd/MM/yyyy",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime data))
                {
                    throw new ArgumentException("Data inválida.");
                }

                List<Consulta> agenda =
                    clinica.ConsultarAgenda(Id, data);

                Console.WriteLine(
                    $"\nAgenda de {Nome} - {data:dd/MM/yyyy}");

                if (agenda.Count == 0)
                {
                    Console.WriteLine(
                        "Nenhuma consulta encontrada para esta data.");
                    return;
                }

                foreach (Consulta consulta in agenda)
                {
                    Console.WriteLine(
                        $"ID: {consulta.Id} | " +
                        $"Horário: {consulta.DataHora:HH:mm} | " +
                        $"Animal: {consulta.Animal.Nome} | " +
                        $"Situação: {consulta.Situacao}");
                }

                Console.WriteLine(
                    $"\nTotal de consultas: {agenda.Count}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Erro: {ex.Message}");
            }
            catch (KeyNotFoundException ex)
            {
                Console.WriteLine($"Erro: {ex.Message}");
            }
        }

// UC06 - Registrar consulta realizada
private void RegistrarConsultaRealizada(Clinica clinica)
{
    Console.WriteLine("\n=== REGISTRAR CONSULTA REALIZADA ===");

    try
    {
        List<Consulta> agenda =
            clinica.ConsultarAgenda(Id, DateTime.Today);

        Console.WriteLine(
            $"\nAgenda de hoje - {DateTime.Today:dd/MM/yyyy}");

        if (agenda.Count == 0)
        {
            Console.WriteLine("Nenhuma consulta agendada para hoje.");
        }
        else
        {
            foreach (Consulta item in agenda)
            {
                Console.WriteLine(item);
            }
        }

        Console.Write("\nInforme o ID da consulta: ");

        if (!int.TryParse(Console.ReadLine(), out int id))
            throw new ArgumentException("ID inválido.");

        Consulta consulta = clinica.BuscarConsulta(id);

        // Verificar o veterinário responsável
        if (consulta.Veterinario.Id != Id)
        {
            throw new UnauthorizedAccessException(
                "Você não é o veterinário responsável por esta consulta.");
        }

        // Verificar a situação da consulta
        if (consulta.Situacao != SituacaoConsulta.Agendada)
        {
            throw new InvalidOperationException(
                "Somente consultas agendadas podem ser realizadas.");
        }

        Console.WriteLine("\nConsulta selecionada:");
        Console.WriteLine(consulta);

        Console.Write("\nObservações do atendimento: ");
        string observacoes = Console.ReadLine() ?? "";

        Console.Write("\nConfirmar realização? (S/N): ");

        string confirmacao =
            Console.ReadLine()?.Trim().ToUpperInvariant() ?? "";

        if (confirmacao == "S")
        {
            clinica.RealizarConsulta(id, this, observacoes);

            Console.WriteLine(
                "Consulta realizada registrada com sucesso!");

            Console.WriteLine(consulta);
            Console.WriteLine(
                $"Observações: {consulta.Observacoes}");
        }
        else
        {
            Console.WriteLine("Registro não realizado.");
        }
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine($"Erro: {ex.Message}");
    }
    catch (KeyNotFoundException ex)
    {
        Console.WriteLine($"Erro: {ex.Message}");
    }
    catch (UnauthorizedAccessException ex)
    {
        Console.WriteLine($"Erro: {ex.Message}");
    }
    catch (InvalidOperationException ex)
    {
        Console.WriteLine($"Erro: {ex.Message}");
    }
}

// UC07 - Consultar detalhes da consulta
private void ConsultarDetalhesConsulta(Clinica clinica)
{
    Console.WriteLine("\n=== DETALHES DA CONSULTA ===");

    try
    {
        Console.Write("Informe o ID da consulta: ");

        if (!int.TryParse(Console.ReadLine(), out int id))
            throw new ArgumentException("ID inválido.");

        Consulta consulta = clinica.BuscarConsulta(id);

        // Verificar permissão de acesso
        if (consulta.Veterinario.Id != Id)
        {
            throw new UnauthorizedAccessException(
                "Você não possui permissão para consultar este atendimento.");
        }

    ExibirDetalhesConsulta(consulta);
    
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine($"Erro: {ex.Message}");
    }
    catch (KeyNotFoundException ex)
    {
        Console.WriteLine($"Erro: {ex.Message}");
    }
    catch (UnauthorizedAccessException ex)
    {
        Console.WriteLine($"Erro: {ex.Message}");
    }
}
    }
}