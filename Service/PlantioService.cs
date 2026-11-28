using MongoDB.Bson;
using projeto.Models;
using projeto.Repository;

namespace projeto.Service;

public class PlantioService(
    PlantioRepository repository,
    TalhaoRepository talhaoRepository,
    CulturaRepository culturaRepository)
{
    private readonly PlantioRepository _repository = repository;
    private readonly TalhaoRepository _talhoes = talhaoRepository;
    private readonly CulturaRepository _culturas = culturaRepository;

    public IEnumerable<Plantio> ListAll() => _repository.GetAll();
    public Plantio? GetById(string id) => _repository.GetById(id);

    public bool Add(Plantio plantio)
    {
        Validate(plantio);
        ValidateReferences(plantio);
        return _repository.Create(plantio);
    }

    public bool Update(Plantio plantio)
    {
        Validate(plantio);
        ValidateId(plantio.Id);
        if (!_repository.ExistsById(plantio.Id!)) throw new KeyNotFoundException("Plantio não encontrado.");
        ValidateReferences(plantio);
        return _repository.Update(plantio);
    }

    public bool Remove(string id)
    {
        ValidateId(id);
        if (!_repository.ExistsById(id)) throw new KeyNotFoundException("Plantio não encontrado.");
        if (_repository.HasColheitas(id)) throw new InvalidOperationException("Não é possível excluir o plantio: existem colheitas vinculadas.");
        return _repository.Delete(id);
    }

    private void ValidateReferences(Plantio p)
    {
        if (!ValidId(p.TalhaoId) || !_talhoes.ExistsById(p.TalhaoId!))
            throw new ArgumentException("O talhão informado não existe.");
        if (!ValidId(p.CulturaId) || !_culturas.ExistsById(p.CulturaId!))
            throw new ArgumentException("A cultura informada não existe.");
    }

    private static void Validate(Plantio p)
    {
        if (p == null) throw new ArgumentNullException(nameof(p));
        if (p.DataPlantio == default) throw new ArgumentException("Informe a data do plantio.");
        if (p.DataPlantio > DateTime.Now.AddDays(1)) throw new ArgumentException("A data de plantio não pode ser no futuro distante.");
        if (p.DataPrevistaColheita.HasValue && p.DataPrevistaColheita.Value.Date < p.DataPlantio.Date)
            throw new ArgumentException("A previsão de colheita não pode ser anterior ao plantio.");
        if (p.ProdutividadeEstimada < 0 || p.CustoProducao < 0) throw new ArgumentException("Produtividade e custo não podem ser negativos.");
    }
    private static bool ValidId(string? id) => !string.IsNullOrWhiteSpace(id) && ObjectId.TryParse(id, out _);
    private static void ValidateId(string? id) { if (!ValidId(id)) throw new ArgumentException("Identificador do plantio inválido."); }
}
