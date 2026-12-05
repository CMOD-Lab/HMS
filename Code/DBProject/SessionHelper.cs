using System;
using System.Web.SessionState;
using System.Text.Json;

namespace DBProject
{
    /// <summary>
    /// Helper for Redis-backed distributed session state.
    /// Replaces direct Session["key"] access with JSON-serialized values
    /// so session data is compatible with distributed Redis session state
    /// (cr-dotnet-0045, cr-dotnet-0126).
    /// </summary>
    public static class SessionHelper
    {
        /// <summary>
        /// Gets a typed value from the Redis-backed session store.
        /// </summary>
        public static T GetValue<T>(HttpSessionState session, string key)
        {
            if (session == null || session[key] == null)
                return default(T);

            var value = session[key];
            if (value is T)
                return (T)value;

            // Values stored as JSON strings are deserialized for complex types
            var json = value as string;
            if (json != null)
            {
                try
                {
                    return JsonSerializer.Deserialize<T>(json);
                }
                catch
                {
                    return default(T);
                }
            }

            return (T)Convert.ChangeType(value, typeof(T));
        }

        /// <summary>
        /// Sets a typed value in the Redis-backed session store.
        /// Complex types are serialized to JSON for Redis compatibility.
        /// </summary>
        public static void SetValue<T>(HttpSessionState session, string key, T value)
        {
            if (session == null)
                return;

            if (value is string || value is int || value is bool || value is double || value is float || value is long)
            {
                session[key] = value;
            }
            else
            {
                session[key] = JsonSerializer.Serialize(value);
            }
        }

        /// <summary>
        /// Removes a key from the Redis-backed session store.
        /// </summary>
        public static void Remove(HttpSessionState session, string key)
        {
            if (session == null)
                return;
            session.Remove(key);
        }
    }
}
