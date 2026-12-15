// Aluno: Thiago Carolino de Carvalho
// Disciplina: 26E4_5

using VidaPet.Enums;
using System.Globalization;

namespace VidaPet.Models
{
    public class Recepcionista : Funcionario
    {
        // Construtor
        public Recepcionista(int id, string nome)
            : base(id, nome)
        {
        }

        // Sobrescrita do método abstrato
        public override void ExibirMenu(Clinica clinica)
        {
            while (true)
            {
                Console.WriteLine("\n=== MENU DA RECEPÇÃO ===");
                Console.WriteLine($"Recepcionista: {Nome}");

                Console.WriteLine("1 - Cadastrar animal");
                Console.WriteLine("2 - Cadastrar veterinário");
                Console.WriteLine("3 - Agendar consulta");
                Console.WriteLine("4 - Cancelar consulta");
                Console.WriteLine("5 - Consultar detalhes da consulta");
                Console.WriteLine("0 - Voltar");

                Console.Write("\nEscolha uma opção: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        CadastrarAnimal(clinica);
                        break;

                    case "2":
                        CadastrarVeterinario(clinica);
                        break;
                    case "3":
                        AgendarConsulta(clinica);
                        break;
                    case "4":
                        CancelarConsulta(clinica);
                        break;
                    case "5":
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

        // UC01 - Cadastrar animal
        private void CadastrarAnimal(Clinica clinica)
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("\n=== CADASTRAR ANIMAL ===");

                    Console.Write("Nome do animal: ");
                    string nome = Console.ReadLine() ?? "";

                    Console.WriteLine("1 - Cão");
                    Console.WriteLine("2 - Gato");
                    Console.Write("Espécie: ");

                    EspecieAnimal especie;

                    switch (Console.ReadLine())
                    {
                        case "1":
                            especie = EspecieAnimal.Cao;
                            break;

                        case "2":
                            especie = EspecieAnimal.Gato;
                            break;

                        default:
                            throw new ArgumentException("Espécie inválida.");
                    }

                    Console.Write("Idade: ");

                    if (!int.TryParse(Console.ReadLine(), out int idade))
                        throw new ArgumentException("Idade inválida.");

                    Console.Write("Nome do tutor: ");
                    string nomeTutor = Console.ReadLine() ?? "";

                    Console.Write("Telefone do tutor: ");
                    string telefoneTutor = Console.ReadLine() ?? "";

                    List<Animal> animais = clinica.ListarAnimais();

                    int id = animais.Count == 0
                        ? 1
                        : animais.Max(a => a.Id) + 1;

                    Animal animal = new Animal(
                        id, nome, especie, idade,
                        nomeTutor, telefoneTutor);

                    Console.WriteLine("\nDados do animal:");
                    Console.WriteLine(animal);

                    Console.Write("\nConfirmar cadastro? (S/N): ");

                    string confirmacao =
                        Console.ReadLine()?.Trim().ToUpperInvariant() ?? "";

                    if (confirmacao == "S")
                    {
                        clinica.CadastrarAnimal(animal);

                        Console.WriteLine(
                            "Animal cadastrado com sucesso!");
                    }
                    else
                    {
                        Console.WriteLine("Cadastro não realizado.");
                    }

                    return;
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Erro: {ex.Message}");
                    Console.WriteLine("Informe os dados novamente.");
                }
                catch (InvalidOperationException ex)
                {
                    Console.WriteLine($"Erro: {ex.Message}");
                    return;
                }
            }
        }

// UC02 - Cadastrar veterinário
private void CadastrarVeterinario(Clinica clinica)
{
    while (true)
    {
        try
        {
            Console.WriteLine("\n=== CADASTRAR VETERINÁRIO ===");

            Console.Write("Nome do veterinário: ");
            string nome = Console.ReadLine() ?? "";

            Console.Write("CRMV: ");
            string crmv = Console.ReadLine() ?? "";

            List<Veterinario> veterinarios =
                clinica.ListarVeterinarios();

            int id = veterinarios.Count == 0
                ? 1
                : veterinarios.Max(v => v.Id) + 1;

            Veterinario veterinario =
                new Veterinario(id, nome, crmv);

            Console.WriteLine("\nDados do veterinário:");
            Console.WriteLine($"ID: {veterinario.Id}");
            Console.WriteLine($"Nome: {veterinario.Nome}");
            Console.WriteLine($"CRMV: {veterinario.CRMV}");

            Console.Write("\nConfirmar cadastro? (S/N): ");

            string confirmacao =
                Console.ReadLine()?.Trim().ToUpperInvariant() ?? "";

            if (confirmacao == "S")
            {
                clinica.CadastrarVeterinario(veterinario);

                Console.WriteLine(
                    "Veterinário cadastrado com sucesso!");
            }
            else
            {
                Console.WriteLine("Cadastro não realizado.");
            }

            return;
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Erro: {ex.Message}");
            Console.WriteLine("Informe os dados novamente.");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Erro: {ex.Message}");
            return;
        }
    }
}

// UC03 - Agendar consulta
private void AgendarConsulta(Clinica clinica)
{
    Console.WriteLine("\n=== AGENDAR CONSULTA ===");

    List<Animal> animais = clinica.ListarAnimais();

    List<Veterinario> veterinarios =
        clinica.ListarVeterinarios();

    if (animais.Count == 0 || veterinarios.Count == 0)
    {
        Console.WriteLine(
            "É necessário cadastrar animais e veterinários.");
        return;
    }

    while (true)
    {
        try
        {
            Console.WriteLine("\nAnimais cadastrados:");

            foreach (Animal animal in animais)
            {
                Console.WriteLine(animal);
            }

            Console.Write("\nInforme o ID do animal: ");

            if (!int.TryParse(Console.ReadLine(), out int animalId))
                throw new ArgumentException("ID do animal inválido.");

            Console.WriteLine("\nVeterinários cadastrados:");

            foreach (Veterinario veterinario in veterinarios)
            {
                Console.WriteLine(
                    $"ID: {veterinario.Id} | " +
                    $"Nome: {veterinario.Nome} | " +
                    $"CRMV: {veterinario.CRMV}");
            }

            Console.Write("\nInforme o ID do veterinário: ");

            if (!int.TryParse(Console.ReadLine(), out int veterinarioId))
                throw new ArgumentException("ID do veterinário inválido.");

            Console.Write("Data e horário (dd/MM/yyyy HH:mm): ");

            if (!DateTime.TryParseExact(
                Console.ReadLine(),
                "dd/MM/yyyy HH:mm",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime dataHora))
            {
                throw new ArgumentException(
                    "Data ou horário inválido.");
            }

            // Validar antes da confirmação
            clinica.ValidarAgendamento(
                animalId, veterinarioId, dataHora);

            Animal animalSelecionado =
                clinica.BuscarAnimal(animalId);

            Veterinario veterinarioSelecionado =
                clinica.BuscarVeterinario(veterinarioId);

            Console.WriteLine("\nDados do agendamento:");
            Console.WriteLine($"Animal: {animalSelecionado.Nome}");
            Console.WriteLine(
                $"Veterinário: {veterinarioSelecionado.Nome}");
            Console.WriteLine($"Data: {dataHora:dd/MM/yyyy}");
            Console.WriteLine($"Horário: {dataHora:HH:mm}");

            Console.Write("\nConfirmar agendamento? (S/N): ");

            string confirmacao =
                Console.ReadLine()?.Trim().ToUpperInvariant() ?? "";

            if (confirmacao == "S")
            {
                Consulta consulta = clinica.AgendarConsulta(
                    animalId, veterinarioId, dataHora);

                Console.WriteLine(
                    "Consulta agendada com sucesso!");

                Console.WriteLine(consulta);
            }
            else
            {
                Console.WriteLine("Agendamento não realizado.");
            }

            return;
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Erro: {ex.Message}");
        }
        catch (KeyNotFoundException ex)
        {
            Console.WriteLine($"Erro: {ex.Message}");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Erro: {ex.Message}");
        }

        Console.Write("\nDeseja tentar novamente? (S/N): ");

        if (Console.ReadLine()?.Trim().ToUpperInvariant() != "S")
            return;
    }
}

// UC04 - Cancelar consulta
private void CancelarConsulta(Clinica clinica)
{
    Console.WriteLine("\n=== CANCELAR CONSULTA ===");

    List<Consulta> consultas = clinica.ListarConsultas();

    if (consultas.Count == 0)
    {
        Console.WriteLine("Nenhuma consulta cadastrada.");
        return;
    }

    try
    {
        Console.WriteLine("\nConsultas cadastradas:");

        foreach (Consulta item in consultas)
        {
            Console.WriteLine(item);
        }

        Console.Write("\nInforme o ID da consulta: ");

        if (!int.TryParse(Console.ReadLine(), out int id))
            throw new ArgumentException("ID inválido.");

        Consulta consulta = clinica.BuscarConsulta(id);

        if (consulta.Situacao != SituacaoConsulta.Agendada)
        {
            throw new InvalidOperationException(
                "Somente consultas agendadas podem ser canceladas.");
        }

        Console.WriteLine("\nConsulta selecionada:");
        Console.WriteLine(consulta);

        Console.Write("\nConfirmar cancelamento? (S/N): ");

        string confirmacao =
            Console.ReadLine()?.Trim().ToUpperInvariant() ?? "";

        if (confirmacao == "S")
        {
            clinica.CancelarConsulta(id);

            Console.WriteLine(
                "Consulta cancelada com sucesso!");

            Console.WriteLine(consulta);
        }
        else
        {
            Console.WriteLine("Cancelamento não realizado.");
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
}
    }
}