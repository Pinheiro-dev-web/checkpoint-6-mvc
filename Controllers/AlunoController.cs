using Microsoft.AspNetCore.Mvc;

namespace MeuProjetoMvc.Controllers
{
    public class AlunoController : Controller
    {
        // Rota que será acessada via URL: /Aluno/Detalhes?nome=Valor&idade=Valor
        public IActionResult Detalhes(string nome, int idade)
        {
            // Validação simples caso os parâmetros venham vazios na URL
            ViewBag.NomeAluno = string.IsNullOrEmpty(nome) ? "Aluno Não Identificado" : nome;
            ViewBag.IdadeAluno = idade <= 0 ? 0 : idade;

            // Determina se o aluno é maior de idade usando a lógica de C#
            ViewBag.StatusMaioridade = idade >= 18 ? "Maior de Idade" : "Menor de Idade";

            return View();
        }
    }
}
