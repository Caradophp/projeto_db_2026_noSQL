using MongoDB.Bson;
using projeto.Models;
using projeto.Repository;

namespace projeto.Service;

public class AplicacaoInsumoService(
    AplicacaoInsumoRepository repository,
    TalhaoRepository talhaoRepository,
    InsumoRepository insumoRepository)
{
    private readonly AplicacaoInsumoRepository _repository = repository;
    private readonly TalhaoRepository _talhoes = talhaoRepository;
    private readonly InsumoRepository _insumos = insumoRepository;

    public IEnumerable<AplicacaoInsumo> GetAplicacoes() => _repository.GetAll();

    public bool RegistrarAplicacao(AplicacaoInsumo aplicacao)
    {
        Validate(aplicacao);
        ValidateReferences(aplicacao);
        return _repository.Create(aplicacao);
    }

    public bool UpdateAplicacao(AplicacaoInsumo aplicacao)
    {
        Validate(aplicacao);
        ValidateId(aplicacao.Id);
        if (!_repository.ExistsById(aplicacao.Id!)) throw new KeyNotFoundException("Aplicação de insumo não encontrada.");
        ValidateReferences(aplicacao);
        return _repository.Update(aplicacao);
    }

    public bool DeleteAplicacao(string id)
    {
        ValidateId(id);
        if (!_repository.ExistsById(id)) throw new KeyNotFoundException("Aplicação de insumo não encontrada.");
        return _repository.Delete(id);
    }

    private void ValidateReferences(AplicacaoInsumo a)
    {
        if (!ValidId(a.TalhaoId) || !_talhoes.ExistsById(a.TalhaoId!))
            throw new ArgumentException("O talhão informado não existe.");
        if (!ValidId(a.InsumoId) || !_insumos.ExistsById(a.InsumoId!))
            throw new ArgumentException("O insumo informado não existe.");
    }

    private static void Validate(AplicacaoInsumo a)
    {
        if (a == null) throw new ArgumentNullException(nameof(a));
        if (a.Quantidade <= 0) throw new ArgumentException("A quantidade deve ser maior que zero.");
        if (a.DataAplicacao == default) throw new ArgumentException("Informe a data da aplicação.");
        if (a.DataAplicacao.Date > DateTime.Today) throw new ArgumentException("A data da aplicação não pode estar no futuro.");
        if (a.Observacoes?.Length > 500) throw new ArgumentException("As observações devem possuir no máximo 500 caracteres.");
    }
    private static bool ValidId(string? id) => !string.IsNullOrWhiteSpace(id) && ObjectId.TryParse(id, out _);
    private static void ValidateId(string? id) { if (!ValidId(id)) throw new ArgumentException("Identificador da aplicação inválido."); }
}
