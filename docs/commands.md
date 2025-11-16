# Comandos de Criação e Configuração do Projeto

## Estrutura Inicial

```bash
# Criar a solução
dotnet new sln -n ControleGastos
# Finalidade: Cria um novo arquivo de solução .NET para organizar os projetos

# Criar os projetos com suas respectivas responsabilidades
dotnet new classlib -n ControleGastos.Domain
# Finalidade: Cria o projeto de domínio que contém as entidades e regras de negócio core

dotnet new classlib -n ControleGastos.Application
# Finalidade: Cria o projeto de aplicação que contém a lógica de aplicação e casos de uso

dotnet new classlib -n ControleGastos.Infrastructure
# Finalidade: Cria o projeto de infraestrutura que contém implementações concretas (banco de dados, serviços externos)

dotnet new webapi -n ControleGastos.Api
# Finalidade: Cria o projeto da API Web que expõe os endpoints REST

dotnet new xunit -n ControleGastos.UnitTests
# Finalidade: Cria o projeto de testes unitários

dotnet new xunit -n ControleGastos.IntegrationTests
# Finalidade: Cria o projeto de testes de integração
```

## Adicionar Projetos à Solução

```bash
# Adicionar todos os projetos à solução
dotnet sln add src/ControleGastos.Domain/ControleGastos.Domain.csproj
dotnet sln add src/ControleGastos.Application/ControleGastos.Application.csproj
dotnet sln add src/ControleGastos.Infrastructure/ControleGastos.Infrastructure.csproj
dotnet sln add src/ControleGastos.Api/ControleGastos.Api.csproj
dotnet sln add tests/ControleGastos.UnitTests/ControleGastos.UnitTests.csproj
dotnet sln add tests/ControleGastos.IntegrationTests/ControleGastos.IntegrationTests.csproj
# Finalidade: Adiciona os projetos criados à solução para gerenciamento centralizado
```

## Configurar Dependências entre Projetos

```bash
# Adicionar referências entre projetos seguindo a arquitetura Clean Architecture
dotnet add src/ControleGastos.Application/ControleGastos.Application.csproj reference src/ControleGastos.Domain/ControleGastos.Domain.csproj
# Finalidade: Permite que o projeto Application utilize as classes e interfaces do Domain

dotnet add src/ControleGastos.Infrastructure/ControleGastos.Infrastructure.csproj reference src/ControleGastos.Application/ControleGastos.Application.csproj
# Finalidade: Permite que o projeto Infrastructure utilize os serviços e interfaces da Application

dotnet add src/ControleGastos.Api/ControleGastos.Api.csproj reference src/ControleGastos.Infrastructure/ControleGastos.Infrastructure.csproj
# Finalidade: Permite que a API utilize os serviços da Infrastructure
```

## Pacotes NuGet Instalados

```bash
# Entity Framework Core e SQL Server
dotnet add src/ControleGastos.Infrastructure/ControleGastos.Infrastructure.csproj package Microsoft.EntityFrameworkCore.SqlServer
# Finalidade: Adiciona suporte ao Entity Framework Core com SQL Server

# Identity para autenticação
dotnet add src/ControleGastos.Infrastructure/ControleGastos.Infrastructure.csproj package Microsoft.AspNetCore.Identity.EntityFrameworkCore
# Finalidade: Adiciona suporte ao ASP.NET Core Identity para autenticação e autorização

# JWT Bearer para tokens
dotnet add src/ControleGastos.Api/ControleGastos.Api.csproj package Microsoft.AspNetCore.Authentication.JwtBearer
# Finalidade: Adiciona suporte à autenticação via JWT tokens

# Google Authentication
dotnet add src/ControleGastos.Api/ControleGastos.Api.csproj package Microsoft.AspNetCore.Authentication.Google
# Finalidade: Adiciona suporte à autenticação via Google

# Entity Framework Design (para migrations)
dotnet add src/ControleGastos.Api/ControleGastos.Api.csproj package Microsoft.EntityFrameworkCore.Design
# Finalidade: Adiciona suporte para comandos de migration do Entity Framework Core
```

## Comandos de Banco de Dados

```bash
# Criar uma nova migration
dotnet ef migrations add InitialCreate --project src/ControleGastos.Infrastructure --startup-project src/ControleGastos.Api
# Finalidade: Cria o script de criação inicial do banco de dados

# Aplicar as migrations no banco de dados
dotnet ef database update --project src/ControleGastos.Infrastructure --startup-project src/ControleGastos.Api
# Finalidade: Executa os scripts de migration no banco de dados
```

## Comandos de Execução

```bash
# Compilar a solução
dotnet build
# Finalidade: Compila todos os projetos da solução

# Executar a API
dotnet run --project src/ControleGastos.Api
# Finalidade: Inicia a aplicação web API

# Executar os testes
dotnet test
# Finalidade: Executa todos os testes da solução
```