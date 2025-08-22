using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Text.Json;

namespace AuroraJoaillerieWeb.Helpers
{
    public static class SessionExtensions
    {
        // cart modelimizi json'a çeviren statik metot
        public static void SetJson(this ISession session, string key, object value)
        {
            session.SetString(key, JsonSerializer.Serialize(value));
        }
        // dışarıdan gelen sessionu alıp deserilize ediyoruz
        // burada generic metot kullandık çünkü çekeceğimiz verinin türü farklı olabilir
        public static T? GetJson<T>(this ISession session, string key)
        {
            var sessionData = session.Get(key);
            return sessionData == null ?default(T) : JsonSerializer.Deserialize<T>(sessionData);
        }
    }
}
