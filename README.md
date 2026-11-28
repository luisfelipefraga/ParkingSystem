# ParkingSystem

Sistema web para gerenciamento de estacionamento, desenvolvido como parte de um teste técnico para a vaga de Desenvolvedor Júnior.

## Funcionalidades

- Registro de entrada e saída de veículos.
- Consulta de movimentações pela placa.
- Listagem de veículos estacionados.
- Histórico de movimentações.
- Cadastro e edição de tabelas de preços.
- Controle de vigência das tarifas.
- Cálculo automático do valor da permanência.
- Validação de entradas duplicadas.
- Persistência local dos dados.

## Tecnologias utilizadas

**Backend**

- C#
- .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- SQLite
- xUnit

**Frontend**

- React
- TypeScript
- Vite
- CSS
- Fetch API

## Arquitetura

O projeto utiliza uma arquitetura em camadas, buscando separar as responsabilidades da aplicação e reduzir o acoplamento entre as regras de negócio e a infraestrutura.

| Projeto | Responsabilidade |
|---|---|
| ParkingSystem.API | Controllers, configuração da aplicação e tratamento de exceções HTTP. |
| ParkingSystem.Core | Entidades, DTOs, interfaces, services e regras de negócio. |
| ParkingSystem.Infrastructure | Repositórios, contexto do banco e migrations. |
| ParkingSystem.Tests | Testes unitários. |
| frontend | Interface web e comunicação com a API. |

O Core não possui dependências dos demais projetos, permitindo testar as regras de negócio independentemente do banco de dados e da API.

## Regras de cobrança

- Permanências de até 30 minutos recebem cobrança de 50% do valor da hora inicial.
- Permanências superiores a 30 minutos e de até uma hora recebem cobrança integral da hora inicial.
- Após a primeira hora, são consideradas as horas adicionais.
- Existe uma tolerância de 10 minutos após cada hora completa.
- Os valores da tarifa são armazenados no momento da entrada do veículo, preservando a cobrança original mesmo após alterações na tabela de preços.
- Frações de minuto são arredondadas para cima para fins de cobrança.
- Valores monetários são arredondados para duas casas decimais.

### Exemplos de cobrança

Considerando uma hora inicial de R$ 2,00 e uma hora adicional de R$ 1,00:

| Permanência | Valor |
|---|---:|
| 15 minutos | R$ 1,00 |
| 30 minutos | R$ 1,00 |
| 31 minutos | R$ 2,00 |
| 60 minutos | R$ 2,00 |
| 70 minutos | R$ 2,00 |
| 71 minutos | R$ 3,00 |
| 120 minutos | R$ 3,00 |
| 130 minutos | R$ 3,00 |
| 131 minutos | R$ 4,00 |

## Pré-requisitos

- .NET 10 SDK
- Node.js 24
- npm
- Git

Não é necessário instalar um servidor de banco de dados, pois a aplicação utiliza SQLite.

## Como executar

### 1. Clonar o repositório

```bash
git clone https://github.com/luisfelipefraga/ParkingSystem.git
cd ParkingSystem
```

### 2. Configurar o backend

```bash
cd backend
dotnet restore
```

Instalar a ferramenta de migrations, caso ainda não esteja instalada:

```bash
dotnet tool install --global dotnet-ef --version 10.0.14
```

Criar o banco de dados:

```bash
dotnet ef database update --project ParkingSystem.Infrastructure --startup-project ParkingSystem.API
```

Iniciar a API:

```bash
dotnet run --project ParkingSystem.API --no-launch-profile --urls "http://localhost:5000"
```

A API estará disponível em http://localhost:5000.

### 3. Configurar o frontend

Em outro terminal, a partir da raiz do projeto:

```bash
cd frontend
npm ci
npm run dev
```

A interface estará disponível em http://localhost:5173.

### 4. Utilizar a aplicação

Antes de registrar a entrada de um veículo, é necessário cadastrar uma tabela de preços cuja vigência contemple a data atual.

Após cadastrar a tabela, acesse a aba Estacionamento para registrar entradas, saídas e consultar movimentações.

## Endpoints da API

| Método | Endpoint | Descrição |
|---|---|---|
| GET | /api/parking | Listar movimentações |
| GET | /api/parking/active | Listar veículos estacionados |
| GET | /api/parking/plate/{plate} | Consultar histórico pela placa |
| POST | /api/parking/entry | Registrar entrada |
| POST | /api/parking/exit | Registrar saída |
| GET | /api/prices | Listar tabelas de preços |
| POST | /api/prices | Cadastrar tabela de preços |
| PUT | /api/prices/{id} | Atualizar tabela de preços |

## Testes unitários

Os testes unitários foram desenvolvidos utilizando xUnit, contemplando:

- Cálculo da cobrança.
- Valores limites das regras de negócio.
- Tolerância de minutos.
- Preços personalizados.
- Arredondamento monetário.
- Validação de parâmetros negativos.
- Tratamento de exceções.

Para executar os testes, acesse a pasta backend:

```bash
dotnet test
```

## Validações da aplicação

Também foram realizados testes funcionais utilizando Postman e a interface web, incluindo:

- Entrada e saída de veículos.
- Busca por placas existentes e inexistentes.
- Conflitos de vigência.
- Ausência de tabela de preços vigente.
- Normalização de placas.
- Entradas duplicadas.
- Preservação dos valores aplicados na entrada.
- Persistência dos dados após reiniciar a aplicação.

## Decisões técnicas

- Utilização de SQLite para simplificar a instalação e execução local.
- Separação das regras de negócio em services e calculator.
- Utilização de interfaces para reduzir o acoplamento entre as camadas.
- Tratamento centralizado das exceções por middleware.
- Utilização de DTOs para controlar os dados recebidos e retornados pela API.
- Versionamento da estrutura do banco por migrations.

## Autor

Luis Fraga

Projeto desenvolvido para avaliação técnica de desenvolvimento de software.