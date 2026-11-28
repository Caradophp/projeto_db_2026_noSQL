using MongoDB.Bson;
using projeto.Models;
using projeto.Repository;

namespace projeto.Service;

public class TalhaoService(TalhaoRepository repository, PropriedadeRepository propriedadeRepository)
{
    private readonly TalhaoRepository _repository = repository;
    private readonly PropriedadeRepository _propriedades = propriedadeRepository;

    public IEnumerable<Talhao> ListAll() => _repository.GetAll();
    public Talhao? GetById(string id) => _repository.GetById(id);

    public bool Add(Talhao talhao)
    {
        Validate(talhao);
        if (!ValidReference(talhao.PropriedadeId) || !_propriedades.ExistsById(talhao.PropriedadeId!))
            throw new ArgumentException("A propriedade informada não existe.");
        return _repository.Create(talhao);
    }

    public bool Update(Talhao talhao)
    {
        Validate(talhao);
        ValidateId(talhao.Id);
        if (!_repository.ExistsById(talhao.Id!)) throw new KeyNotFoundException("Talhão não encontrado.");
        if (!ValidReference(talhao.PropriedadeId) || !_propriedades.ExistsById(talhao.PropriedadeId!))
            throw new ArgumentException("A propriedade informada não existe.");
        return _repository.Update(talhao);
    }

    public bool Remove(string id)
    {
        ValidateId(id);
        if (!_repository.ExistsById(id)) throw new KeyNotFoundException("Talhão não encontrado.");
        if (_repository.HasPlantios(id)) throw new InvalidOperationException("Não é possível excluir o talhão: existem plantios vinculados.");
        if (_repository.HasAplicacoes(id)) throw new InvalidOperationException("Não é possível excluir o talhão: existem aplicações de insumos vinculadas.");
        return _repository.Delete(id);
    }

    private static void Validate(Talhao t)
    {
        if (t == null) throw new ArgumentNullException(nameof(t));
        if (string.IsNullOrWhiteSpace(t.Nome)) throw new ArgumentException("O nome do talhão é obrigatório.");
        if (t.Area <= 0) throw new ArgumentException("A área do talhão deve ser maior que zero.");
    }
    private static bool ValidReference(string? id) => !string.IsNullOrWhiteSpace(id) && ObjectId.TryParse(id, out _);
    private static void ValidateId(string? id) { if (!ValidReference(id)) throw new ArgumentException("Identificador do talhão inválido."); }
}
