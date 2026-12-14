using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;

namespace _87242020355_TranNgocVanNghi.Extension
{
    public static class SessionExtensions
    {
        private static readonly JsonSerializerSettings SerializerSettings = new JsonSerializerSettings
        {
            ReferenceLoopHandling = ReferenceLoopHandling.Ignore
        };

        public static void Set<T>(this ISession session, string key, T value)
        {
            var json = JsonConvert.SerializeObject(value, SerializerSettings);
            session.SetString(key, json);
        }

        public static T Get<T>(this ISession session, string key)
        {
            var value = session.GetString(key);
            return string.IsNullOrEmpty(value)
                ? default
                : JsonConvert.DeserializeObject<T>(value, SerializerSettings);
        }
    }
}
