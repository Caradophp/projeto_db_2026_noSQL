using projeto.Models;
using MongoDB.Driver;
using MongoDB.Bson;

namespace projeto.Repository;

public class TalhaoRepository()
{
    private readonly IMongoCollection<Talhao> _collection = new MongoClient(DotNetEnv.Env.GetString("MONGO_CONNECTION_STRING"))
        .GetDatabase("cultiva")
        .GetCollection<Talhao>("talhoes");

    public IEnumerable<Talhao> GetAll()
    {
        var lista = new List<Talhao>();
        lista.AddRange(_collection.Find(talhao => true).ToList());
        return lista;
    }

    public Talhao? GetById(string id)
    {
        return _collection.Find(talhao => talhao.Id == id).FirstOrDefault();
    }

    public bool Create(Talhao talhao)
    {
        talhao.Id = ObjectId.GenerateNewId().ToString();
        _collection.InsertOne(talhao);
        return true;
    }

    public bool Update(Talhao talhao)
    {
        var result = _collection.ReplaceOne(t => t.Id == talhao.Id, talhao);
        return result.MatchedCount > 0;
    }

    public bool Delete(string id)
    {
       var result = _collection.DeleteOne(talhao => talhao.Id == id);
        return result.DeletedCount > 0;
    }


    public bool ExistsById(string id)
    {
        return new MongoClient(DotNetEnv.Env.GetString("MONGO_CONNECTION_STRING"))
            .GetDatabase("cultiva")
            .GetCollection<Talhao>("talhoes")
            .Find(x => x.Id == id)
            .Limit(1)
            .Any();
    }

    public bool HasPlantios(string talhaoId)
    {
        return new MongoClient(DotNetEnv.Env.GetString("MONGO_CONNECTION_STRING"))
            .GetDatabase("cultiva")
            .GetCollection<Plantio>("plantios")
            .Find(x => x.TalhaoId == talhaoId)
            .Limit(1)
            .Any();
    }

    public bool HasAplicacoes(string talhaoId)
    {
        return new MongoClient(DotNetEnv.Env.GetString("MONGO_CONNECTION_STRING"))
            .GetDatabase("cultiva")
            .GetCollection<AplicacaoInsumo>("aplicacao_insumo")
            .Find(x => x.TalhaoId == talhaoId)
            .Limit(1)
            .Any();
    }
}
