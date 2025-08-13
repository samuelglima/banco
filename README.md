# BancoApp - Projeto DDD em .NET 8

Este projeto é um **exemplo de aplicação DDD (Domain-Driven Design)** em .NET 8 LTS, implementando uma **simulação de transferência bancária**.  
Ele possui camadas separadas: **Domain, Application, Infrastructure e API**, seguindo boas práticas de DDD e testes unitários.

---

## 📂 Estrutura do Projeto


---

## 🚀 Funcionalidades

- Criar contas bancárias (simuladas em memória)
- Transferir valores entre contas
- Validação de saldo e regras de negócio no Domain
- Testes unitários das entidades, serviços de domínio e application services

---

## ⚡ Tecnologias

- **.NET 8 LTS**
- **C# 12**
- **xUnit** - para testes unitários
- **Moq** - para mocks de repositório
- **Swagger** - documentação da API
- Arquitetura **DDD** (Domain-Driven Design)

---

## 💻 Pré-requisitos

- .NET 8 SDK instalado ([Download](https://dotnet.microsoft.com/pt-br/download/dotnet/8.0))
- Visual Studio Code ou Visual Studio
- Homebrew (opcional, para instalar .NET no macOS)

---

## 🏗 Como rodar o projeto

1. Clone o repositório:

```bash
git clone https://github.com/samuelglima/banco.git
cd BancoApp/Banco.API
