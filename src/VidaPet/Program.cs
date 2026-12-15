// Aluno: Thiago Carolino de Carvalho
// Disciplina: 26E4_5

﻿using VidaPet.Models;

namespace VidaPet
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Clinica clinica = new Clinica();

            Recepcionista recepcionista =
                new Recepcionista(1, "Recepcionista");

            bool executando = true;

            while (executando)
            {
                Console.WriteLine("\n================================");
                Console.WriteLine("       VIDAPET - SISTEMA");
                Console.WriteLine("       Clínica Veterinária");
                Console.WriteLine("================================");

                Console.WriteLine("1 - Acessar como recepcionista");
                Console.WriteLine("2 - Acessar como veterinário");
                Console.WriteLine("0 - Sair");

                Console.Write("\nEscolha uma opção: ");

                string? opcao = Console.ReadLine();

                Funcionario? funcionario = null;

                try
                {
                    switch (opcao)
                    {
                        case "1":
                            funcionario = recepcionista;
                            break;

                        case "2":
                            List<Veterinario> veterinarios =
                                clinica.ListarVeterinarios();

                            if (veterinarios.Count == 0)
                            {
                                Console.WriteLine(
                                    "Nenhum veterinário cadastrado.");
                                break;
                            }

                            Console.WriteLine("\nVeterinários cadastrados:");

                            foreach (Veterinario veterinario in veterinarios)
                            {
                                Console.WriteLine(
                                    $"ID: {veterinario.Id} | " +
                                    $"Nome: {veterinario.Nome} | " +
                                    $"CRMV: {veterinario.CRMV}");
                            }

                            Console.Write("\nInforme o ID do veterinário: ");

                            if (!int.TryParse(Console.ReadLine(), out int id))
                            {
                                Console.WriteLine("ID inválido.");
                                break;
                            }

                            funcionario = clinica.BuscarVeterinario(id);
                            break;

                        case "0":
                        case null:
                            executando = false;
                            Console.WriteLine("Sistema encerrado.");
                            break;

                        default:
                            Console.WriteLine("Opção inválida.");
                            break;
                    }

                    if (funcionario != null)
                    {
                        funcionario.ExibirMenu(clinica);
                    }
                }
                catch (KeyNotFoundException ex)
                {
                    Console.WriteLine($"Erro: {ex.Message}");
                }
            }
        }
    }
}
