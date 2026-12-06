using System.Text.Json;

namespace UKWMgrShop.Infrastructure
{
    public static class SessionHelper
    {
        public static void SetCart(this ISession session, string key, object value)
        {
            session.SetString(key, JsonSerializer.Serialize(value));
        }

        public static T GetCart<T>(this ISession session, string key)
        {
            var value = session.GetString(key);

            return value == null ? default(T) : JsonSerializer.Deserialize<T>(value);
        }

    }
}
