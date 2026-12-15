// Aluno: Thiago Carolino de Carvalho
// Disciplina: 26E4_5

using VidaPet.Enums;

namespace VidaPet.Models
{
    public class Animal
    {
        // Atributos privados
        private int id;
        private string nome;
        private EspecieAnimal especie;
        private int idade;
        private string nomeTutor;
        private string telefoneTutor;

        // Construtor
        public Animal(int id, string nome, EspecieAnimal especie,
                      int idade, string nomeTutor, string telefoneTutor)
        {
            if (id <= 0)
                throw new ArgumentException("ID inválido.");

            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException("Informe o nome do animal.");

            if (!Enum.IsDefined(especie))
                throw new ArgumentException("Espécie inválida.");

            if (idade < 0)
                throw new ArgumentException("A idade não pode ser negativa.");

            if (string.IsNullOrWhiteSpace(nomeTutor))
                throw new ArgumentException("Informe o nome do tutor.");

            if (string.IsNullOrWhiteSpace(telefoneTutor))
                throw new ArgumentException("Informe o telefone do tutor.");

            this.id = id;
            this.nome = nome.Trim();
            this.especie = especie;
            this.idade = idade;
            this.nomeTutor = nomeTutor.Trim();
            this.telefoneTutor = telefoneTutor.Trim();
        }

        // Propriedades públicas
        public int Id => id;
        public string Nome => nome;
        public EspecieAnimal Especie => especie;
        public int Idade => idade;
        public string NomeTutor => nomeTutor;
        public string TelefoneTutor => telefoneTutor;

        // Sobrescrita do método ToString
        public override string ToString()
        {
            return $"ID: {Id} | Nome: {Nome} | Espécie: {Especie} | " +
                   $"Idade: {Idade} | Tutor: {NomeTutor} | " +
                   $"Telefone: {TelefoneTutor}";
        }
    }
}