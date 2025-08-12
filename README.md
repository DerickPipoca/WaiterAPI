# Waiter API

[![License](https://img.shields.io/badge/license-MIT-blue.svg)](/LICENSE)
![.NET 8](https://img.shields.io/badge/.NET-8.0-blueviolet)
![C#](https://img.shields.io/badge/C%23-11.0-green)

---

<p align="center"> Uma API RESTful para gerenciamento de pedidos, mesas e garçons em um restaurante.
    <br> 
</p>

## Conteúdo

- [Sobre o Projeto](#sobre-o-projeto)
- [Pré requisitos](#pré-requisitos)
- [Instalando](#instalando)
- [Rodando](#rodando)
- [Autor](#autor)

## Sobre o projeto

Desenvolvido com o objetivo de aprofundar e fixar conhecimentos práticos no dotNET. O projeto consiste na construção de uma WebAPI robusta utilizando tecnologias como Entity Framework Core, AutoMapper e FluentValidation.
<br>

### Tecnologias usadas

- **Linguagem e Framework:**
  - [C#](https://learn.microsoft.com/pt-br/dotnet/csharp/)
  - [.NET 8](https://dotnet.microsoft.com/pt-br/) e [ASP.NET Core](https://learn.microsoft.com/pt-br/aspnet/core/)
- **Banco de Dados:**
  - [MySQL](https://www.mysql.com/)
  - [Entity Framework Core 8](https://learn.microsoft.com/pt-br/ef/core/)
- **Bibliotecas e Ferramentas:**
  - [JWT (JSON Web Tokens)](https://jwt.io/) - Autenticação
  - [AutoMapper](https://automapper.org/) - Mapeamento de Objetos
  - [FluentValidation](https://fluentvalidation.net/) - Validação
  - [Swagger](https://swagger.io/) - Documentação da API

## Pré requisitos

Antes de começar, garanta que você tenha as seguintes ferramentas instaladas:

- [.NET SDK 8](https://dotnet.microsoft.com/pt-br/download/dotnet/8.0)
- [MySQL Server](https://www.mysql.com/downloads/)

## Instalando

Siga os passos abaixo para ter uma cópia do projeto rodando em sua máquina.

1. Clonar o repositório para a máquina local:

```Bash
git clone https://github.com/DerickPipoca/WaiterAPI.git
```

2. Entrar na pasta do projeto:

```Bash
cd WaiterAPI
```

3. O projeto separa as configurações públicas das informações sensíveis. As configurações públicas para o JWT já estão no appsettings.json e devem parecer com o exemplo abaixo:

```JSON
  "JWT" : {
    "Issuer" : "https://localhost:7017/",
    "Audience" : "https://localhost:7017/",
    "DurationInMinutes" : 180
  }
```

As informações sensíveis devem ser configuradas via User Secrets. No terminal, na pasta do projeto, execute os comandos abaixo para configurar os segredos da aplicação:

```Bash
#Iniciar user-secrets
dotnet user-secrets init

#Configurar a Connection String do MySQL
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Database=waiterdb;Uid=root;Pwd=sua_senha;"

#Configurar a Key do JWT
dotnet user-secrets set "JWT:Key" "Senha-Longa1234567890-1234567890-1234567890"
```

4. Restaure as dependências do .NET:

```Bash
dotnet restore
```

5. Aplique as migrações do banco de dados:

```Bash
dotnet ef database update
```

## Rodando

```Bash
# Rodar a API
dotnet run
```

Para entrar no swagger, utilize o link: https://localhost:7017/swagger

## Autor

[@DerickPipoca](https://github.com/DerickPipoca)<a name = "autor"></a>
