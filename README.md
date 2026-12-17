# ServiceDesk

Sistema de gerenciamento de chamados de suporte técnico desenvolvido em C# com .NET 10, utilizando Clean Architecture.

O projeto tem como objetivo implementar um sistema de atendimento que permita registrar, consultar e acompanhar chamados durante seu ciclo de vida, mantendo as regras de negócio independentes dos mecanismos de persistência e da interface de usuário.

O desenvolvimento também tem caráter educacional, com foco em arquitetura de software, boas práticas de programação e testes automatizados.

## Status do projeto

Em desenvolvimento.

Atualmente, o projeto está concentrado na implementação das camadas Domain e Application. A integração com o banco de dados e a exposição das funcionalidades através da API serão realizadas nas próximas etapas.

## Tecnologias

| Tecnologia | Finalidade |
|---|---|
| C# | Linguagem de programação |
| .NET 10 | Plataforma de desenvolvimento |
| ASP.NET Core | Desenvolvimento da API REST |
| xUnit | Testes unitários |
| Moq | Simulação de dependências nos testes |
| Git | Controle de versão |

### Tecnologias previstas

- Entity Framework Core
- PostgreSQL
- Blazor
- Docker

## Escopo

O sistema deverá permitir:

- Registrar chamados de suporte.
- Consultar chamados individualmente.
- Listar chamados registrados.
- Iniciar o atendimento de um chamado.
- Resolver chamados.
- Encerrar chamados resolvidos.
- Cancelar chamados.

Cada chamado possui um identificador único, título, descrição, prioridade, status e informações relacionadas às datas de criação, atualização e encerramento.

## Arquitetura

O projeto utiliza Clean Architecture, organizando o sistema em quatro camadas principais: Domain, Application, Infrastructure e API.

A separação permite que as regras de negócio e os casos de uso sejam desenvolvidos e testados sem depender de um banco de dados ou de uma interface HTTP.

### Domain

Camada central do sistema, responsável pelas entidades e regras de negócio.

Contém a entidade `Ticket`, os enumeradores de status e prioridade, as validações e os comportamentos relacionados ao ciclo de vida dos chamados.

Não possui dependências das demais camadas da aplicação.

### Application

Responsável pela execução e coordenação dos casos de uso.

Utiliza as entidades do Domain e define os contratos necessários para realizar operações externas, como a persistência de dados.

Contém:

- Use Cases.
- DTOs de entrada e saída.
- Interfaces de repositórios.
- Mapeamento entre entidades e DTOs.

### Infrastructure

Responsável pelos detalhes técnicos necessários ao funcionamento da aplicação.

Será utilizada para implementar os contratos de persistência definidos pela Application e realizar a integração com o banco de dados.

### API

Camada responsável pela comunicação HTTP entre o sistema e seus consumidores.

Será utilizada para disponibilizar os casos de uso através de endpoints REST, configurar a injeção de dependência e tratar as respostas HTTP.

## Direção das dependências

As dependências entre os projetos seguem a regra de dependência da Clean Architecture, mantendo as camadas internas independentes dos detalhes externos.

```mermaid
flowchart TD
    API[ServiceDesk.Api]
    APP[ServiceDesk.Application]
    INFRA[ServiceDesk.Infrastructure]
    DOMAIN[ServiceDesk.Domain]

    API --> APP
    API --> INFRA
    INFRA --> APP
    INFRA --> DOMAIN
    APP --> DOMAIN
```

As setas representam referências entre projetos, não necessariamente a ordem de execução das operações.

## Estrutura do projeto

```text
ServiceDesk/
├── src/
│   ├── ServiceDesk.Api/
│   ├── ServiceDesk.Application/
│   │   ├── DTOs/
│   │   │   └── Tickets/
│   │   │       ├── CreateTicketRequest.cs
│   │   │       └── TicketResponse.cs
│   │   ├── Interfaces/
│   │   │   └── ITicketRepository.cs
│   │   ├── Mappings/
│   │   │   └── TicketMapper.cs
│   │   └── UseCases/
│   │       └── Tickets/
│   │           ├── CreateTicketUseCase.cs
│   │           ├── GetTicketByIdUseCase.cs
│   │           ├── GetAllTicketsUseCase.cs
│   │           └── StartTicketProgressUseCase.cs
│   ├── ServiceDesk.Domain/
│   │   ├── Entities/
│   │   │   └── Ticket.cs
│   │   └── Enums/
│   │       ├── TicketPriority.cs
│   │       └── TicketStatus.cs
│   └── ServiceDesk.Infrastructure/
├── tests/
│   ├── ServiceDesk.Domain.Tests/
│   └── ServiceDesk.Application.Tests/
├── ServiceDesk.slnx
└── README.md
```

## Modelagem do domínio

A entidade `Ticket` representa um chamado de suporte técnico e concentra as regras relacionadas à sua criação e alteração de estado.

### Propriedades

| Propriedade | Tipo | Descrição |
|---|---|---|
| Id | Guid | Identificador único |
| Title | string | Título do chamado |
| Description | string | Descrição do problema |
| Priority | TicketPriority | Prioridade do chamado |
| Status | TicketStatus | Estado atual |
| CreatedAt | DateTime | Data de criação |
| UpdatedAt | DateTime? | Data da última atualização |
| ClosedAt | DateTime? | Data de encerramento ou cancelamento |

### Prioridades

| Prioridade | Valor |
|---|---|
| Low | 1 |
| Medium | 2 |
| High | 3 |
| Critical | 4 |

### Estados

| Estado | Descrição |
|---|---|
| Open | Chamado registrado, aguardando atendimento |
| InProgress | Atendimento iniciado |
| Resolved | Problema resolvido |
| Closed | Chamado encerrado |
| Cancelled | Chamado cancelado |

### Ciclo de vida

```mermaid
stateDiagram-v2
    [*] --> Open
    Open --> InProgress: StartProgress()
    InProgress --> Resolved: Resolve()
    Resolved --> Closed: Close()
    Open --> Cancelled: Cancel()
    InProgress --> Cancelled: Cancel()
    Closed --> [*]
    Cancelled --> [*]
```

As transições são controladas pela própria entidade, impedindo alterações incompatíveis com as regras de negócio.

### Regras de negócio

- Todo chamado é criado com o status `Open`.
- O título e a descrição são obrigatórios.
- A prioridade deve possuir um valor válido.
- Somente chamados abertos podem iniciar atendimento.
- Somente chamados em atendimento podem ser resolvidos.
- Somente chamados resolvidos podem ser encerrados.
- Somente chamados abertos ou em atendimento podem ser cancelados.
- Chamados encerrados ou cancelados não permitem novas transições de estado.
- Transições inválidas geram exceções sem modificar o estado da entidade.

## Casos de uso

Os casos de uso são organizados individualmente, permitindo que cada operação possua suas próprias responsabilidades e dependências.

| Caso de uso | Responsabilidade | Situação |
|---|---|---|
| CreateTicketUseCase | Registrar um chamado | Implementado |
| GetTicketByIdUseCase | Consultar um chamado | Implementado |
| GetAllTicketsUseCase | Listar chamados | Implementado |
| StartTicketProgressUseCase | Iniciar atendimento | Implementado |
| ResolveTicketUseCase | Resolver um chamado | Planejado |
| CloseTicketUseCase | Encerrar um chamado | Planejado |
| CancelTicketUseCase | Cancelar um chamado | Planejado |

### Criação de um chamado

O caso de uso recebe um DTO de entrada, cria uma entidade através do Domain, solicita sua persistência e retorna um DTO de resposta.

```mermaid
flowchart TD
    A[CreateTicketRequest]
    B[CreateTicketUseCase]
    C[Ticket]
    D[ITicketRepository]
    E[TicketMapper]
    F[TicketResponse]

    A --> B
    B --> C
    C -->|Entidade criada| D
    D -->|Persistência concluída| E
    E --> F
```

### Consulta de um chamado

O caso de uso recebe um identificador e solicita ao repositório a recuperação da entidade correspondente.

```mermaid
flowchart TD
    A[Guid id] --> B[GetTicketByIdUseCase]
    B --> C[GetByIdAsync]
    C --> D{Ticket encontrado?}
    D -->|Sim| E[TicketMapper]
    D -->|Não| F[null]
    E --> G[TicketResponse]
```

### Listagem de chamados

A listagem utiliza LINQ para transformar uma coleção de entidades em uma coleção de DTOs.

```mermaid
flowchart TD
    A[GetAllTicketsUseCase]
    B[GetAllAsync]
    C[Coleção de Tickets]
    D[LINQ Select]
    E[TicketMapper]
    F[ToList]
    G[Coleção de TicketResponse]

    A --> B
    B --> C
    C --> D
    D --> E
    E --> F
    F --> G
```

Quando não existem chamados cadastrados, o caso de uso retorna uma coleção vazia.

### Início de atendimento

A alteração de estado é executada pelo Domain. O caso de uso coordena a recuperação, alteração e persistência da entidade.

```mermaid
flowchart TD
    A[Guid id] --> B[StartTicketProgressUseCase]
    B --> C[GetByIdAsync]
    C --> D{Ticket encontrado?}

    D -->|Não| E[null]
    D -->|Sim| F[Ticket.StartProgress]

    F --> G{Transição válida?}
    G -->|Não| H[InvalidOperationException]
    G -->|Sim| I[Status InProgress]

    I --> J[UpdateAsync]
    J --> K[TicketMapper]
    K --> L[TicketResponse]
```

## DTOs e mapeamento

Os DTOs são utilizados para separar os dados de entrada e saída das entidades de domínio.

O `CreateTicketRequest` contém apenas as informações necessárias para registrar um chamado.

O `TicketResponse` representa os dados resultantes das operações realizadas pela aplicação.

```mermaid
flowchart LR
    A[Request DTO] --> B[Use Case]
    B --> C[Domain Entity]
    C --> D[Mapper]
    D --> E[Response DTO]
```

O mapeamento é realizado manualmente através de métodos de extensão, sem dependência de bibliotecas externas de mapeamento.

## Persistência

O acesso aos dados é abstraído através da interface `ITicketRepository`, definida na camada Application.

```csharp
public interface ITicketRepository
{
    Task AddAsync(Ticket ticket);

    Task<Ticket?> GetByIdAsync(Guid id);

    Task<IReadOnlyList<Ticket>> GetAllAsync();

    Task UpdateAsync(Ticket ticket);

    Task DeleteAsync(Ticket ticket);
}
```

Os casos de uso dependem desse contrato, permitindo que sejam implementados e testados independentemente do mecanismo de persistência.

```mermaid
flowchart TD
    A[Use Case] --> B[ITicketRepository]
    C[TicketRepository] -. Implementa .-> B
    C --> D[Entity Framework Core]
    D --> E[(PostgreSQL)]
```

A implementação concreta do repositório será desenvolvida na camada Infrastructure.

## Princípios e padrões utilizados

| Conceito | Aplicação no projeto |
|---|---|
| Clean Architecture | Separação das camadas e direção das dependências |
| Rich Domain Model | Regras e comportamentos concentrados nas entidades |
| Repository Pattern | Abstração do acesso aos dados |
| Dependency Inversion | Dependência de contratos em vez de implementações concretas |
| Dependency Injection | Fornecimento das dependências através de construtores |
| Single Responsibility | Separação dos casos de uso e demais responsabilidades |
| DTO Pattern | Separação entre entidades e contratos de entrada e saída |
| Mapper | Transformação entre entidades e DTOs |
| Guard Clauses | Interrupção antecipada de fluxos inválidos |
| DRY | Reutilização de componentes e métodos auxiliares |
| AAA | Organização dos testes em Arrange, Act e Assert |

## Testes automatizados

Os testes unitários são desenvolvidos utilizando xUnit e Moq.

### Testes do Domain

Verificam as regras de negócio da entidade `Ticket`, incluindo:

- Criação de chamados.
- Validação dos parâmetros.
- Transições válidas de estado.
- Rejeição de transições inválidas.
- Consistência das datas de atualização e encerramento.

### Testes da Application

Verificam o comportamento dos casos de uso e suas interações com as dependências.

O Moq permite substituir o repositório por uma implementação simulada durante os testes.

```mermaid
flowchart TD
    A[Teste unitário] --> B[Use Case]
    B --> C[Domain real]
    B --> D[Mock Repository]
    B --> E[Mapper real]
    E --> F[DTO de resposta]
    F --> G[Assert]
    D --> H[Verify]
```

Os principais cenários contemplados incluem operações bem-sucedidas, entidades inexistentes, dados inválidos e falhas nas dependências.

Os testes são executados sem necessidade de conexão com um banco de dados.

### Organização dos testes

Os testes utilizam o padrão AAA:

- **Arrange:** preparação dos objetos e dependências.
- **Act:** execução da operação.
- **Assert:** verificação dos resultados e interações.

Métodos auxiliares são utilizados para reduzir duplicações na preparação dos cenários.

## Executando o projeto

### Pré-requisitos

- .NET SDK 10
- Git

### Restaurar dependências

```bash
dotnet restore
```

### Compilar a Solution

```bash
dotnet build
```

### Executar os testes

```bash
dotnet test
```

### Executar somente os testes do Domain

```bash
dotnet test tests/ServiceDesk.Domain.Tests
```

### Executar somente os testes da Application

```bash
dotnet test tests/ServiceDesk.Application.Tests
```

A execução completa do sistema através da API estará disponível após a implementação da camada Infrastructure e dos endpoints.

## Roadmap

- [x] Estrutura inicial da Solution
- [x] Organização das camadas
- [x] Modelagem da entidade Ticket
- [x] Regras de negócio e transições de estado
- [x] Testes unitários do Domain
- [x] DTOs e mapeamento
- [x] Contrato de persistência
- [x] Caso de uso de criação
- [x] Casos de uso de consulta
- [x] Caso de uso de início de atendimento
- [ ] Finalização dos testes de alteração de estado
- [ ] Caso de uso de resolução
- [ ] Caso de uso de encerramento
- [ ] Caso de uso de cancelamento
- [ ] Implementação da Infrastructure
- [ ] Integração com Entity Framework Core
- [ ] Configuração do PostgreSQL
- [ ] Implementação dos endpoints REST
- [ ] Tratamento global de exceções
- [ ] Testes de integração
- [ ] Autenticação e autorização
- [ ] Interface web com Blazor
- [ ] Containerização com Docker