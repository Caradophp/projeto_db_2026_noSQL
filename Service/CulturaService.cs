using MongoDB.Bson;
using projeto.Models;
using projeto.Repository;

namespace projeto.Service;

public class CulturaService(CulturaRepository repository)
{
    private readonly CulturaRepository _repository = repository;
    public IEnumerable<Cultura> ListAll() => _repository.GetAll();
    public Cultura? GetById(string id) => _repository.GetById(id);

    public bool Add(Cultura cultura)
    {
        Validate(cultura);
        return _repository.Create(cultura);
    }

    public bool Update(Cultura cultura)
    {
        Validate(cultura);
        ValidateId(cultura.Id);
        if (!_repository.ExistsById(cultura.Id!)) throw new KeyNotFoundException("Cultura não encontrada.");
        return _repository.Update(cultura);
    }

    public bool Remove(string id)
    {
        ValidateId(id);
        if (!_repository.ExistsById(id)) throw new KeyNotFoundException("Cultura não encontrada.");
        if (_repository.HasPlantios(id)) throw new InvalidOperationException("Não é possível excluir a cultura: existem plantios vinculados.");
        return _repository.Delete(id);
    }

    private static void Validate(Cultura c)
    {
        if (c == null) throw new ArgumentNullException(nameof(c));
        if (string.IsNullOrWhiteSpace(c.Nome)) throw new ArgumentException("O nome da cultura é obrigatório.");
    }
    private static void ValidateId(string? id) { if (string.IsNullOrWhiteSpace(id) || !ObjectId.TryParse(id, out _)) throw new ArgumentException("Identificador da cultura inválido."); }
}
