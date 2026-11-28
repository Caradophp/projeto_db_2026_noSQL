using MongoDB.Bson;
using projeto.Models;
using projeto.Repository;

namespace projeto.Service;

public class PropriedadeService(
    PropriedadeRepository propriedadeRepository,
    UserRepository userRepository)
{
    private readonly PropriedadeRepository _repository = propriedadeRepository;
    private readonly UserRepository _users = userRepository;

    public IEnumerable<Propriedade> ListAll() => _repository.GetAll();
    public Propriedade? GetById(string id) => _repository.GetById(id);

    public bool Add(Propriedade prop)
    {
        Validate(prop);
        if (string.IsNullOrWhiteSpace(prop.UserId) ||
            !ObjectId.TryParse(prop.UserId, out _) ||
            !_users.ExistsById(prop.UserId))
            throw new ArgumentException("O usuário informado não existe.");
        return _repository.Create(prop);
    }

    public bool Update(Propriedade prop)
    {
        Validate(prop);
        ValidateId(prop.Id);
        if (!_repository.ExistsById(prop.Id!))
            throw new KeyNotFoundException("Propriedade não encontrada.");
        if (string.IsNullOrWhiteSpace(prop.UserId) ||
            !ObjectId.TryParse(prop.UserId, out _) ||
            !_users.ExistsById(prop.UserId))
            throw new ArgumentException("O usuário informado não existe.");
        return _repository.Update(prop);
    }

    public bool Remove(string id)
    {
        ValidateId(id);
        if (!_repository.ExistsById(id))
            throw new KeyNotFoundException("Propriedade não encontrada.");
        if (_repository.HasTalhoes(id))
            throw new InvalidOperationException("Não é possível excluir a propriedade: existem talhões vinculados a ela.");
        return _repository.Delete(id);
    }

    private static void Validate(Propriedade prop)
    {
        if (prop == null) throw new ArgumentNullException(nameof(prop));
        if (string.IsNullOrWhiteSpace(prop.Nome)) throw new ArgumentException("O nome da propriedade é obrigatório.");
        if (prop.AreaTotal <= 0) throw new ArgumentException("A área total da propriedade deve ser maior que zero.");
    }

    private static void ValidateId(string? id)
    {
        if (string.IsNullOrWhiteSpace(id) || !ObjectId.TryParse(id, out _))
            throw new ArgumentException("Identificador da propriedade inválido.");
    }
}
