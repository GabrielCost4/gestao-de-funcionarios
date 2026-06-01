using GestaoFunc.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace GestaoFunc.Controllers
{
    public class FuncionariosController : Controller
    {
        public IActionResult Index()
        {
            //Título em ViewBag
            ViewBag.Titulo = "Gestão de funcionários";

            // Lista de funcionários
            List<Funcionario> funcionarios = new List<Funcionario>();
            funcionarios.Add(new Funcionario { ID = 1, Nome = "Lorena Rodrigues", Cargo = "Coordenadora de equipe", Salario = 12000m, Ativo = true });
            funcionarios.Add(new Funcionario { ID = 2, Nome = "Gabriel Costa Domiciano", Cargo = "Engenheiro de Software", Salario = 10700m, Ativo = true });
            funcionarios.Add(new Funcionario { ID = 3, Nome = "Leticia Lopes", Cargo = "Analista de RH", Salario = 4100m, Ativo = true });
            funcionarios.Add(new Funcionario { ID = 4, Nome = "Rafael Lemos", Cargo = "Desenvolvedor Front-End", Salario = 2300m, Ativo = false });
            funcionarios.Add(new Funcionario { ID = 5, Nome = "Victor Silva", Cargo = "Desenvolvedor Back-End", Salario = 2800m, Ativo = true });
            funcionarios.Add(new Funcionario { ID = 6, Nome = "Raíssa Vitória", Cargo = "Analista comercial", Salario = 3800m, Ativo = true });
            funcionarios.Add(new Funcionario { ID = 7, Nome = "Leonardo Souza", Cargo = "DevOps", Salario = 8000m, Ativo = false });
            funcionarios.Add(new Funcionario { ID = 8, Nome = "Lívia Ferrari", Cargo = "Faxineira", Salario = 1900m, Ativo = false });

            TempData["Mensagem"] = "Bem vindo(a) ao controle de funcionários!";

            return View(funcionarios);


        }

        public IActionResult Ativos()
        {
            List<Funcionario> funcionarios = new List<Funcionario>();
            funcionarios.Add(new Funcionario { ID = 1, Nome = "Lorena Rodrigues", Cargo = "Coordenadora de equipe", Salario = 12000m, Ativo = true });
            funcionarios.Add(new Funcionario { ID = 2, Nome = "Gabriel Costa Domiciano", Cargo = "Engenheiro de Software", Salario = 10700m, Ativo = true });
            funcionarios.Add(new Funcionario { ID = 3, Nome = "Leticia Lopes", Cargo = "Analista de RH", Salario = 4100m, Ativo = true });
            funcionarios.Add(new Funcionario { ID = 4, Nome = "Rafael Lemos", Cargo = "Desenvolvedor Front-End", Salario = 2300m, Ativo = false });
            funcionarios.Add(new Funcionario { ID = 5, Nome = "Victor Silva", Cargo = "Desenvolvedor Back-End", Salario = 2800m, Ativo = true });
            funcionarios.Add(new Funcionario { ID = 6, Nome = "Raíssa Vitória", Cargo = "Analista comercial", Salario = 3800m, Ativo = true });
            funcionarios.Add(new Funcionario { ID = 7, Nome = "Leonardo Souza", Cargo = "DevOps", Salario = 8000m, Ativo = false });
            funcionarios.Add(new Funcionario { ID = 8, Nome = "Lívia Ferrari", Cargo = "Faxineira", Salario = 1900m, Ativo = false });

            //Trazendo apenas os ATIVOS
            var apenasAtivos = funcionarios.Where(funcionario => funcionario.Ativo == true).ToList();

            return View(apenasAtivos);
        }

        public IActionResult MelhoresSalarios()
        {
            List<Funcionario> funcionarios = new List<Funcionario>();
            funcionarios.Add(new Funcionario { ID = 1, Nome = "Lorena Rodrigues", Cargo = "Coordenadora de equipe", Salario = 12000m, Ativo = true });
            funcionarios.Add(new Funcionario { ID = 2, Nome = "Gabriel Costa Domiciano", Cargo = "Engenheiro de Software", Salario = 10700m, Ativo = true });
            funcionarios.Add(new Funcionario { ID = 3, Nome = "Leticia Lopes", Cargo = "Analista de RH", Salario = 4100m, Ativo = true });
            funcionarios.Add(new Funcionario { ID = 4, Nome = "Rafael Lemos", Cargo = "Desenvolvedor Front-End", Salario = 2300m, Ativo = false });
            funcionarios.Add(new Funcionario { ID = 5, Nome = "Victor Silva", Cargo = "Desenvolvedor Back-End", Salario = 2800m, Ativo = true });
            funcionarios.Add(new Funcionario { ID = 6, Nome = "Raíssa Vitória", Cargo = "Analista comercial", Salario = 3800m, Ativo = true });
            funcionarios.Add(new Funcionario { ID = 7, Nome = "Leonardo Souza", Cargo = "DevOps", Salario = 8000m, Ativo = false });
            funcionarios.Add(new Funcionario { ID = 8, Nome = "Lívia Ferrari", Cargo = "Faxineira", Salario = 1900m, Ativo = false });

            var melhoresSalarios = funcionarios.Where(funcionario => funcionario.Salario > 5000).ToList();

            return View(melhoresSalarios);
        }
    }
}
