using MongoDB.Bson;
using projeto.Models;
using projeto.Repository;

namespace projeto.Service;

public class SafraService(SafraRepository repository)
{
    private readonly SafraRepository _repository = repository;
    public IEnumerable<Safra> ListAll() => _repository.GetAll();
    public Safra? GetById(string id) => _repository.GetById(id);

    public bool Add(Safra safra)
    {
        Validate(safra);
        return _repository.Create(safra);
    }

    public bool Update(Safra safra)
    {
        Validate(safra);
        ValidateId(safra.Id);
        if (!_repository.ExistsById(safra.Id!)) throw new KeyNotFoundException("Safra não encontrada.");
        return _repository.Update(safra);
    }

    public bool Remove(string id)
    {
        ValidateId(id);
        if (!_repository.ExistsById(id)) throw new KeyNotFoundException("Safra não encontrada.");
        return _repository.Delete(id);
    }

    private static void Validate(Safra s)
    {
        if (s == null) throw new ArgumentNullException(nameof(s));
        if (string.IsNullOrWhiteSpace(s.Nome)) throw new ArgumentException("O nome da safra é obrigatório.");
        if (s.DataInicio == default) throw new ArgumentException("A data de início da safra é obrigatória.");
        if (s.DataFim.HasValue && s.DataFim.Value < s.DataInicio)
            throw new ArgumentException("A data de fim não pode ser anterior à data de início.");
    }
    private static void ValidateId(string? id) { if (string.IsNullOrWhiteSpace(id) || !ObjectId.TryParse(id, out _)) throw new ArgumentException("Identificador da safra inválido."); }
}
