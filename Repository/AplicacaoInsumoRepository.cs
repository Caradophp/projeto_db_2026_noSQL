using MongoDB.Bson;
using MongoDB.Driver;
using projeto.Models;

namespace projeto.Repository;

public class AplicacaoInsumoRepository()
{
    private readonly IMongoCollection<AplicacaoInsumo> _collection = new MongoClient(DotNetEnv.Env.GetString("MONGO_CONNECTION_STRING"))
        .GetDatabase("cultiva")
        .GetCollection<AplicacaoInsumo>("aplicacao_insumo");

    public IEnumerable<AplicacaoInsumo> GetAll()
    {
        var aplicacoes = new List<AplicacaoInsumo>();
        aplicacoes.AddRange(_collection.Find(aplicacaoInsumo => true).ToList());
        return aplicacoes;
    }

    public bool Create(AplicacaoInsumo aplicacao)
    {
        aplicacao.Id = ObjectId.GenerateNewId().ToString();
        _collection.InsertOne(aplicacao);
        return true;
    }

    public bool Update(AplicacaoInsumo aplicacao)
    {
        var result = _collection.ReplaceOne(ap => ap.Id == aplicacao.Id, aplicacao);
        return result.MatchedCount > 0;
    }

    public bool Delete(string id)
    {
        var result = _collection.DeleteOne(aplicacaoInsumo => aplicacaoInsumo.Id == id);
        return result.DeletedCount > 0;
    }


    public bool ExistsById(string id)
    {
        return new MongoClient(DotNetEnv.Env.GetString("MONGO_CONNECTION_STRING"))
            .GetDatabase("cultiva")
            .GetCollection<AplicacaoInsumo>("aplicacao_insumo")
            .Find(x => x.Id == id)
            .Limit(1)
            .Any();
    }
}
