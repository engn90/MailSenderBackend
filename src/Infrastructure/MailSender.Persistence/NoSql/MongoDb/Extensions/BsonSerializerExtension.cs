using MailSender.Application.Extensions;
using MongoDB.Bson;
using MongoDB.Bson.IO;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;

namespace MailSender.Persistence.NoSql.MongoDb.Extensions
{
    public static class BsonSerializerExtension
    {
        public static BsonDocument ToBsonDoc(this object obj)
        {
            var json = (obj == null) ? "{}" : obj.ToJson();
            return BsonSerializer.Deserialize<BsonDocument>(json);
        }

        public static List<WriteModel<BsonDocument>> ToWriteBsonDocList(this IEnumerable<object> objList)
        {
            List<WriteModel<BsonDocument>> writeModels = new List<WriteModel<BsonDocument>>();

            int index = 0;
            foreach (var item in objList)
            {
                index++;
                var bsonDoc = item.ToBsonDoc();
                if (!bsonDoc.Contains("index"))
                    bsonDoc.Add(new BsonElement("index", BsonValue.Create(index)));
                else
                {
                    bsonDoc["index"] = index;
                }
                writeModels.Add(new InsertOneModel<BsonDocument>(bsonDoc));
            }
            return writeModels;
        }

        public static string ToJsonString(this BsonDocument doc)
        {
            var jsonWriterSettings = new JsonWriterSettings { OutputMode = JsonOutputMode.Strict };
            return doc.ToJson(jsonWriterSettings);
        }
        public static string ToJsonString(this List<BsonDocument> docList)
        {
            var jsonWriterSettings = new JsonWriterSettings { OutputMode = JsonOutputMode.Strict };
            return docList.ToJson(jsonWriterSettings);
        }

        private static bool StartsAndEnds(string value, string start, string end)
        {
            return value.StartsWith(start, StringComparison.InvariantCultureIgnoreCase) &&
                   value.EndsWith(end, StringComparison.InvariantCultureIgnoreCase);
        }
    }
}
