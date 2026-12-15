# VidaPet — TP1 e TP2

**Aluno:** Thiago Carolino de Carvalho
**Disciplina:** Projeto de Bloco - Backend: TP2
**Código da disciplina:** 26E4_5
**Professor:** Ricardo Frolich da Silva


## Descrição do projeto

O VidaPet é um sistema acadêmico de gerenciamento de consultas veterinárias para cães e gatos, desenvolvido em C# utilizando .NET, Ubuntu e Visual Studio Code.

O projeto apresenta a evolução dos fundamentos de programação estudados no TP1 para a programação orientada a objetos e a modelagem UML no TP2.

## Funcionalidades do TP2

- UC01 — Cadastrar animal.
- UC02 — Cadastrar veterinário.
- UC03 — Agendar consulta.
- UC04 — Cancelar consulta.
- UC05 — Consultar agenda do dia.
- UC06 — Registrar consulta realizada.
- UC07 — Consultar detalhes da consulta.

## Regras de negócio

- Cada consulta possui duração de 30 minutos.
- A clínica funciona de segunda a sexta-feira, das 08h00 às 18h00.
- Não é permitido agendar consultas no passado.
- Não são permitidos horários sobrepostos para o mesmo veterinário.
- Consultas agendadas e realizadas bloqueiam horários sobrepostos.
- Consultas canceladas liberam o horário.
- Somente consultas agendadas podem ser canceladas ou realizadas.
- Somente o veterinário responsável pode registrar a realização da consulta.
- Não é permitido cadastrar veterinários com CRMV duplicado.
- A recepcionista pode consultar todas as consultas.
- O veterinário pode consultar somente suas próprias consultas.

## Conceitos de programação utilizados

- Classes e objetos.
- Atributos e propriedades.
- Construtores.
- Encapsulamento.
- Abstração.
- Herança.
- Polimorfismo.
- Enumerações.
- Coleções genéricas (`List<T>`).
- Tratamento de exceções.
- Constantes.
- LINQ.
- Validação de dados.

## Modelagem UML

O TP2 possui 15 diagramas UML desenvolvidos utilizando PlantUML:

- 1 diagrama de classes.
- 7 diagramas de sequência.
- 7 diagramas de comunicação.

Os diagramas representam a estrutura do sistema e os fluxos dos casos de uso implementados.

## Estrutura do projeto

```text
VidaPet_TP1/
├── docs/
│   └── TP2/
│       └── Diagramas/
│           ├── Classes/
│           ├── Sequencia/
│           └── Comunicacao/
├── out/
├── src/
│   ├── VidaPet.App/
│   └── VidaPet/
│       ├── Enums/
│       ├── Models/
│       ├── Program.cs
│       └── VidaPet.csproj
├── .gitignore
└── README.md
```

O projeto `VidaPet.App` corresponde à implementação inicial do TP1 e foi preservado para demonstrar a evolução do trabalho.

O projeto `VidaPet` corresponde à implementação do TP2.

## Tecnologias utilizadas

- C#
- .NET 10
- Visual Studio Code
- Ubuntu
- PlantUML
- Graphviz
- Git
- GitHub

## Como executar o TP2

É necessário possuir o SDK do .NET 10 instalado.

Na raiz do repositório, execute:

```bash
dotnet build src/VidaPet
```

Para iniciar o sistema:

```bash
dotnet run --project src/VidaPet
```

## Testes

Foram realizados testes funcionais manuais dos sete casos de uso, incluindo validações de entrada, permissões, exceções, horários de atendimento, conflitos de agendamento e alterações de situação das consultas.

Também foram realizados testes de regressão após as refatorações e correções das regras de negócio.

## Limitações conhecidas

- Os dados são armazenados em memória durante a execução.
- Não existe integração com banco de dados.
- A interface é executada pelo terminal.
- A seleção de perfis não utiliza autenticação por senha.
- O sistema não realiza consultas externas para validar CRMV ou telefone.

## Utilização de inteligência artificial

A inteligência artificial foi utilizada como par de programação, auxiliando na revisão de decisões de modelagem, na identificação de inconsistências, nas refatorações e na elaboração de testes.

As decisões de modelagem e as alterações propostas foram discutidas e validadas por mim durante o desenvolvimento do projeto.

