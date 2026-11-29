using projeto.Models;
using projeto.Repository;

namespace projeto.Service;

public sealed class ReportsService(ReportsRepository repository)
{
    private readonly ReportsRepository _repository = repository;

    public ReportsFilterOptions GetOptions(string userId, string userName)
    {
        var data = _repository.GetForUser(userId);
        var cultures = data.Culturas.ToDictionary(x => x.Id!, x => x.Nome);
        return new ReportsFilterOptions
        {
            NomeUsuario = userName,
            Propriedades = data.Propriedades
                .Where(x => !string.IsNullOrWhiteSpace(x.Id))
                .OrderBy(x => x.Nome)
                .Select(x => new ReportOption { Id = x.Id!, Nome = x.Nome })
                .ToList(),
            Talhoes = data.Talhoes
                .Where(x => !string.IsNullOrWhiteSpace(x.Id))
                .OrderBy(x => x.Nome)
                .Select(x => new ReportOption
                {
                    Id = x.Id!,
                    Nome = x.Nome,
                    PropriedadeId = x.PropriedadeId
                })
                .ToList(),
            Culturas = cultures
                .OrderBy(x => x.Value)
                .Select(x => new ReportOption { Id = x.Key, Nome = x.Value })
                .ToList()
        };
    }

    public List<PropertyReportRow> GetProperties(string userId, string userName, ReportQuery query)
    {
        var data = _repository.GetForUser(userId);
        var talhoesByProperty = data.Talhoes
            .GroupBy(x => x.PropriedadeId ?? string.Empty)
            .ToDictionary(x => x.Key, x => x.ToList());

        return data.Propriedades
            .Where(x => Matches(query.PropriedadeId, x.Id))
            .OrderBy(x => x.Nome)
            .Select(property =>
            {
                var talhoes = property.Id != null && talhoesByProperty.TryGetValue(property.Id, out var propertyTalhoes)
                    ? propertyTalhoes
                    : [];
                if (!string.IsNullOrWhiteSpace(query.TalhaoId))
                    talhoes = talhoes.Where(x => x.Id == query.TalhaoId).ToList();
                var occupied = talhoes.Sum(x => x.Area);
                return new PropertyReportRow
                {
                    Produtor = userName,
                    Propriedade = property.Nome,
                    AreaTotal = property.AreaTotal,
                    QuantidadeTalhoes = talhoes.Count,
                    AreaOcupada = occupied,
                    AreaNaoOcupada = property.AreaTotal - occupied,
                    PercentualUtilizacao = property.AreaTotal > 0
                        ? Math.Round(occupied / property.AreaTotal * 100, 2)
                        : 0
                };
            })
            .ToList();
    }

    public List<PlantingReportRow> GetPlantings(string userId, ReportQuery query)
    {
        var data = _repository.GetForUser(userId);
        var properties = data.Propriedades.ToDictionary(x => x.Id!, x => x.Nome);
        var fields = data.Talhoes.ToDictionary(x => x.Id!, x => x);
        var cultures = data.Culturas.ToDictionary(x => x.Id!, x => x.Nome);

        return data.Plantios
            .Where(x => InDateRange(x.DataPlantio, query))
            .Where(x => Matches(query.TalhaoId, x.TalhaoId))
            .Where(x => Matches(query.CulturaId, x.CulturaId))
            .Where(x => x.TalhaoId != null && fields.ContainsKey(x.TalhaoId))
            .Where(x => query.PropriedadeId == null ||
                fields[x.TalhaoId!].PropriedadeId == query.PropriedadeId)
            .OrderByDescending(x => x.DataPlantio)
            .Select(x =>
            {
                var field = fields[x.TalhaoId!];
                return new PlantingReportRow
                {
                    Propriedade = properties.GetValueOrDefault(field.PropriedadeId ?? string.Empty, "—"),
                    Talhao = field.Nome,
                    Cultura = cultures.GetValueOrDefault(x.CulturaId ?? string.Empty, "—"),
                    DataPlantio = x.DataPlantio,
                    DataPrevistaColheita = x.DataPrevistaColheita,
                    ProdutividadeEstimada = x.ProdutividadeEstimada,
                    CustoProducao = x.CustoProducao,
                    Status = x.Status
                };
            })
            .ToList();
    }

    public HarvestReport GetHarvests(string userId, ReportQuery query)
    {
        var data = _repository.GetForUser(userId);
        var properties = data.Propriedades.ToDictionary(x => x.Id!, x => x.Nome);
        var fields = data.Talhoes.ToDictionary(x => x.Id!, x => x);
        var plantings = data.Plantios.ToDictionary(x => x.Id!, x => x);
        var cultures = data.Culturas.ToDictionary(x => x.Id!, x => x.Nome);

        var rows = data.Colheitas
            .Where(x => InDateRange(x.DataColheita, query))
            .Where(x => x.PlantioId != null && plantings.ContainsKey(x.PlantioId))
            .Select(x => (Harvest: x, Planting: plantings[x.PlantioId!]))
            .Where(x => x.Planting.TalhaoId != null && fields.ContainsKey(x.Planting.TalhaoId))
            .Where(x => Matches(query.CulturaId, x.Planting.CulturaId))
            .Where(x => Matches(query.TalhaoId, x.Planting.TalhaoId))
            .Where(x => query.PropriedadeId == null ||
                fields[x.Planting.TalhaoId!].PropriedadeId == query.PropriedadeId)
            .Select(x =>
            {
                var field = fields[x.Planting.TalhaoId!];
                return new HarvestReportRow
                {
                    Cultura = cultures.GetValueOrDefault(x.Planting.CulturaId ?? string.Empty, "—"),
                    Propriedade = properties.GetValueOrDefault(field.PropriedadeId ?? string.Empty, "—"),
                    Talhao = field.Nome,
                    DataColheita = x.Harvest.DataColheita,
                    ProducaoTotal = x.Harvest.ProducaoTotal,
                    ProdutividadeEstimada = x.Planting.ProdutividadeEstimada
                };
            })
            .OrderByDescending(x => x.DataColheita)
            .ToList();

        return new HarvestReport
        {
            Colheitas = rows,
            PorCultura = rows.GroupBy(x => x.Cultura)
                .Select(x => new ReportTotal { Nome = x.Key, Quantidade = x.Sum(y => y.ProducaoTotal) })
                .OrderByDescending(x => x.Quantidade)
                .ToList(),
            PorPeriodo = rows.GroupBy(x => GetPeriod(x.DataColheita, query.Periodo))
                .Select(x => new ReportTotal { Nome = x.Key, Quantidade = x.Sum(y => y.ProducaoTotal) })
                .OrderBy(x => x.Nome)
                .ToList()
        };
    }

    public InputReport GetInputs(string userId, ReportQuery query)
    {
        var data = _repository.GetForUser(userId, includeAllInputs: true);
        var properties = data.Propriedades.ToDictionary(x => x.Id!, x => x.Nome);
        var fields = data.Talhoes.ToDictionary(x => x.Id!, x => x);
        var inputs = data.Insumos.ToDictionary(x => x.Id!, x => x);

        var applications = data.Aplicacoes
            .Where(x => InDateRange(x.DataAplicacao, query))
            .Where(x => x.TalhaoId != null && fields.ContainsKey(x.TalhaoId))
            .Where(x => Matches(query.TalhaoId, x.TalhaoId))
            .Where(x => query.PropriedadeId == null ||
                fields[x.TalhaoId!].PropriedadeId == query.PropriedadeId)
            .Where(x => x.InsumoId != null && inputs.ContainsKey(x.InsumoId))
            .Select(x => (Application: x, Input: inputs[x.InsumoId!], Field: fields[x.TalhaoId!]))
            .ToList();
        var appliedInputIds = applications
            .Select(x => x.Input.Id)
            .Where(x => x != null)
            .ToHashSet();

        var rows = applications
            .Select(x => new InputReportRow
            {
                InsumoId = x.Input.Id,
                Insumo = x.Input.Nome,
                Tipo = x.Input.Tipo ?? "—",
                UnidadeMedida = x.Input.UnidadeMedida,
                Estoque = x.Input.Estoque,
                EstoqueMinimo = x.Input.EstoqueMinimo,
                EstoqueBaixo = x.Input.Estoque <= x.Input.EstoqueMinimo,
                QuantidadeAplicada = x.Application.Quantidade,
                DataAplicacao = x.Application.DataAplicacao,
                Propriedade = properties.GetValueOrDefault(x.Field.PropriedadeId ?? string.Empty, "—"),
                Talhao = x.Field.Nome
            })
            .ToList();

        foreach (var input in data.Insumos)
        {
            if (input.Id != null && appliedInputIds.Contains(input.Id))
                continue;

            rows.Add(new InputReportRow
            {
                InsumoId = input.Id,
                Insumo = input.Nome,
                Tipo = input.Tipo ?? "—",
                UnidadeMedida = input.UnidadeMedida,
                Estoque = input.Estoque,
                EstoqueMinimo = input.EstoqueMinimo,
                EstoqueBaixo = input.Estoque <= input.EstoqueMinimo
            });
        }

        return new InputReport
        {
            Aplicacoes = rows.OrderBy(x => x.Insumo).ThenByDescending(x => x.DataAplicacao).ToList(),
            PorInsumo = applications.GroupBy(x => x.Input.Nome)
                .Select(x => new ReportTotal
                {
                    Nome = x.Key,
                    Quantidade = x.Sum(y => y.Application.Quantidade)
                })
                .OrderByDescending(x => x.Quantidade)
                .ToList()
        };
    }

    public CostReport GetCosts(string userId, ReportQuery query)
    {
        var data = _repository.GetForUser(userId);
        var properties = data.Propriedades.ToDictionary(x => x.Id!, x => x.Nome);
        var fields = data.Talhoes.ToDictionary(x => x.Id!, x => x);
        var cultures = data.Culturas.ToDictionary(x => x.Id!, x => x.Nome);
        var harvestsByPlanting = data.Colheitas
            .Where(x => x.PlantioId != null)
            .GroupBy(x => x.PlantioId!)
            .ToDictionary(x => x.Key, x => x.Sum(y => y.ProducaoTotal));

        var rows = data.Plantios
            .Where(x => InDateRange(x.DataPlantio, query))
            .Where(x => Matches(query.TalhaoId, x.TalhaoId))
            .Where(x => Matches(query.CulturaId, x.CulturaId))
            .Where(x => x.TalhaoId != null && fields.ContainsKey(x.TalhaoId))
            .Where(x => query.PropriedadeId == null ||
                fields[x.TalhaoId!].PropriedadeId == query.PropriedadeId)
            .Select(x =>
            {
                var field = fields[x.TalhaoId!];
                return new CostReportRow
                {
                    Propriedade = properties.GetValueOrDefault(field.PropriedadeId ?? string.Empty, "—"),
                    Talhao = field.Nome,
                    Cultura = cultures.GetValueOrDefault(x.CulturaId ?? string.Empty, "—"),
                    DataPlantio = x.DataPlantio,
                    CustoEstimado = x.CustoProducao,
                    ProducaoTotal = harvestsByPlanting.GetValueOrDefault(x.Id ?? string.Empty),
                    CustoEstimadoPorUnidade = null
                };
            })
            .OrderByDescending(x => x.DataPlantio)
            .ToList();

        return new CostReport
        {
            Plantios = rows,
            PorCulturaEPeriodo = rows
                .GroupBy(x => $"{x.Cultura} · {GetPeriod(x.DataPlantio, query.Periodo)}")
                .Select(x => new ReportTotal
                {
                    Nome = x.Key,
                    Quantidade = x.Sum(y => y.CustoEstimado ?? 0)
                })
                .OrderByDescending(x => x.Quantidade)
                .ToList()
        };
    }

    private static bool Matches(string? filter, string? value) =>
        string.IsNullOrWhiteSpace(filter) || filter == value;

    private static bool InDateRange(DateTime date, ReportQuery query) =>
        (!query.Inicio.HasValue || date.Date >= query.Inicio.Value.Date) &&
        (!query.Fim.HasValue || date.Date <= query.Fim.Value.Date);

    private static string GetPeriod(DateTime date, string? period) =>
        string.Equals(period, "anual", StringComparison.OrdinalIgnoreCase)
            ? date.ToString("yyyy")
            : date.ToString("yyyy-MM");
}
