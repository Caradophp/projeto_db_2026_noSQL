using projeto.Models;
using MongoDB.Driver;
using MongoDB.Bson;

namespace projeto.Repository;

public class PropriedadeRepository()
{
    private readonly IMongoCollection<Propriedade> _collection = new MongoClient(DotNetEnv.Env.GetString("MONGO_CONNECTION_STRING"))
        .GetDatabase("cultiva")
        .GetCollection<Propriedade>("propriedades");

    public IEnumerable<Propriedade> GetAll()
    {
        var lista = new List<Propriedade>();
        lista.AddRange(_collection.Find(propriedade => true).ToList());
        return lista;
    }

    public Propriedade? GetById(string id)
    {
        return _collection.Find(propriedade => propriedade.Id == id).FirstOrDefault();
    }

    public bool Create(Propriedade prop)
    {
        prop.Id = ObjectId.GenerateNewId().ToString();
        _collection.InsertOne(prop);
        return true;
    }

    public bool Update(Propriedade prop)
    {

        var result = _collection.ReplaceOne(p => p.Id == prop.Id, prop);
        return result.MatchedCount > 0;
    }

    public bool Delete(string id)
    {
        var result = _collection.DeleteOne(prop => prop.Id == id);
        return result.DeletedCount > 0;
    }


    public bool ExistsById(string id)
    {
        return new MongoClient(DotNetEnv.Env.GetString("MONGO_CONNECTION_STRING"))
            .GetDatabase("cultiva")
            .GetCollection<Propriedade>("propriedades")
            .Find(x => x.Id == id)
            .Limit(1)
            .Any();
    }

    public bool HasTalhoes(string propriedadeId)
    {
        return new MongoClient(DotNetEnv.Env.GetString("MONGO_CONNECTION_STRING"))
            .GetDatabase("cultiva")
            .GetCollection<Talhao>("talhoes")
            .Find(x => x.PropriedadeId == propriedadeId)
            .Limit(1)
            .Any();
    }
}
