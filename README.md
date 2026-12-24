# Gestão de Vendas API

[![CI](https://github.com/ramos-coderexpert/GestaoDeVendas/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/ramos-coderexpert/GestaoDeVendas/actions/workflows/ci.yml)

API REST para controlar clientes, produtos e vendas. Antes de registrar uma venda, ela confere se o cliente tem saldo e se há estoque. Se algo faltar, a venda é recusada e nada é alterado.

Projeto pessoal em .NET 8, com SQL Server, autenticação JWT e mais de 550 testes automatizados, executados a cada mudança no código.

## O que o sistema faz

- **Vendas consistentes:** a venda, o desconto do saldo e a baixa do estoque são gravados juntos, em uma única transação.
- **Correção de vendas:** ao alterar uma venda, a API cobra ou devolve só a diferença de valor e ajusta o estoque.
- **Acesso por perfil:** o cliente consulta apenas o próprio cadastro. O administrador gerencia clientes, produtos e vendas.
- **Cadastro protegido:** todo cadastro público nasce como `user` e com saldo zero. Só um administrador altera esses dados.
- **Histórico preservado:** clientes e produtos são desativados, não apagados.

## Tecnologias

| Área | Ferramentas |
|---|---|
| API | .NET 8, ASP.NET Core, Swagger |
| Dados | Entity Framework Core 8, SQL Server 2022 |
| Segurança e validação | JWT, FluentValidation |
| Testes | xUnit, Moq, FluentAssertions |
| Entrega | Docker, Docker Compose, GitHub Actions |

## Como o código está organizado

O código fica em `BackEnd/GestaoDeVendas` e segue a Clean Architecture: as dependências apontam para o domínio, que não conhece o banco nem a API.

| Projeto | Responsabilidade |
|---|---|
| `GestaoDeVendas.Api` | Rotas, autorização e tratamento central de erros |
| `GestaoDeVendas.Application` | Casos de uso e validações |
| `GestaoDeVendas.Domain` | Entidades, regras de saldo e estoque, exceções e contratos |
| `GestaoDeVendas.Infrastructure` | EF Core, repositórios, Unit of Work, migrations e geração do JWT |
| `GestaoDeVendas.Tests` | Testes de domínio, serviços, validadores, controller e dependências entre camadas |

## Como rodar com Docker

Você precisa do [Git](https://git-scm.com/downloads) e do [Docker Desktop](https://www.docker.com/products/docker-desktop), usando Linux Containers.

```bash
git clone https://github.com/ramos-coderexpert/GestaoDeVendas.git
cd GestaoDeVendas/BackEnd/GestaoDeVendas
cp .env.example .env
```

Abra o `.env` e preencha os quatro valores. Eles ficam só na sua máquina:

| Variável | O que é |
|---|---|
| `DB_PASSWORD` | Senha do SQL Server: pelo menos 8 caracteres, com maiúsculas, minúsculas e números |
| `JWT_KEY` | Chave que assina os tokens: pelo menos 32 caracteres aleatórios |
| `ADMIN_EMAIL` | E-mail do primeiro administrador |
| `ADMIN_SENHA` | Senha do primeiro administrador: pelo menos 6 caracteres |

Depois:

```bash
docker build -t gestao-vendas-api .
docker compose up -d
```

A API abre em **http://localhost:5000/swagger**. O banco e as tabelas são criados automaticamente.

### Primeiro acesso

1. Faça login em `POST /api/Cliente/login` com o e-mail e a senha do `.env`.
2. Copie o token da resposta, clique em **Authorize** no Swagger e informe `Bearer SEU_TOKEN`. Ele vale por 5 minutos.
3. Cadastre um cliente e um produto, defina o saldo do cliente em `PUT /api/Cliente` e registre uma venda.

Se preferir o Postman, importe a [collection](Collection%20Postman) e preencha `baseUrl` com `http://localhost:5000`.

## Principais rotas

| Rota | O que faz | Quem acessa |
|---|---|---|
| `POST /api/Cliente` | Cadastra um cliente | Público |
| `POST /api/Cliente/login` | Gera o token de acesso | Público |
| `GET /api/Cliente/{id}` | Consulta um cliente | O próprio cliente ou admin |
| `PUT /api/Cliente` | Altera nome, perfil e saldo | Admin |
| `GET /api/Produto/{id}` | Consulta um produto | Usuário autenticado |
| `POST /api/Produto` | Cadastra um produto | Usuário autenticado |
| `POST /api/Venda` | Registra uma venda | Admin |
| `PUT /api/Venda` | Corrige uma venda | Admin |

A lista completa está no Swagger.

## Testes

Com o [SDK do .NET 8](https://dotnet.microsoft.com/download/dotnet/8.0), na pasta `BackEnd/GestaoDeVendas`:

```bash
dotnet test
```

Os testes não precisam de banco de dados nem de Docker.

<details>
<summary><strong>Rodar sem Docker</strong></summary>

Você precisa do SDK do .NET 8 e de um SQL Server local. Ajuste a `DefaultConnection` em `GestaoDeVendas.Api/appsettings.json`, se necessário. Depois, no PowerShell, na pasta `BackEnd/GestaoDeVendas`:

```powershell
dotnet user-secrets set "Jwt:Key" "sua-chave-com-32-ou-mais-caracteres" --project GestaoDeVendas.Api
$env:AdminInicial__Email = "seu-email"
$env:AdminInicial__Senha = "sua-senha"
dotnet run --project GestaoDeVendas.Api --launch-profile http
```

A API abre em http://localhost:5168/swagger. A chave fica salva fora da pasta do projeto, então o primeiro comando só é necessário uma vez.

</details>

## Próximos passos

- Trocar o SHA-256 das senhas por um hash próprio para senhas, com salt.
- Impedir e-mails duplicados e registrar vendas pelo id do cliente, em vez do nome.

## Autor

Lucas Ramos · [LinkedIn](https://www.linkedin.com/in/lucas-ramos-dotnet-developer) · [GitHub](https://github.com/ramos-coderexpert)
