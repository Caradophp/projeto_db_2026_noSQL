using MongoDB.Bson;
using projeto.Models;
using projeto.Repository;

namespace projeto.Service;

public class InsumoService(InsumoRepository repository)
{
    private readonly InsumoRepository _repository = repository;
    public IEnumerable<Insumo> ListAll() => _repository.GetAll();
    public Insumo? GetById(string id) => _repository.GetById(id);

    public bool Add(Insumo insumo) { Validate(insumo); return _repository.Create(insumo); }

    public bool Update(Insumo insumo)
    {
        Validate(insumo);
        ValidateId(insumo.Id);
        if (!_repository.ExistsById(insumo.Id!)) throw new KeyNotFoundException("Insumo não encontrado.");
        return _repository.Update(insumo);
    }

    public bool Remove(string id)
    {
        ValidateId(id);
        if (!_repository.ExistsById(id)) throw new KeyNotFoundException("Insumo não encontrado.");
        if (_repository.HasAplicacoes(id)) throw new InvalidOperationException("Não é possível excluir o insumo: existem aplicações registradas.");
        return _repository.Delete(id);
    }

    private static void Validate(Insumo i)
    {
        if (i == null) throw new ArgumentNullException(nameof(i));
        if (string.IsNullOrWhiteSpace(i.Nome)) throw new ArgumentException("O nome do insumo é obrigatório.");
        if (string.IsNullOrWhiteSpace(i.UnidadeMedida)) throw new ArgumentException("A unidade de medida é obrigatória.");
        if (i.Estoque < 0) throw new ArgumentException("O estoque não pode ser negativo.");
        if (i.EstoqueMinimo < 0) throw new ArgumentException("O estoque mínimo não pode ser negativo.");
    }
    private static void ValidateId(string? id) { if (string.IsNullOrWhiteSpace(id) || !ObjectId.TryParse(id, out _)) throw new ArgumentException("Identificador do insumo inválido."); }
}
