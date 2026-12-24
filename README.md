# Gestão de Vendas API

[![CI](https://github.com/ramos-coderexpert/GestaoDeVendas/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/ramos-coderexpert/GestaoDeVendas/actions/workflows/ci.yml)

API REST para gerenciamento de vendas, clientes e produtos desenvolvida em .NET 8 com autenticação JWT.

## 🚀 Tecnologias

- **.NET 8**
- **Entity Framework Core 8**
- **SQL Server 2022**
- **Docker & Docker Compose**
- **JWT Authentication**
- **Swagger/OpenAPI**
- **FluentValidation**

---

## 📋 Pré-requisitos

Para rodar este projeto, você precisa ter instalado:

### **1. Docker Desktop**
- **Download:** https://www.docker.com/products/docker-desktop
- **⚠️ IMPORTANTE:** Certifique-se de que o Docker está configurado para usar **Linux Containers**

#### Como verificar/configurar Linux Containers:
1. Clique com botão direito no ícone do Docker na bandeja do sistema
2. Se aparecer **"Switch to Linux containers..."**, clique nele
3. Aguarde o Docker reiniciar

### **2. Git**
- **Download:** https://git-scm.com/downloads

### **3. (Opcional) .NET 8 SDK**
Apenas necessário se quiser rodar localmente fora do Docker:
- **Download:** https://dotnet.microsoft.com/download/dotnet/8.0

---

## 🔧 Como Rodar o Projeto
### **Passo 1: Clonar o Repositório**

- abra um prompt de comando dentro do diretório C:
- digite o seguinte comando: `git clone https://github.com/ramos-coderexpert/GestaoDeVendas.git` e pressione enter

### **Passo 2: Build da Imagem Docker**
- abra um prompt de comando dentro da raiz do projeto (no mesmo diretório onde você encontra o arquivo de solution "GestaoDeVendas.sln")
- rode o seguinte comando: `docker build -t gestao-vendas-api .`

### **Passo 3: Definir o primeiro admin**

- no mesmo diretório, copie o arquivo `.env.example` para `.env` e preencha `ADMIN_EMAIL` e `ADMIN_SENHA` (mínimo de 6 caracteres)

### **Passo 4: Subir os Containers**

- no mesmo prompt, rode o comando: `docker-compose up -d`


Pronto! A API estará disponível em: http://localhost:5000/swagger


Lembre-se:

- O link para acesso no Browser é http://localhost:5000/swagger (http -> sem o 's')


## 🔧 Como Começar

- use o email e a senha do admin que você definiu. O cadastro público cria apenas clientes com papel `user` e saldo zero; o admin altera os dois depois, pelo PUT de `/api/Cliente`.
- faça o login através do endpoint `/api/Cliente/login`
- copie o token JWT e utilize no authorizer confirme as instruções


## Se preferir rodar o projeto Sem Docker:

1. Clonar
  - `git clone https://github.com/testeCmCapital/TesteLucasRamos.git`
  - `cd GestaoDeVendas/BackEnd/GestaoDeVendas`

2. Ajustar appsettings.json (connection string) -> (tente utilizar o banco de dados localmente)

3. Restaurar dependências
  - `dotnet restore`

4. Criar banco de dados
  - `cd GestaoDeVendas.Api`
  - `dotnet ef database update --project GestaoDeVendas.Infrastructure`
  - Se o comando acima retornar um erro, tente o seguinte, dentro do Package Manager Console: `Update-Database`

5. Definir o primeiro admin, no PowerShell
  - `$env:AdminInicial__Email="seu-email"`
  - `$env:AdminInicial__Senha="sua-senha"`

6. Rodar
  - `dotnet run --launch-profile "https" `




