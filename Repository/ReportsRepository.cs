using MongoDB.Driver;
using projeto.Models;

namespace projeto.Repository;

public sealed class ReportsRepository
{
    private readonly IMongoCollection<Propriedade> _propriedades;
    private readonly IMongoCollection<Talhao> _talhoes;
    private readonly IMongoCollection<Plantio> _plantios;
    private readonly IMongoCollection<Colheita> _colheitas;
    private readonly IMongoCollection<Cultura> _culturas;
    private readonly IMongoCollection<Insumo> _insumos;
    private readonly IMongoCollection<AplicacaoInsumo> _aplicacoes;

    public ReportsRepository()
    {
        var database = new MongoClient(DotNetEnv.Env.GetString("MONGO_CONNECTION_STRING"))
            .GetDatabase("cultiva");
        _propriedades = database.GetCollection<Propriedade>("propriedades");
        _talhoes = database.GetCollection<Talhao>("talhoes");
        _plantios = database.GetCollection<Plantio>("plantios");
        _colheitas = database.GetCollection<Colheita>("colheitas");
        _culturas = database.GetCollection<Cultura>("culturas");
        _insumos = database.GetCollection<Insumo>("insumos");
        _aplicacoes = database.GetCollection<AplicacaoInsumo>("aplicacao_insumo");
    }

    public ReportsSnapshot GetForUser(string userId, bool includeAllInputs = false)
    {
        var propriedades = _propriedades.Find(x => x.UserId == userId).ToList();
        var propriedadeIds = propriedades
            .Where(x => !string.IsNullOrWhiteSpace(x.Id))
            .Select(x => x.Id!)
            .ToList();

        var talhoes = propriedadeIds.Count == 0
            ? []
            : _talhoes.Find(x => x.PropriedadeId != null && propriedadeIds.Contains(x.PropriedadeId)).ToList();
        var talhaoIds = talhoes
            .Where(x => !string.IsNullOrWhiteSpace(x.Id))
            .Select(x => x.Id!)
            .ToList();

        var plantios = talhaoIds.Count == 0
            ? []
            : _plantios.Find(x => x.TalhaoId != null && talhaoIds.Contains(x.TalhaoId)).ToList();
        var plantioIds = plantios
            .Where(x => !string.IsNullOrWhiteSpace(x.Id))
            .Select(x => x.Id!)
            .ToList();
        var culturaIds = plantios
            .Where(x => !string.IsNullOrWhiteSpace(x.CulturaId))
            .Select(x => x.CulturaId!)
            .Distinct()
            .ToList();

        var colheitas = plantioIds.Count == 0
            ? []
            : _colheitas.Find(x => x.PlantioId != null && plantioIds.Contains(x.PlantioId)).ToList();
        var aplicacoes = talhaoIds.Count == 0
            ? []
            : _aplicacoes.Find(x => x.TalhaoId != null && talhaoIds.Contains(x.TalhaoId)).ToList();
        return new ReportsSnapshot
        {
            Propriedades = propriedades,
            Talhoes = talhoes,
            Plantios = plantios,
            Colheitas = colheitas,
            Culturas = culturaIds.Count == 0
                ? []
                : _culturas.Find(x => x.Id != null && culturaIds.Contains(x.Id)).ToList(),
            Insumos = includeAllInputs ? _insumos.Find(_ => true).ToList() : [],
            Aplicacoes = aplicacoes
        };
    }
}
