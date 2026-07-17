# BancoSandbox

## Sobre o projeto

O **BancoSandbox** é um projeto de estudo desenvolvido durante o roadmap de C#/.NET com o objetivo de consolidar os principais conceitos da linguagem antes do início do desenvolvimento com ASP.NET Core e EF Core.

Nesta primeira versão, o projeto funciona inteiramente em memória e aplica conceitos fundamentais de orientação a objetos, generics, LINQ e boas práticas de modelagem.

---

## Objetivos da Semana 1

* Praticar modelagem de entidades.
* Entender a diferença entre tipos de valor e referência.
* Utilizar `required`, `init` e Nullable Reference Types.
* Implementar um repositório genérico.
* Aplicar o padrão `Result<T>`.
* Utilizar LINQ para consultas.
* Separar responsabilidades entre Models, Services e Core.

---

## Estrutura do projeto

```text
BancoSandbox
│
├── Core
│   ├── IIdentificavel.cs
│   ├── Repositorio.cs
│   └── Result.cs
│
├── Models
│   ├── Cliente.cs
│   ├── ContaBancaria.cs
│   └── Dinheiro.cs
│
├── Services
│   └── BancoService.cs
│
├── Program.cs
│
└── README.md
```

---

## Funcionalidades implementadas

### Clientes

* Cadastro
* Busca por Id
* Listagem
* Remoção
* Validação de CPF duplicado
* Validação de idade mínima

### Contas

* Depósito
* Saque
* Transferência (em desenvolvimento)

---

## Conceitos utilizados

* Classes
* `readonly record struct`
* Encapsulamento
* `required`
* `init`
* Nullable Reference Types
* Generics
* Constraints (`where`)
* LINQ
* Result Pattern
* Repositório Genérico
* Separação de responsabilidades

---

## Tecnologias

* .NET 8
* C# 12
* LINQ
* Git

---

## Próximas melhorias

* Concluir operações de transferência.
* Histórico de transações.
* Extrato utilizando `yield return`.
* Persistência com Entity Framework Core.
* API REST com ASP.NET Core.
* Testes unitários.
* Injeção de dependência.

---

## Como executar

Clone o repositório:

```bash
git clone <url-do-repositorio>
```

Acesse a pasta:

```bash
cd BancoSandbox
```

Execute:

```bash
dotnet run
```

---

## Objetivo educacional

Este projeto faz parte de uma série de estudos em C#/.NET. A ideia é evoluí-lo gradualmente conforme novos conceitos forem sendo aprendidos, mantendo cada versão compatível com o conhecimento adquirido até aquele momento.

---

## Licença

Projeto desenvolvido exclusivamente para fins de estudo.
