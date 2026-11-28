using MongoDB.Bson;
using projeto.Models;
using projeto.Repository;

namespace projeto.Service;

public class ColheitaService(ColheitaRepository repository, PlantioRepository plantioRepository)
{
    private readonly ColheitaRepository _repository = repository;
    private readonly PlantioRepository _plantios = plantioRepository;

    public IEnumerable<Colheita> ListAll() => _repository.GetAll();
    public Colheita? GetById(string id) => _repository.GetById(id);

    public bool Add(Colheita colheita)
    {
        Validate(colheita);
        ValidatePlantio(colheita.PlantioId);
        return _repository.Create(colheita);
    }

    public bool Update(Colheita colheita)
    {
        Validate(colheita);
        ValidateId(colheita.Id);
        if (!_repository.ExistsById(colheita.Id!)) throw new KeyNotFoundException("Colheita não encontrada.");
        ValidatePlantio(colheita.PlantioId);
        return _repository.Update(colheita);
    }

    public bool Remove(string id)
    {
        ValidateId(id);
        if (!_repository.ExistsById(id)) throw new KeyNotFoundException("Colheita não encontrada.");
        return _repository.Delete(id);
    }

    private void ValidatePlantio(string? id)
    {
        if (!ValidId(id) || !_plantios.ExistsById(id!))
            throw new ArgumentException("O plantio informado não existe.");
    }

    private static void Validate(Colheita c)
    {
        if (c == null) throw new ArgumentNullException(nameof(c));
        if (c.DataColheita == default) throw new ArgumentException("Informe a data da colheita.");
        if (c.DataColheita.Date > DateTime.Today) throw new ArgumentException("A data da colheita não pode estar no futuro.");
        if (c.ProducaoTotal < 0) throw new ArgumentException("A produção total não pode ser negativa.");
        if (c.Observacoes?.Length > 500) throw new ArgumentException("As observações devem possuir no máximo 500 caracteres.");
    }
    private static bool ValidId(string? id) => !string.IsNullOrWhiteSpace(id) && ObjectId.TryParse(id, out _);
    private static void ValidateId(string? id) { if (!ValidId(id)) throw new ArgumentException("Identificador da colheita inválido."); }
}
