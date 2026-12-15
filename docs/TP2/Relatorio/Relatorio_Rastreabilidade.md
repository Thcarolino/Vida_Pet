# VidaPet — Relatório de Rastreabilidade

## Projeto de Bloco - Backend — TP2

**Aluno:** Thiago Carolino de Carvalho  
**Código da disciplina:** 26E4_5  
**Professor:** Ricardo Frohlich da Silva  
**Ano:** 2026

---

## 1. Introdução

O VidaPet é um sistema acadêmico desenvolvido para auxiliar no gerenciamento de consultas veterinárias de uma clínica especializada no atendimento de cães e gatos.

O sistema contempla o cadastro de animais e veterinários, o agendamento e cancelamento de consultas, a consulta da agenda veterinária, o registro de atendimentos realizados e a visualização dos detalhes das consultas.

O desenvolvimento do TP2 representa a continuidade do trabalho iniciado no TP1, incorporando os conceitos de programação orientada a objetos, modelagem UML e tratamento de exceções, utilizando a linguagem C# e a plataforma .NET 10.

## 2. Objetivos

### 2.1. Objetivo geral

Evoluir o sistema VidaPet desenvolvido no TP1 para uma aplicação orientada a objetos, mantendo a correspondência entre os requisitos funcionais, as regras de negócio, os diagramas UML e o código-fonte.

### 2.2. Objetivos específicos

- Elaborar o diagrama de classes com base nos requisitos e casos de uso.
- Elaborar diagramas de sequência e comunicação.
- Implementar as classes e seus relacionamentos utilizando C#.
- Aplicar encapsulamento, abstração, herança e polimorfismo.
- Utilizar construtores, enumerações e coleções genéricas.
- Implementar validações e tratamento de exceções.
- Garantir o cumprimento das regras de negócio.
- Realizar testes funcionais e de regressão.
- Documentar as decisões de modelagem e as alterações realizadas.
- Estabelecer a rastreabilidade entre a modelagem UML e a implementação.

## 3. Evolução do TP1 para o TP2

No TP1, foram definidos o contexto do sistema, os atores, os requisitos funcionais e não funcionais, as regras de negócio e os principais casos de uso.

A implementação inicial utilizava fundamentos de programação, como variáveis, constantes, estruturas condicionais, estruturas de repetição e validação de entradas.

O TP1 apresentava uma simulação de cadastro de animais e veterinários, verificação de horários de consultas e resumo da sessão.

No TP2, essa implementação foi evoluída para uma arquitetura orientada a objetos, permitindo representar as entidades do domínio e seus comportamentos por meio de classes.

| Aspecto | TP1 | TP2 |
|---|---|---|
| Paradigma | Programação procedural | Programação orientada a objetos |
| Modelagem | Diagrama de casos de uso | Diagramas de classes, sequência e comunicação |
| Cadastro de animais | Simulação | Objetos armazenados em coleção |
| Cadastro de veterinários | Simulação | Objetos armazenados em coleção |
| Agendamento | Verificação de horário | Criação e gerenciamento de consultas |
| Conflitos de horário | Sem controle entre consultas | Verificação de sobreposição |
| Cancelamento | Não implementado | Implementado |
| Agenda veterinária | Não implementada | Implementada |
| Registro de atendimento | Não implementado | Implementado |
| Detalhes da consulta | Não implementados | Implementados |
| Tratamento de erros | Validações condicionais | Validações e exceções |
| Armazenamento | Variáveis e contadores | Coleções de objetos em memória |

O projeto original do TP1 foi preservado no diretório `src/VidaPet.App`, enquanto a implementação do TP2 foi desenvolvida no diretório `src/VidaPet`.

Essa organização permite demonstrar a evolução do sistema sem perder a implementação anterior.

A modelagem do TP2 é composta por 15 diagramas UML, sendo um diagrama de classes, sete diagramas de sequência e sete diagramas de comunicação.

## 4. Matriz de rastreabilidade

A matriz de rastreabilidade estabelece a correspondência entre os requisitos definidos no TP1, os casos de uso, a modelagem UML e a implementação em C# desenvolvida no TP2.

### 4.1. Rastreabilidade dos requisitos funcionais

| Requisito | Caso de uso | Classes envolvidas | Principais métodos |
|---|---|---|---|
| RF01 — Cadastrar animal | UC01 | Recepcionista, Animal, Clinica | CadastrarAnimal(), Animal() |
| RF02 — Cadastrar veterinário | UC02 | Recepcionista, Veterinario, Clinica | CadastrarVeterinario(), Veterinario() |
| RF03 — Agendar consulta | UC03 | Recepcionista, Clinica, Animal, Veterinario, Consulta | AgendarConsulta(), ValidarAgendamento(), ValidarHorario(), VerificarConflito() |
| RF04 — Cancelar consulta | UC04 | Recepcionista, Clinica, Consulta | CancelarConsulta(), BuscarConsulta(), Cancelar() |
| RF05 — Consultar agenda do dia | UC05 | Veterinario, Clinica, Consulta | ConsultarAgenda() |
| RF06 — Registrar consulta realizada | UC06 | Veterinario, Clinica, Consulta | RegistrarConsultaRealizada(), RealizarConsulta(), Realizar() |
| RF07 — Consultar situação e observações | UC07 | Funcionario, Recepcionista, Veterinario, Clinica, Consulta | ConsultarDetalhesConsulta(), BuscarConsulta(), ExibirDetalhesConsulta() |

Os sete requisitos funcionais possuem representação na modelagem UML e implementação no código-fonte do TP2.

### 4.2. Rastreabilidade entre classes UML e código C#

Os arquivos das classes estão localizados no diretório `src/VidaPet/Models`, enquanto as enumerações estão no diretório `src/VidaPet/Enums`.

| Elemento UML | Arquivo C# | Responsabilidade |
|---|---|---|
| Animal | Models/Animal.cs | Representar os dados do animal e de seu tutor. |
| Funcionario | Models/Funcionario.cs | Definir características e comportamentos comuns dos funcionários. |
| Recepcionista | Models/Recepcionista.cs | Executar as operações administrativas da clínica. |
| Veterinario | Models/Veterinario.cs | Consultar a agenda e registrar atendimentos. |
| Consulta | Models/Consulta.cs | Representar o atendimento, seu horário, situação e observações. |
| Clinica | Models/Clinica.cs | Gerenciar as coleções e coordenar as operações do sistema. |
| EspecieAnimal | Enums/EspecieAnimal.cs | Restringir as espécies aos valores Cao e Gato. |
| SituacaoConsulta | Enums/SituacaoConsulta.cs | Representar as situações Agendada, Realizada e Cancelada. |

O arquivo `Program.cs` contém o ponto de entrada da aplicação e permite selecionar o perfil de funcionário que utilizará o sistema.

### 4.3. Rastreabilidade das regras de negócio

| Regra | Descrição | Implementação |
|---|---|---|
| RN01 | Consultas de 30 minutos, de segunda a sexta-feira, das 08h00 às 18h00. | Consulta.DURACAO_MINUTOS, Consulta.ObterHorarioFim() e Clinica.ValidarHorario() |
| RN02 | Impedir horários sobrepostos para o mesmo veterinário. | Clinica.VerificarConflito() |
| RN03 | Impedir agendamentos em datas ou horários passados. | Clinica.ValidarHorario() |
| RN04 | Permitir o cancelamento somente de consultas agendadas. | Consulta.Cancelar() |
| RN05 | Permitir a realização de consultas agendadas somente pelo veterinário responsável. | Consulta.Realizar() |

Durante o desenvolvimento do TP2, a RN02 foi refinada para considerar consultas agendadas e realizadas na verificação de conflitos. Somente consultas canceladas liberam o horário.

Também foram adotadas regras complementares, como a proibição de CRMV duplicado e a restrição de acesso do veterinário aos detalhes de suas próprias consultas.

### 4.4. Rastreabilidade dos diagramas comportamentais

Cada caso de uso implementado possui um diagrama de sequência e um diagrama de comunicação.

| Caso de uso | Arquivo PlantUML |
|---|---|
| UC01 | UC01_CadastrarAnimal.puml |
| UC02 | UC02_CadastrarVeterinario.puml |
| UC03 | UC03_AgendarConsulta.puml |
| UC04 | UC04_CancelarConsulta.puml |
| UC05 | UC05_ConsultarAgenda.puml |
| UC06 | UC06_RegistrarConsultaRealizada.puml |
| UC07 | UC07_ConsultarDetalhesConsulta.puml |

Os arquivos estão organizados nos diretórios:

- `docs/TP2/Diagramas/Sequencia`
- `docs/TP2/Diagramas/Comunicacao`

O diagrama de classes está localizado em:

- `docs/TP2/Diagramas/Classes/DiagramasClasses.puml`

Os diagramas de sequência representam a ordem temporal das mensagens entre os participantes, enquanto os diagramas de comunicação representam as interações entre os objetos por meio de mensagens numeradas.

O UC07 foi acrescentado à modelagem do TP2 para estabelecer a cobertura explícita do requisito RF07, que já estava previsto no TP1.

### 4.5. Rastreabilidade dos requisitos não funcionais

| Requisito | Descrição | Situação no TP2 |
|---|---|---|
| RNF01 | Usabilidade: operações comuns em até cinco etapas após a seleção do menu. | Menus organizados por perfil. A quantidade de etapas não foi formalmente validada. |
| RNF02 | Consulta da agenda em até dois segundos com mil consultas. | Meta futura. Não foram realizados testes específicos de desempenho. |
| RNF03 | Execução no Ubuntu com .NET 10. | Atendido no ambiente de desenvolvimento utilizado. |
| RNF04 | Persistência das consultas após reinicialização. | Não implementado. Os dados são armazenados em memória. |
| RNF05 | Somente o veterinário responsável pode concluir sua consulta. | Implementado mediante verificação do identificador do veterinário responsável. |

A verificação de responsabilidade atende à regra de autorização no domínio da aplicação, mas não representa um mecanismo

## 5. Aplicação dos conceitos de programação orientada a objetos

A implementação do VidaPet no TP2 utiliza os princípios da programação orientada a objetos para organizar as responsabilidades, representar as entidades do domínio e facilitar a manutenção do sistema.

### 5.1. Classes e objetos

As classes representam as entidades e os comportamentos necessários ao funcionamento da clínica veterinária.

O sistema possui seis classes principais de domínio: `Animal`, `Funcionario`, `Recepcionista`, `Veterinario`, `Consulta` e `Clinica`.

Os objetos são instanciados durante a execução do sistema, conforme as operações realizadas pelos usuários.

### 5.2. Encapsulamento

O encapsulamento foi aplicado por meio de atributos privados, propriedades públicas de leitura e métodos responsáveis pela alteração controlada do estado dos objetos.

Exemplo da classe `Animal`:

```csharp
private string nome;

public string Nome => nome;
```

Na classe `Consulta`, a situação do atendimento não pode ser alterada diretamente por meio de uma propriedade pública de escrita. As alterações são realizadas pelos métodos `Cancelar()` e `Realizar()`, que verificam as regras de negócio antes de modificar o estado.

A classe `Clinica` também mantém suas coleções privadas e retorna novas listas nos métodos de listagem, evitando alterações diretas na estrutura das coleções internas.

### 5.3. Abstração

A abstração foi aplicada por meio da classe abstrata `Funcionario`, que reúne características e comportamentos comuns aos funcionários da clínica.

```csharp
public abstract class Funcionario
```

Essa classe define os atributos de identificação e nome, além do método abstrato:

```csharp
public abstract void ExibirMenu(Clinica clinica);
```

A implementação específica do menu é definida pelas subclasses, conforme as responsabilidades de cada perfil.

### 5.4. Herança

As classes `Recepcionista` e `Veterinario` herdam da classe `Funcionario`.

```csharp
public class Recepcionista : Funcionario
```

```csharp
public class Veterinario : Funcionario
```

Essa estrutura permite reutilizar atributos, propriedades e comportamentos comuns, evitando duplicação de código.

O método protegido `ExibirDetalhesConsulta(Consulta consulta)` também é compartilhado pelas duas subclasses.

### 5.5. Polimorfismo

O polimorfismo é utilizado na execução dos menus dos funcionários.

No arquivo `Program.cs`, uma variável do tipo `Funcionario` pode receber uma instância de `Recepcionista` ou `Veterinario`.

```csharp
Funcionario? funcionario = null;
```

Após a seleção do perfil, o sistema executa:

```csharp
if (funcionario != null)
{
    funcionario.ExibirMenu(clinica);
}
```

O método executado corresponde à implementação da classe concreta associada à variável.

Dessa forma, o programa principal não precisa conhecer os detalhes de funcionamento de cada menu.

O polimorfismo também está presente na sobrescrita do método `ToString()`, utilizado para apresentar informações dos objetos.

### 5.6. Construtores

Os construtores são utilizados para inicializar os objetos e validar seus dados obrigatórios.

Na classe `Animal`, o construtor verifica informações como identificador, nome, espécie, idade e dados do tutor.

Na classe `Funcionario`, o construtor protegido centraliza a validação do identificador e do nome.

Na classe `Consulta`, o construtor possui visibilidade `internal` e inicializa a situação como `Agendada`, com as observações inicialmente vazias.

A criação de consultas no fluxo da aplicação é coordenada pela classe `Clinica`, após a validação das regras de agendamento.

### 5.7. Enumerações

Foram utilizadas duas enumerações para representar conjuntos de valores definidos pelo domínio do sistema.

A enumeração `EspecieAnimal` representa as espécies atendidas:

```csharp
public enum EspecieAnimal
{
    Cao,
    Gato
}
```

A enumeração `SituacaoConsulta` representa os estados possíveis de uma consulta:

```csharp
public enum SituacaoConsulta
{
    Agendada,
    Realizada,
    Cancelada
}
```

O uso de enumerações facilita a validação e evita a utilização de textos arbitrários para representar esses valores.

### 5.8. Coleções genéricas

A classe `Clinica` utiliza coleções genéricas para armazenar os objetos cadastrados durante a execução.

```csharp
private List<Animal> animais;
private List<Veterinario> veterinarios;
private List<Consulta> consultas;
```

As coleções permitem realizar operações de cadastro, busca, filtragem e ordenação.

Também são utilizados recursos do LINQ, como `Any()`, `FirstOrDefault()`, `Where()`, `OrderBy()`, `Max()` e `ToList()`.

O armazenamento é realizado em memória, sem persistência após o encerramento do programa.

### 5.9. Tratamento de exceções

O tratamento de exceções foi utilizado para identificar entradas inválidas, operações não permitidas e violações das regras de negócio.

| Exceção | Aplicação no sistema |
|---|---|
| ArgumentException | Dados inválidos e horários fora das regras de atendimento. |
| ArgumentNullException | Referências obrigatórias não informadas. |
| InvalidOperationException | Conflitos de horário, cadastros duplicados e alterações de situação não permitidas. |
| KeyNotFoundException | Animal, veterinário ou consulta não encontrados. |
| UnauthorizedAccessException | Tentativa de acesso ou realização de consulta sem a autorização necessária. |

As exceções são tratadas nos fluxos da aplicação por meio de estruturas `try` e `catch`, permitindo apresentar mensagens de erro ao usuário.

Também são utilizados métodos como `int.TryParse()` e `DateTime.TryParseExact()` para validar entradas antes da execução das operações.

### 5.10. Constantes

A duração das consultas foi centralizada na classe `Consulta` por meio da constante:

```csharp
public const int DURACAO_MINUTOS = 30;
```

Essa constante é utilizada no cálculo do horário de término, na validação do horário de funcionamento e na verificação de conflitos.

A centralização evita a repetição de valores fixos em diferentes métodos e facilita futuras alterações na regra de duração das consultas.

### 5.11. Relacionamentos entre classes

Os relacionamentos definidos na modelagem UML são representados na implementação por referências entre objetos, herança e coleções.

A classe `Consulta` mantém referências a um objeto `Animal` e a um objeto `Veterinario`.

A classe `Clinica` gerencia as coleções de animais, veterinários e consultas.

As classes `Recepcionista` e `Veterinario` especializam a classe abstrata `Funcionario`.

Esses relacionamentos permitem distribuir as responsabilidades entre as classes e manter a correspondência entre a modelagem UML e a implementação em C#.

## 6. Decisões de modelagem, divergências e refatorações

Durante o desenvolvimento do TP2, foram realizadas revisões na modelagem UML e na implementação em C#, com o objetivo de melhorar a organização do sistema, garantir o cumprimento das regras de negócio e manter a rastreabilidade entre os diagramas e o código-fonte.

### 6.1. Criação da classe abstrata Funcionario

Foi adotada uma estrutura de herança na qual as classes `Recepcionista` e `Veterinario` especializam a classe abstrata `Funcionario`.

Essa decisão permitiu centralizar os atributos comuns, reutilizar comportamentos e aplicar o polimorfismo na execução dos menus.

### 6.2. Centralização das operações na classe Clinica

A classe `Clinica` foi definida como responsável pelo gerenciamento das coleções de animais, veterinários e consultas.

Essa decisão permitiu centralizar as operações de cadastro, busca, agendamento e validação, evitando que essas responsabilidades fossem distribuídas de maneira desorganizada entre os menus.

### 6.3. Inclusão do caso de uso UC07

Durante a revisão dos requisitos funcionais, identificou-se a necessidade de representar explicitamente o requisito RF07, relacionado à consulta da situação e das observações dos atendimentos.

Foi acrescentado o caso de uso UC07 — Consultar Detalhes da Consulta, acompanhado dos respectivos diagramas de sequência e comunicação.

Também foram definidas as permissões de acesso:

- A recepcionista pode consultar todas as consultas.
- O veterinário pode consultar somente as consultas pelas quais é responsável.

### 6.4. Validação do agendamento antes da confirmação

Foi incluído o método `ValidarAgendamento()` na classe `Clinica`, permitindo verificar os dados e as regras de negócio antes de solicitar a confirmação do agendamento.

O método `AgendarConsulta()` realiza novamente a validação antes de criar o objeto `Consulta`.

Essa decisão evita a criação de consultas inválidas e permite apresentar informações ao usuário antes da confirmação definitiva.

### 6.5. Controle da criação e alteração das consultas

O construtor da classe `Consulta` recebeu a visibilidade `internal`, restringindo sua utilização ao mesmo assembly.

No fluxo implementado, a classe `Clinica` coordena a criação das consultas após a validação das regras de agendamento.

As alterações de situação são realizadas pelos métodos `Cancelar()` e `Realizar()`, evitando a modificação direta dos atributos.

As consultas canceladas permanecem armazenadas na coleção, preservando o histórico durante a execução do sistema.

### 6.6. Centralização da duração das consultas

Inicialmente, o valor de 30 minutos era utilizado diretamente em diferentes métodos.

Durante a revisão, identificou-se a oportunidade de centralizar esse valor por meio de uma constante na classe `Consulta`:

```csharp
public const int DURACAO_MINUTOS = 30;
```

A constante passou a ser utilizada nos métodos responsáveis pelo cálculo do horário de término, pela validação do horário de atendimento e pela verificação de conflitos.

Essa refatoração reduz a duplicação de valores e facilita a manutenção do código.

### 6.7. Reutilização da exibição dos detalhes das consultas

Inicialmente, as classes `Recepcionista` e `Veterinario` possuíam trechos semelhantes de código para apresentar os detalhes das consultas.

Para evitar essa duplicação, foi definido o método protegido na classe `Funcionario`:

```csharp
protected void ExibirDetalhesConsulta(Consulta consulta)
```

As subclasses passaram a reutilizar esse método, mantendo suas próprias verificações de acesso.

O diagrama de classes e os diagramas comportamentais relacionados foram atualizados para representar essa refatoração.

### 6.8. Correção da regra de conflito de horários

Durante a revisão final, identificou-se que o método `VerificarConflito()` considerava somente consultas com a situação `Agendada`.

Essa condição poderia permitir um novo agendamento em um horário ocupado por uma consulta registrada como `Realizada`, caso seu horário ainda estivesse no futuro.

Após a análise, foi aprovada a seguinte regra:

| Situação | Bloqueia horários sobrepostos |
|---|---|
| Agendada | Sim |
| Realizada | Sim |
| Cancelada | Não |

Primeiramente, foram atualizados os diagramas de sequência e comunicação do UC03.

Posteriormente, a condição utilizada no código C# foi alterada de:

```csharp
c.Situacao == SituacaoConsulta.Agendada
```

Para:

```csharp
c.Situacao != SituacaoConsulta.Cancelada
```

Durante a conferência do projeto compactado, foi identificada uma divergência na aplicação dessa alteração. A condição foi corrigida novamente e o projeto foi recompilado.

Foram executados oito testes de regressão para verificar o comportamento das consultas agendadas, realizadas e canceladas, com resultados satisfatórios nos testes manuais realizados pelo autor.

### 6.9. Regras complementares

Durante o desenvolvimento, foram adotadas algumas regras complementares para melhorar a consistência do sistema:

- Identificadores positivos e únicos dentro das respectivas coleções.
- Proibição de cadastro de veterinários com CRMV duplicado.
- Validação dos campos obrigatórios.
- Proibição de idade negativa para os animais.
- Verificação de sobreposição parcial ou total dos horários.
- Restrição de acesso aos detalhes das consultas conforme o perfil do funcionário.

Essas decisões complementam os requisitos originais do TP1.

### 6.10. Registro das divergências e alterações

| Divergência ou oportunidade de melhoria | Solução adotada |
|---|---|
| RF07 sem caso de uso específico | Inclusão do UC07. |
| Métodos auxiliares não representados nos diagramas | Atualização da modelagem UML. |
| Repetição do valor de duração das consultas | Criação da constante DURACAO_MINUTOS. |
| Duplicação da exibição dos detalhes | Criação de método protegido em Funcionario. |
| Necessidade de validar antes da confirmação | Inclusão de ValidarAgendamento(). |
| Conflitos considerando somente consultas agendadas | Verificação de todas as consultas não canceladas. |
| Divergência na condição de conflito presente no ZIP | Correção da condição e repetição dos testes. |
| Imagens SVG desatualizadas | Nova exportação dos diagramas PlantUML. |
| Diagramas de comunicação excessivamente largos | Reorganização vertical dos objetos e mensagens. |
| README referente somente ao TP1 | Atualização da documentação do repositório. |

As divergências identificadas foram tratadas durante o desenvolvimento, buscando manter a correspondência entre a modelagem e a implementação.

### 6.11. Utilização da inteligência artificial como par de programação

A inteligência artificial, por meio do ChatGPT, foi utilizada como ferramenta de apoio durante o desenvolvimento do TP2.

Sua participação envolveu:

- Discussão de alternativas de modelagem.
- Sugestão e revisão de código C# e PlantUML.
- Identificação de inconsistências entre os diagramas e a implementação.
- Sugestão de refatorações.
- Elaboração de cenários de testes.
- Auxílio na identificação e correção de erros.
- Apoio na organização da documentação e do relatório de rastreabilidade.

As propostas foram discutidas com o autor, que selecionou as alternativas, aprovou as decisões de modelagem, realizou as alterações no ambiente de desenvolvimento e executou os testes.

Durante as revisões, buscou-se atualizar primeiramente a modelagem e, posteriormente, a implementação. As divergências identificadas nesse processo foram registradas neste relatório.

A utilização da inteligência artificial não se limitou à geração de código, envolvendo também a discussão das responsabilidades das classes, das regras de negócio e das consequências das decisões adotadas.

## 7. Testes realizados e limitações conhecidas

### 7.1. Metodologia de testes

Os testes foram realizados manualmente no ambiente de desenvolvimento Ubuntu, utilizando o Visual Studio Code e o SDK do .NET 10.

Durante o desenvolvimento, foram realizadas compilações e execuções da aplicação por meio dos comandos:

```bash
dotnet build src/VidaPet
dotnet run --project src/VidaPet
```

Os testes contemplaram cenários de sucesso, entradas inválidas, violações das regras de negócio e restrições de acesso.

Após as refatorações e correções, foram realizados testes de regressão para verificar se as funcionalidades anteriores continuavam operando conforme o esperado.

### 7.2. Testes funcionais

| Caso de uso | Cenários verificados | Resultado |
|---|---|---|
| UC01 | Cadastro de animal e validação dos dados obrigatórios. | Aprovado |
| UC02 | Cadastro de veterinário, validação dos dados e CRMV duplicado. | Aprovado |
| UC03 | Agendamento válido, horários inválidos, datas passadas e conflitos. | Aprovado |
| UC04 | Cancelamento de consulta agendada e bloqueio de cancelamentos indevidos. | Aprovado |
| UC05 | Consulta da agenda por veterinário e data, incluindo diferentes situações. | Aprovado |
| UC06 | Registro de atendimento, observações, situação e autorização do veterinário. | Aprovado |
| UC07 | Consulta de detalhes e verificação das permissões de acesso. | Aprovado |

Os resultados correspondem aos testes manuais executados pelo autor durante o desenvolvimento.

### 7.3. Testes das regras de horário

Foram verificados os limites do horário de funcionamento da clínica e a duração das consultas.

| Cenário | Resultado esperado | Resultado obtido |
|---|---|---|
| Agendamento em data passada | Bloquear | Conforme esperado |
| Agendamento no final de semana | Bloquear | Conforme esperado |
| Agendamento fora do horário de atendimento | Bloquear | Conforme esperado |
| Agendamento às 17h30 | Permitir | Conforme esperado |
| Agendamento às 17h45 | Bloquear | Conforme esperado |
| Consultas com horários sobrepostos | Bloquear | Conforme esperado |
| Consultas consecutivas sem sobreposição | Permitir | Conforme esperado |

A última consulta do dia pode começar às 17h30, pois sua duração de 30 minutos permite que o atendimento termine às 18h00.

### 7.4. Testes de regressão da regra de conflito

Após a correção do método `VerificarConflito()`, foram realizados oito testes utilizando o mesmo veterinário e uma data futura válida.

| Teste | Operação | Resultado esperado | Resultado obtido |
|---|---|---|---|
| T01 | Agendar consulta às 09h00. | Permitir | Aprovado |
| T02 | Agendar outra consulta às 09h00. | Bloquear | Aprovado |
| T03 | Agendar outra consulta às 09h15. | Bloquear | Aprovado |
| T04 | Registrar a consulta das 09h00 como realizada. | Permitir | Aprovado |
| T05 | Agendar novamente às 09h00 após a realização. | Bloquear | Aprovado |
| T06 | Agendar consulta às 09h30. | Permitir | Aprovado |
| T07 | Cancelar a consulta das 09h30. | Permitir | Aprovado |
| T08 | Agendar novamente às 09h30 após o cancelamento. | Permitir | Aprovado |

**Resultado: 8 de 8 testes aprovados.**

Os resultados demonstraram que consultas agendadas e realizadas bloqueiam horários sobrepostos, enquanto consultas canceladas liberam o horário.

### 7.5. Validação da modelagem UML

Os 15 diagramas UML foram visualizados utilizando a extensão PlantUML no Visual Studio Code.

Durante as revisões, foram realizadas alterações para melhorar a legibilidade, representar os métodos auxiliares e manter a correspondência com o código-fonte.

Após as alterações, os diagramas foram novamente exportados no formato SVG.

### 7.6. Limitações conhecidas

Embora o sistema contemple os sete requisitos funcionais, a versão desenvolvida apresenta algumas limitações:

- **Persistência:** os dados são armazenados em memória e são perdidos após o encerramento da aplicação.
- **Interface:** a interação com o sistema ocorre exclusivamente pelo terminal.
- **Autenticação:** a seleção dos perfis não exige senha ou credenciais de acesso.
- **Desempenho:** não foram realizados testes específicos com grandes volumes de consultas.
- **Usabilidade:** a quantidade de etapas necessárias para cada operação não foi formalmente medida.
- **Validação externa:** não existe integração com serviços externos para verificar CRMV ou telefone.
- **Testes automatizados:** os testes realizados foram manuais.
- **Realização antecipada:** o sistema permite registrar como realizada uma consulta futura, desde que esteja agendada e seja selecionada pelo veterinário responsável. Os requisitos originais não estabelecem uma restrição temporal específica para essa operação.

Essas limitações são registradas para distinguir as funcionalidades efetivamente implementadas dos requisitos ainda não atendidos ou formalmente validados.

### 7.7. Possibilidades de evolução

Como possibilidades de evolução do VidaPet, destacam-se:

- Implementação de persistência utilizando banco de dados.
- Desenvolvimento de uma API REST.
- Implementação de autenticação e autorização por perfil.
- Desenvolvimento de uma interface gráfica ou aplicação web.
- Criação de testes unitários e de integração.
- Realização de testes de desempenho.
- Revisão das regras temporais para o registro de consultas realizadas.
- Implementação de relatórios e indicadores de atendimento.

Essas melhorias representam possibilidades de trabalhos futuros e não fazem parte da implementação atual do TP2.

## 8. Conclusão

O desenvolvimento do VidaPet no TP2 permitiu evoluir a implementação inicial do TP1 para uma aplicação estruturada com base nos princípios da programação orientada a objetos.

A elaboração dos diagramas UML contribuiu para a definição das responsabilidades das classes, dos relacionamentos entre os objetos e dos fluxos de execução dos casos de uso.

A implementação em C# possibilitou a aplicação prática dos conceitos de encapsulamento, abstração, herança, polimorfismo, construtores, enumerações, coleções genéricas e tratamento de exceções.

Os sete requisitos funcionais foram contemplados na implementação, acompanhados de um diagrama de classes, sete diagramas de sequência e sete diagramas de comunicação.

A matriz de rastreabilidade permitiu estabelecer a correspondência entre os requisitos, as regras de negócio, a modelagem UML e o código-fonte.

Durante o desenvolvimento, foram identificadas oportunidades de melhoria e divergências que motivaram revisões na modelagem e refatorações no código. Destacam-se a centralização da duração das consultas, a reutilização de comportamentos por meio da herança e a correção da regra de conflito de horários.

Os testes funcionais e de regressão realizados manualmente apresentaram resultados satisfatórios nos cenários avaliados.

A utilização da inteligência artificial como par de programação contribuiu para a discussão das decisões de modelagem, a revisão da implementação e a identificação de inconsistências.

Embora existam limitações relacionadas à persistência dos dados, à autenticação e à validação de desempenho, o sistema apresenta uma base orientada a objetos que permite futuras evoluções.

Conclui-se que o desenvolvimento do TP2 contribuiu para consolidar os conhecimentos de modelagem de sistemas, programação orientada a objetos e desenvolvimento de software, demonstrando a importância da rastreabilidade e da manutenção da consistência entre documentação e implementação.

