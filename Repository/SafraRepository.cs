using projeto.Models;
using MongoDB.Driver;
using MongoDB.Bson;

namespace projeto.Repository;

public class SafraRepository()
{
    private readonly IMongoCollection<Safra> _collection = new MongoClient(DotNetEnv.Env.GetString("MONGO_CONNECTION_STRING"))
        .GetDatabase("cultiva")
        .GetCollection<Safra>("safras");

    public IEnumerable<Safra> GetAll()
    {
        var lista = new List<Safra>();
        lista.AddRange(_collection.Find(safra => true).ToList());
        return lista;
    }

    public Safra? GetById(string id)
    {
        var safra = _collection.Find(safra => safra.Id == id).FirstOrDefault();
        return safra;
    }

    public bool Create(Safra safra)
    {
        safra.Id = ObjectId.GenerateNewId().ToString();
        _collection.InsertOne(safra);
        return true;
    }

    public bool Update(Safra safra)
    {
        var result = _collection.ReplaceOne(s => s.Id == safra.Id, safra);
        return result.MatchedCount > 0;
    }

    public bool Delete(string id)
    {
        var result = _collection.DeleteOne(safra => safra.Id == id);
        return result.DeletedCount > 0;
    }


    public bool ExistsById(string id)
    {
        return new MongoClient(DotNetEnv.Env.GetString("MONGO_CONNECTION_STRING"))
            .GetDatabase("cultiva")
            .GetCollection<Safra>("safras")
            .Find(x => x.Id == id)
            .Limit(1)
            .Any();
    }
}
