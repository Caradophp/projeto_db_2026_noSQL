using projeto.Models;
using MongoDB.Driver;
using MongoDB.Bson;

namespace projeto.Repository;

public class CulturaRepository()
{
   private readonly IMongoCollection<Cultura> _collection = new MongoClient(DotNetEnv.Env.GetString("MONGO_CONNECTION_STRING"))
        .GetDatabase("cultiva")
        .GetCollection<Cultura>("culturas");

    public IEnumerable<Cultura> GetAll()
    {
        var lista = new List<Cultura>();
        lista.AddRange(_collection.Find(cultura => true).ToList());
        return lista;
    }

    public Cultura? GetById(string id)
    {
        return _collection.Find(cultura => cultura.Id == id).FirstOrDefault();
    }

    public bool Create(Cultura cultura)
    {

        cultura.Id = ObjectId.GenerateNewId().ToString();
        _collection.InsertOne(cultura);
        return true;
    }

    public bool Update(Cultura cultura)
    {
        var result = _collection.ReplaceOne(c => c.Id == cultura.Id, cultura);
        return result.MatchedCount > 0;
    }

    public bool Delete(string id)
    {
        var result = _collection.DeleteOne(cultura => cultura.Id == id);
        return result.DeletedCount > 0;
    }


    public bool ExistsById(string id)
    {
        return new MongoClient(DotNetEnv.Env.GetString("MONGO_CONNECTION_STRING"))
            .GetDatabase("cultiva")
            .GetCollection<Cultura>("culturas")
            .Find(x => x.Id == id)
            .Limit(1)
            .Any();
    }

    public bool HasPlantios(string culturaId)
    {
        return new MongoClient(DotNetEnv.Env.GetString("MONGO_CONNECTION_STRING"))
            .GetDatabase("cultiva")
            .GetCollection<Plantio>("plantios")
            .Find(x => x.CulturaId == culturaId)
            .Limit(1)
            .Any();
    }
}
