using NodaTime.Serialization.SystemTextJson;
using NodaTime;
using System.Text.Json;
using Newtonsoft.Json;

namespace MailSender.Application.Extensions
{
    public static class JsonExtensions
    {
        private static readonly JsonSerializerOptions _jsonOptions = 
            new JsonSerializerOptions().ConfigureForNodaTime(DateTimeZoneProviders.Tzdb);

        public static object  FromJson(this string json,Type type) =>
            System.Text.Json.JsonSerializer.Deserialize(json,type, _jsonOptions)!;

        public static object FromJsonToDynamic(this string json) =>
            JsonConvert.DeserializeObject<dynamic>(json)!;
        public static string ToJson(this object obj)
        {
            return System.Text.Json.JsonSerializer.Serialize(obj, _jsonOptions);
        }
            
    }
}
