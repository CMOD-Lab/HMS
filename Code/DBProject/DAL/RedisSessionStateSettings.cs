using System;

namespace DBProject.DAL
{
    // Reads the Azure Cache for Redis connection string from the environment.
    // The value is injected at runtime (Azure Key Vault via the Secrets Store
    // CSI Driver / AKS environment variables) and is never hard-coded in
    // configuration files or the image. The Microsoft.Web.RedisSessionStateProvider
    // calls this method (see the <sessionState> section of Web.config) when it needs
    // the connection string the Redis session state provider connects with.
    public static class RedisSessionStateSettings
    {
        public static string GetConnectionString()
        {
            string connectionString = Environment.GetEnvironmentVariable("REDIS_CONNECTION_STRING");
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    "REDIS_CONNECTION_STRING environment variable is not set. " +
                    "Provide the Azure Cache for Redis connection string from Azure Key Vault " +
                    "(Secrets Store CSI Driver) or the container environment.");
            }

            return connectionString;
        }
    }
}
