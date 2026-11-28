using projeto.Models;
using MongoDB.Driver;
using MongoDB.Bson;

namespace projeto.Repository;

public class InsumoRepository()
{
    private readonly IMongoCollection<Insumo> _collection = new MongoClient(DotNetEnv.Env.GetString("MONGO_CONNECTION_STRING"))
        .GetDatabase("cultiva")
        .GetCollection<Insumo>("insumos");

    public IEnumerable<Insumo> GetAll()
    {
        var insumos = new List<Insumo>();
        insumos.AddRange(_collection.Find(insumo => true).ToList());
        return insumos;
    }

    public Insumo? GetById(string id)
    {
        return _collection.Find(insumo => insumo.Id == id).FirstOrDefault();
    }

    public bool Create(Insumo insumo)
    {
        insumo.Id = ObjectId.GenerateNewId().ToString();
        _collection.InsertOne(insumo);
        return true;
    }

    public bool Update(Insumo insumo)
    {

        var result = _collection.ReplaceOne(i => i.Id == insumo.Id, insumo);
        return result.MatchedCount > 0;
    }

    public bool Delete(string id)
    {
        var result = _collection.DeleteOne(insumo => insumo.Id == id);
        return result.DeletedCount > 0;
    }


    public bool ExistsById(string id)
    {
        return new MongoClient(DotNetEnv.Env.GetString("MONGO_CONNECTION_STRING"))
            .GetDatabase("cultiva")
            .GetCollection<Insumo>("insumos")
            .Find(x => x.Id == id)
            .Limit(1)
            .Any();
    }

    public bool HasAplicacoes(string insumoId)
    {
        return new MongoClient(DotNetEnv.Env.GetString("MONGO_CONNECTION_STRING"))
            .GetDatabase("cultiva")
            .GetCollection<AplicacaoInsumo>("aplicacao_insumo")
            .Find(x => x.InsumoId == insumoId)
            .Limit(1)
            .Any();
    }
}
