# 👔 Sistema de Gestão de Funcionários

Projeto desenvolvido em **ASP.NET Core MVC** com o objetivo de praticar conceitos fundamentais da arquitetura MVC, Programação Orientada a Objetos (POO) e consultas utilizando LINQ.

## 📋 Sobre o Projeto

O sistema permite o gerenciamento de funcionários por meio de listagens e filtros, apresentando informações como nome, cargo, salário e status de atividade.

Além disso, cada funcionário recebe uma classificação salarial automática de acordo com sua faixa de remuneração:

- 🟢 Junior — salário inferior a R$ 3.000,00
- 🟡 Pleno — salário entre R$ 3.000,00 e R$ 6.000,00
- 🔵 Senior — salário superior a R$ 6.000,00

## 🚀 Funcionalidades

- Listagem de todos os funcionários
- Exibição apenas dos funcionários ativos
- Filtragem dos funcionários com salários acima de R$ 6.000,00
- Classificação automática de nível salarial
- Navegação entre páginas
- Utilização de ViewBag e TempData
- Interface responsiva com Bootstrap

## 🛠️ Tecnologias Utilizadas

- ASP.NET Core MVC
- C#
- LINQ
- HTML5
- CSS3
- Bootstrap 5
- Bootstrap Icons

## 📁 Estrutura do Projeto

```text
Models/
 └── Funcionario.cs

Controllers/
 └── FuncionariosController.cs

Views/
 ├── Home/
 └── Funcionarios/
     ├── Index.cshtml
     ├── Ativos.cshtml
     └── MelhoresSalarios.cshtml
```

## 📸 Funcionalidades Implementadas

### Gestão de Funcionários
- Visualização completa dos colaboradores cadastrados.
- Exibição do cargo, salário e status de atividade.
- Classificação salarial dinâmica.

### Funcionários Ativos
- Filtragem utilizando LINQ para exibir apenas funcionários ativos.

### Melhores Salários
- Exibição dos colaboradores com salários superiores a R$ 5.000,00.

## 🎯 Objetivo

Este projeto foi desenvolvido para consolidar conhecimentos em:

- Arquitetura MVC
- Programação Orientada a Objetos
- Controllers e Views
- ViewBag e TempData
- Consultas com LINQ
- Desenvolvimento Web com ASP.NET Core

## 👨‍💻 Autor

**Gabriel Costa Domiciano**

LinkedIn: www.linkedin.com/in/gabriel-costa-domiciano-a18a2a325

---
Projeto desenvolvido para fins de estudo e aprimoramento em ASP.NET Core MVC.
