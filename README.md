# Controle de Gastos - Sistema de Gestão Financeira

Este é um sistema de controle de gastos desenvolvido com ASP.NET Core, utilizando Clean Architecture e boas práticas de desenvolvimento.

## Arquitetura do Projeto

O projeto segue os princípios da Clean Architecture, dividido em camadas:

### Domain (ControleGastos.Domain)
- Contém as entidades de negócio
- Interfaces dos repositórios
- Value Objects
- Regras de negócio fundamentais

## Controle de Gastos - Sistema de Gestão Financeira

Este repositório contém um sistema de controle de gastos construído com ASP.NET Core seguindo uma arquitetura em camadas (Domain / Application / Infrastructure / API). Abaixo estão instruções para executar, testar e configurar integrações (ex.: Google OAuth) em desenvolvimento.

## Sumário rápido

- Backend: backend/src/ControleGastos.Api (API ASP.NET Core)
- Aplicação: backend/src/ControleGastos.Application
- Domínio: backend/src/ControleGastos.Domain
- Infra: backend/src/ControleGastos.Infrastructure
- Tests: backend/tests (unit + integration)
- Frontend: frontend (Vite + Vue)

## Requisitos (dev)

- .NET 8 SDK (net8.0)
- Node 18+ / npm ou pnpm (para frontend)
- (Opcional) GitHub CLI (`gh`) para criar repositórios remotamente

## Comandos principais

Na raiz do projeto (onde este README está):

- Restaurar e compilar toda a solução:

```bash
dotnet build backend/ControleGastos.sln
```

- Executar a API (modo desenvolvimento):

```bash
dotnet run --project backend/src/ControleGastos.Api
```

Isso iniciará a API e o Swagger estará disponível em:

- http://localhost:5000/swagger (HTTP)
- https://localhost:5001/swagger (HTTPS)

- Executar testes (unit + integration):

```bash
dotnet test
# Ou executar apenas integração:
dotnet test backend/tests/ControleGastos.IntegrationTests/ControleGastos.IntegrationTests.csproj
```

- Frontend (desenvolvimento):

```bash
cd frontend
npm install
npm run dev
```

## Banco de dados e migrações

Por padrão a aplicação usa SQL Server em produção. Para executar migrações localmente (quando estiver usando SQL Server):

```bash
dotnet ef database update --project backend/src/ControleGastos.Infrastructure --startup-project backend/src/ControleGastos.Api
```

Para testes de integração, o projeto já foi adaptado para usar o provider InMemory (não é necessário SQL Server para rodar os testes de integração que acompanham o repositório).

## Configuração do Google OAuth (desenvolvimento)

1) Criar credenciais no Google Cloud Console

- Acesse: https://console.cloud.google.com/
- Crie um projeto (ou escolha um existente)
- Menu -> APIs & Services -> Credentials
- Configure OAuth consent screen (External ou Internal conforme seu caso)
- Crie um OAuth Client ID do tipo "Web application"

2) Redirecionamentos (Authorized redirect URIs)

- Para desenvolvimento com Kestrel use (ajuste porta se necessário):
  - https://localhost:5001/signin-google
  - http://localhost:5000/signin-google

3) Anote o Client ID e Client Secret gerados

4) Como fornecer as credenciais para a aplicação

- Recomendado: use variáveis de ambiente (não comite credenciais em arquivos do repositório):

```bash
export Authentication__Google__ClientId="<SEU_CLIENT_ID>"
export Authentication__Google__ClientSecret="<SEU_CLIENT_SECRET>"
export Jwt__Key="uma-chave-muito-secreta-e-comprida"
export Jwt__Issuer="ControleGastos"
# Porta e URLs se necessário
```

- Alternativa (apenas para desenvolvimento local): coloque em `backend/src/ControleGastos.Api/appsettings.Development.json` (NÃO COMITAR credenciais reais):

```json
{
  "Authentication": {
    "Google": {
      "ClientId": "<SEU_CLIENT_ID>",
      "ClientSecret": "<SEU_CLIENT_SECRET>"
    }
  },
  "Jwt": {
    "Key": "uma-chave-muito-secreta-e-comprida",
    "Issuer": "ControleGastos"
  }
}
```

Observações:

- Ao usar variáveis de ambiente com .NET, as seções são mapeadas usando duplo underscore: `Authentication__Google__ClientId`.
- Mantenha ClientSecret seguro. Para CI, configure secrets no provedor (GitHub Actions secrets, Azure Key Vault, etc.).

## GitHub: criar repositório remoto e push (opções)

Opção A — Usando GitHub CLI (recomendado se você já está autenticado com `gh`):

```bash
# na raiz do repositório
gh repo create <seu-usuario>/<nome-do-repo> --public --source=. --remote=origin --push
# ou para privado
gh repo create <seu-usuario>/<nome-do-repo> --private --source=. --remote=origin --push
```

Opção B — Manual (web + git):

1. Crie o repositório no GitHub via UI
2. No seu repositório local:

```bash
git remote add origin git@github.com:<seu-usuario>/<nome-do-repo>.git
git branch -M main
git push -u origin main
```

Notas de segurança e higiene:

- Antes de publicar, confirme que não há credenciais em arquivos versionados (appsettings.Development.json com secrets, `.env`, etc.).
- Use um `.gitignore` apropriado (o template do Visual Studio / dotnet normalmente já cobre bin/, obj/, secrets, etc.).

## Sugestões para CI (breve)

- Crie um workflow GitHub Actions que execute:
  - dotnet build
  - dotnet test
  - (Opcional) publicar o container ou artefato
- Configure secrets no repositório (GH secrets) para Google Client Secret e JWT key

## Ajuda / Próximos passos

- Quer que eu crie o repositório no GitHub e faça push agora? Se sim, informe:
  - Nome do repositório (ex.: `controle-gastos`)
  - Visibilidade: `public` ou `private`
  - Preferência: usar `gh` (recomendado) ou criar manualmente e eu apenas adiciono o remote+push

- Se autorizar, eu posso executar os comandos aqui (preciso que `gh` esteja instalado e autenticado, ou que você forneça acesso/um token). Não irei exfiltrar segredos.

---

Se quiser que eu execute a criação do repo e o push, diga o nome e a visibilidade; eu verifico se `gh` está disponível e peço confirmação antes do push.
