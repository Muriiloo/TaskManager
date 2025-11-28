# TaskManager API 📝

Projeto desenvolvido para estudos e prática de **Arquitetura em Camadas** utilizando .NET 8 e C#.

## 🎯 Objetivo

Este projeto foi criado com o objetivo de praticar conceitos de **Clean Architecture** e organização de código em camadas, sem a complexidade de um banco de dados real.

## 🏗️ Arquitetura

O projeto está organizado em **3 camadas**:

### 📦 TaskManager.API
- Camada de apresentação
- Contém os controllers da API REST
- Responsável por receber as requisições HTTP

### ⚙️ TaskManager.Application
- Camada de aplicação
- Contém os **Use Cases** (casos de uso)
- Implementa a lógica de negócio

### 💬 TaskManager.Communication
- Camada de comunicação
- Contém os **DTOs** (Data Transfer Objects)
- Define as requisições e respostas da API

## 🚀 Funcionalidades

A API possui as seguintes operações para gerenciamento de tarefas:

- ✅ **POST** `/api/task` - Criar uma nova tarefa
- 📋 **GET** `/api/task` - Listar todas as tarefas
- 🔍 **GET** `/api/task/{id}` - Buscar tarefa por ID
- ✏️ **PUT** `/api/task/{id}` - Atualizar uma tarefa
- 🗑️ **DELETE** `/api/task/{id}` - Excluir uma tarefa

## 📊 Modelo de Tarefa

Cada tarefa possui:

- **Id** - Identificador único
- **Name** - Nome da tarefa
- **Description** - Descrição detalhada
- **Priority** - Prioridade (Low, Medium, High)
- **DueDate** - Data de vencimento
- **Status** - Status (Pending, InProgress, Completed)

## 🛠️ Tecnologias Utilizadas

- **.NET 8**
- **C# 12.0**
- **ASP.NET Core Web API**

## ▶️ Como Executar

1. Clone o repositório
2. Abra o projeto no Visual Studio 2022 ou superior
3. Execute o projeto `TaskManager.API`
4. Acesse o Swagger em: `https://localhost:porta/swagger`

## 📚 Conceitos Praticados

- ✨ Separação de responsabilidades
- 🎯 Clean Architecture
- 📁 Organização em camadas
- 🔄 Use Cases pattern
- 📮 DTOs (Request/Response)
- 🌐 API RESTful

## ⚠️ Observações

Este é um projeto de **estudos**, portanto:
- ❌ Não possui banco de dados (dados são simulados)
- ❌ Não possui autenticação/autorização
- ❌ Não possui validações complexas
- ❌ Não possui testes unitários

O foco principal é a **estrutura e organização** do código em camadas.

## 👨‍💻 Autor

Desenvolvido para fins educacionais e prática de arquitetura de software.

---

⭐ Projeto desenvolvido para aprendizado de Arquitetura em Camadas com .NET
