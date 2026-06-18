# .NET 10 Web API - Architecture Template

Este é um template base estruturado e profissional para o desenvolvimento de aplicações escaláveis, limpas e de alta performance utilizando o **.NET 10**. O projeto foi desenhado seguindo uma variação bem definida da Arquitetura em Camadas (Separation of Concerns), garantindo um acoplamento fraco, facilidade de manutenção e excelente testabilidade.

Este ecossistema foi projetado para funcionar em perfeita harmonia com qualquer framework frontend.

---

## 🚀 Tecnologias e Frameworks

* **Ambiente:** .NET 10 (C# 14)
* **Acesso a Dados:** Entity Framework Core 10 (Design-time migrations e Repositórios Dedicados)
* **Banco de Dados:** Suporte nativo para SQL Server / PostgreSQL (configuráveis via String de Conexão no appsettings)
* **Comunicação Real-Time:** SignalR estruturado na camada de infraestrutura
* **Segurança e Autenticação:** JWT (JSON Web Tokens) com ciclo de vida otimizado, Roles e Claims dinâmicas
* **Validações:** Regras de negócio validadas rigidamente antes da persistência

---

## 🏛️ Arquitetura e Estrutura do Projeto

A solução está organizada em 4 grandes macro-camadas divididas em projetos específicos:

```text
📂 Project Base
 ├── 🌐 1 - Presentation
 │    ├── 🖥️ 1.1 - App (Web)     (Interface ou portal complementar)
 │    └── 🔌 1.2 - API           (Controllers, Middlewares, Filtros e Program.cs)
 │
 ├── 🏢 2 - Domain
 │    ├── 📦 Entities            (Entidades principais do banco de dados)
 │    ├── 🔧 Extensions          (Métodos de extensão e utilitários de domínio)
 │    ├── 🔄 Interfaces          (Contratos dos Repositórios e Serviços)
 │    └── 📊 Models              (Objetos de valor, ViewModels e DTOs)
 │
 ├── 🔌 3 - Infrastructure
 │    ├── 💾 3.1 - Data
 │    │    ├── 📐 Context         (ApplicationDbContext e configurações do EF Core)
 │    │    ├── 🗺️ Mappings        (Mapeamentos Fluentes / Fluent API do EF)
 │    │    └── 📂 Repositories    (Implementação física do acesso ao banco de dados)
 │    └── 📡 3.2 - SignalR       (Hubs e infraestrutura de comunicação em tempo real)
 │
 └── ⚙️ 4 - Service
      ├── 💼 Service             (Implementação das regras de negócio e fluxos da aplicação)
      └── 🛡️ Validations         (Classes de validação de dados e payloads)