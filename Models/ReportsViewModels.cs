namespace projeto.Models;

public sealed class ReportQuery
{
    public string? PropriedadeId { get; set; }
    public string? CulturaId { get; set; }
    public string? TalhaoId { get; set; }
    public DateTime? Inicio { get; set; }
    public DateTime? Fim { get; set; }
    public string Periodo { get; set; } = "mensal";
}

public sealed class ReportOption
{
    public string Id { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string? PropriedadeId { get; set; }
}

public sealed class ReportsFilterOptions
{
    public string NomeUsuario { get; set; } = string.Empty;
    public List<ReportOption> Propriedades { get; set; } = [];
    public List<ReportOption> Talhoes { get; set; } = [];
    public List<ReportOption> Culturas { get; set; } = [];
}

public sealed class ReportsSnapshot
{
    public List<Propriedade> Propriedades { get; set; } = [];
    public List<Talhao> Talhoes { get; set; } = [];
    public List<Plantio> Plantios { get; set; } = [];
    public List<Colheita> Colheitas { get; set; } = [];
    public List<Cultura> Culturas { get; set; } = [];
    public List<Insumo> Insumos { get; set; } = [];
    public List<AplicacaoInsumo> Aplicacoes { get; set; } = [];
}

public sealed class PropertyReportRow
{
    public string Produtor { get; set; } = string.Empty;
    public string Propriedade { get; set; } = string.Empty;
    public decimal AreaTotal { get; set; }
    public int QuantidadeTalhoes { get; set; }
    public decimal AreaOcupada { get; set; }
    public decimal AreaNaoOcupada { get; set; }
    public decimal PercentualUtilizacao { get; set; }
}

public sealed class PlantingReportRow
{
    public string Propriedade { get; set; } = string.Empty;
    public string Talhao { get; set; } = string.Empty;
    public string Cultura { get; set; } = string.Empty;
    public DateTime DataPlantio { get; set; }
    public DateTime? DataPrevistaColheita { get; set; }
    public decimal? ProdutividadeEstimada { get; set; }
    public decimal? CustoProducao { get; set; }
    public string Status { get; set; } = string.Empty;
}

public sealed class HarvestReportRow
{
    public string Cultura { get; set; } = string.Empty;
    public string Propriedade { get; set; } = string.Empty;
    public string Talhao { get; set; } = string.Empty;
    public DateTime DataColheita { get; set; }
    public decimal ProducaoTotal { get; set; }
    public decimal? ProdutividadeEstimada { get; set; }
}

public sealed class ReportTotal
{
    public string Nome { get; set; } = string.Empty;
    public decimal Quantidade { get; set; }
}

public sealed class HarvestReport
{
    public List<HarvestReportRow> Colheitas { get; set; } = [];
    public List<ReportTotal> PorCultura { get; set; } = [];
    public List<ReportTotal> PorPeriodo { get; set; } = [];
}

public sealed class InputReportRow
{
    public string? InsumoId { get; set; }
    public string Insumo { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public string UnidadeMedida { get; set; } = string.Empty;
    public decimal Estoque { get; set; }
    public decimal EstoqueMinimo { get; set; }
    public bool EstoqueBaixo { get; set; }
    public decimal QuantidadeAplicada { get; set; }
    public DateTime? DataAplicacao { get; set; }
    public string? Propriedade { get; set; }
    public string? Talhao { get; set; }
}

public sealed class InputReport
{
    public List<InputReportRow> Aplicacoes { get; set; } = [];
    public List<ReportTotal> PorInsumo { get; set; } = [];
}

public sealed class CostReportRow
{
    public string Propriedade { get; set; } = string.Empty;
    public string Talhao { get; set; } = string.Empty;
    public string Cultura { get; set; } = string.Empty;
    public DateTime DataPlantio { get; set; }
    public decimal? CustoEstimado { get; set; }
    public decimal ProducaoTotal { get; set; }
    public decimal? CustoEstimadoPorUnidade { get; set; }
}

public sealed class CostReport
{
    public List<CostReportRow> Plantios { get; set; } = [];
    public List<ReportTotal> PorCulturaEPeriodo { get; set; } = [];
}
