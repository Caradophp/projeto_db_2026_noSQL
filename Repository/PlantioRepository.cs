using projeto.Models;
using MongoDB.Driver;
using MongoDB.Bson;

namespace projeto.Repository;

public class PlantioRepository()
{
    private readonly IMongoCollection<Plantio> _collection = new MongoClient(DotNetEnv.Env.GetString("MONGO_CONNECTION_STRING"))
        .GetDatabase("cultiva")
        .GetCollection<Plantio>("plantios");

    public IEnumerable<Plantio> GetAll()
    {
        var lista = new List<Plantio>();
        lista.AddRange(_collection.Find(plantio => true).ToList());
        return lista;
    }

    public Plantio? GetById(string id)
    {
        return _collection.Find(plantio => plantio.Id == id).FirstOrDefault();
    }

    public bool Create(Plantio plantio)
    {
        plantio.Id = ObjectId.GenerateNewId().ToString();
        _collection.InsertOne(plantio);
        return true;
    }

    public bool Update(Plantio plantio)
    {
        var result = _collection.ReplaceOne(p => p.Id == plantio.Id, plantio);
        return result.MatchedCount > 0;
    }

    public bool Delete(string id)
    {
        var result = _collection.DeleteOne(plantio => plantio.Id == id);
        return result.DeletedCount > 0;
    }


    public bool ExistsById(string id)
    {
        return new MongoClient(DotNetEnv.Env.GetString("MONGO_CONNECTION_STRING"))
            .GetDatabase("cultiva")
            .GetCollection<Plantio>("plantios")
            .Find(x => x.Id == id)
            .Limit(1)
            .Any();
    }

    public bool HasColheitas(string plantioId)
    {
        return new MongoClient(DotNetEnv.Env.GetString("MONGO_CONNECTION_STRING"))
            .GetDatabase("cultiva")
            .GetCollection<Colheita>("colheitas")
            .Find(x => x.PlantioId == plantioId)
            .Limit(1)
            .Any();
    }
}
