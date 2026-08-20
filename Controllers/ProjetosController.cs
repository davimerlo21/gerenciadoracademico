using GerenciadorAcademico.Services;
using GerenciadorAcademico.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GerenciadorAcademico.Controllers;

public class ProjetosController : Controller
{
    private readonly IProjetoService _projetoService;

    public ProjetosController(IProjetoService projetoService)
    {
        _projetoService = projetoService;
    }

    // LISTAR
    [HttpGet]
    public IActionResult Index(string? pesquisa, string? ordenarPor)
    {
        var projetos = _projetoService.PesquisarPorTitulo(pesquisa);
        projetos = _projetoService.Ordenar(projetos, ordenarPor);

        var model = new ProjetosIndexViewModel
        {
            projetos = projetos,
            textopesquisa = pesquisa,
            quantidadetotal = projetos.Count,
            ordenarPor = ordenarPor
        };

        return View(model);
    }

    // DETALHES
    [HttpGet]
    public IActionResult Detalhes(int id)
    {
        var projeto = _projetoService.ObterPorId(id);

        if (projeto is null)
            return NotFound();

        return View(projeto);
    }

    // ABRIR TELA DE CADASTRO
    [HttpGet]
    public IActionResult Cadastrar()
    {
        return View();
    }

    // SALVAR CADASTRO
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Cadastrar(NovoProjetoViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        _projetoService.Adicionar(model);

        TempData["Mensagem"] = "Projeto cadastrado com sucesso!";

        return RedirectToAction(nameof(Index));
    }

    // ABRIR TELA DE EDIÇÃO
    [HttpGet]
    public IActionResult Editar(int id)
    {
        var projeto = _projetoService.ObterPorId(id);

        if (projeto is null)
            return NotFound();

        var model = new EditarProjetoViewModel
        {
            Id = projeto.Id,
            Titulo = projeto.Titulo,
            Descricao = projeto.Descricao,
            CargaHoraria = projeto.CargaHoraria
        };

        return View(model);
    }

    // SALVAR EDIÇÃO
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Editar(EditarProjetoViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var atualizado = _projetoService.Atualizar(model);

        if (!atualizado)
            return NotFound();

        TempData["Mensagem"] = "Projeto atualizado com sucesso!";

        return RedirectToAction(nameof(Index));
    }

    // ABRIR TELA DE CONFIRMAÇÃO DE EXCLUSÃO
    [HttpGet]
    public IActionResult Excluir(int id)
    {
        var projeto = _projetoService.ObterPorId(id);

        if (projeto is null)
            return NotFound();

        return View(projeto);
    }

    // CONFIRMAR EXCLUSÃO
    [HttpPost]
    [ActionName("Excluir")]
    [ValidateAntiForgeryToken]
    public IActionResult ConfirmarExclusao(int id)
    {
        var removido = _projetoService.Remover(id);

        if (!removido)
            return NotFound();

        TempData["Mensagem"] = "Projeto excluído com sucesso!";

        return RedirectToAction(nameof(Index));
    }
}
