using GerenciadorAcademico.Models;
using GerenciadorAcademico.ViewModels;

namespace GerenciadorAcademico.Services;

public class ProjetoService : IProjetoService
{
    private readonly List<Projeto> _projetos = new();

    private int _proximoId = 1;

    public List<Projeto> Listar()
    {
        return _projetos;
    }

    public Projeto? ObterPorId(int id)
    {
        return _projetos.FirstOrDefault(projeto => projeto.Id == id);
    }

    public void Adicionar(NovoProjetoViewModel model)
    {
        var novoProjeto = new Projeto
        {
            Id = _proximoId++,
            Titulo = model.Titulo,
            Descricao = model.Descricao,
            CargaHoraria = model.CargaHoraria
        };

        _projetos.Add(novoProjeto);
    }

    public bool Atualizar(EditarProjetoViewModel model)
    {
        var projeto = ObterPorId(model.Id);

        if (projeto is null)
            return false;

        projeto.Titulo = model.Titulo;
        projeto.Descricao = model.Descricao;
        projeto.CargaHoraria = model.CargaHoraria;

        return true;
    }

    public bool Remover(int id)
    {
        var projeto = ObterPorId(id);

        if (projeto is null)
            return false;

        _projetos.Remove(projeto);

        return true;
    }
}