using System.Data;
using MongoDB.Bson;
using MongoDB.Driver;
using Oracle.ManagedDataAccess.Client;

namespace projeto.Migrador
{
    public class DataMigrator
    {
        private readonly string oracleConnectionString =
            DotNetEnv.Env.GetString("ORACLE_CONNECTION_STRING")
            ?? throw new InvalidOperationException(
                "Defina a variável ORACLE_CONNECTION_STRING.");

        private readonly string mongoConnectionString =
            DotNetEnv.Env.GetString("MONGO_CONNECTION_STRING")
            ?? throw new InvalidOperationException(
                "Defina a variável MONGO_CONNECTION_STRING.");

        private readonly string mongoDatabaseName =
            DotNetEnv.Env.GetString("MONGODB_DATABASE") ?? "cultiva";

        // Somente estas tabelas serão consultadas.
        private static readonly string[] TableNames =
        {
            "COLHEITA",
            "CULTURA",
            "CODES_SENT",
            "INSUMO",
            "APLICACAO_INSUMO",
            "TALHAO",
            "USERS",
            "PLANTIO",
            "PROPRIEDADE"
        };

        public async Task Execute()
        {
            var mongoClient = new MongoClient(mongoConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(mongoDatabaseName);

            await using var oracleConnection =
                new OracleConnection(oracleConnectionString);

            await oracleConnection.OpenAsync();

            Console.WriteLine("Conectado ao Oracle.");
            Console.WriteLine($"Banco MongoDB de destino: {mongoDatabaseName}");
            Console.WriteLine($"Tabelas configuradas: {TableNames.Length}");

            foreach (string tableName in TableNames)
            {
                Console.WriteLine($"\nProcessando tabela: {tableName}");

                // Aspas duplas delimitam o nome como identificador Oracle.
                string safeTableName = tableName.Replace("\"", "\"\"");
                string selectSql = $"SELECT * FROM \"{safeTableName}\"";

                await using var selectCommand = oracleConnection.CreateCommand();
                selectCommand.CommandText = selectSql;
                selectCommand.CommandType = CommandType.Text;

                await using var reader =
                    await selectCommand.ExecuteReaderAsync();

                var collection =
                    mongoDatabase.GetCollection<BsonDocument>(tableName);

                var documents = new List<BsonDocument>();

                while (await reader.ReadAsync())
                {
                    var document = new BsonDocument();

                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        string fieldName = reader.GetName(i);
                        object value = reader.GetValue(i);

                        // Evita conflito com o campo _id gerado pelo MongoDB.
                        if (fieldName.Equals(
                            "_id",
                            StringComparison.OrdinalIgnoreCase))
                        {
                            fieldName = "oracle_id";
                        }

                        document[fieldName] = ToBsonValue(value);
                    }

                    documents.Add(document);
                }

                if (documents.Count > 0)
                {
                    await collection.InsertManyAsync(
                        documents,
                        new InsertManyOptions { IsOrdered = false });
                }
                else
                {
                    // Garante que a coleção exista mesmo quando a tabela está vazia.
                    var existingCollections = await mongoDatabase
                        .ListCollectionNames()
                        .ToListAsync();

                    if (!existingCollections.Contains(tableName))
                    {
                        await mongoDatabase.CreateCollectionAsync(tableName);
                    }
                }

                Console.WriteLine(
                    $"Coleção '{tableName}': " +
                    $"{documents.Count} documento(s) copiado(s).");
            }

            Console.WriteLine("\nMigração concluída.");
        }

        private static BsonValue ToBsonValue(object value)
        {
            if (value == DBNull.Value)
                return BsonNull.Value;

            if (value is DateTime dateTime)
            {
                if (dateTime.Kind == DateTimeKind.Unspecified)
                    dateTime = DateTime.SpecifyKind(dateTime, DateTimeKind.Utc);
                else
                    dateTime = dateTime.ToUniversalTime();

                return new BsonDateTime(dateTime);
            }

            if (value is byte[] bytes)
                return new BsonBinaryData(bytes);

            if (value is decimal decimalValue)
                return new BsonDecimal128((Decimal128)decimalValue);

            if (value is float or double or int or long or short or
                uint or ulong or ushort or sbyte or byte or bool or string)
            {
                return BsonValue.Create(value);
            }

            return BsonValue.Create(Convert.ToString(
                value,
                System.Globalization.CultureInfo.InvariantCulture));
        }
    }
}