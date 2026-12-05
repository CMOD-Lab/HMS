using System;
using System.Configuration;
using System.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace DBProject.DAL
{
    /// <summary>
    /// Entity Framework Core DbContext that replaces direct SqlConnection usage.
    /// Uses RDS Proxy endpoint with IAM authentication token for cloud-managed connection pooling.
    /// </summary>
    public class ClinicDbContext : DbContext
    {
        private static readonly string _connectionString = BuildConnectionString();

        /// <summary>
        /// Gets the connection string built from externalized configuration keys
        /// (Database:Host, Database:Port, Database:Name, Database:User) and
        /// an IAM authentication token retrieved from AWS Secrets Manager.
        /// The connection string points to the RDS Proxy endpoint.
        /// </summary>
        public static string GetConnectionString()
        {
            return _connectionString;
        }

        public ClinicDbContext() : base()
        {
        }

        public ClinicDbContext(string connectionString) : base()
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(_connectionString);
            }
        }

        /// <summary>
        /// Builds a connection string from externalized configuration keys
        /// (Database:Host, Database:Port, Database:Name, Database:User) and
        /// an IAM authentication token retrieved from AWS Secrets Manager.
        /// The connection string points to the RDS Proxy endpoint.
        /// </summary>
        private static string BuildConnectionString()
        {
            var host = ConfigurationManager.AppSettings["Database:Host"]
                ?? Environment.GetEnvironmentVariable("Database__Host")
                ?? throw new InvalidOperationException("Database:Host is required");

            var port = ConfigurationManager.AppSettings["Database:Port"]
                ?? Environment.GetEnvironmentVariable("Database__Port")
                ?? "1433";

            var database = ConfigurationManager.AppSettings["Database:Name"]
                ?? Environment.GetEnvironmentVariable("Database__Name")
                ?? "DBProject";

            var user = ConfigurationManager.AppSettings["Database:User"]
                ?? Environment.GetEnvironmentVariable("Database__User")
                ?? throw new InvalidOperationException("Database:User is required");

            var secretName = ConfigurationManager.AppSettings["Database:SecretName"]
                ?? Environment.GetEnvironmentVariable("Database__SecretName")
                ?? throw new InvalidOperationException("Database:SecretName is required");

            var region = ConfigurationManager.AppSettings["AWS:Region"]
                ?? Environment.GetEnvironmentVariable("AWS__Region")
                ?? "us-east-1";

            // Retrieve the database password / IAM auth token from AWS Secrets Manager
            var password = GetIamAuthToken(secretName, region, host, port, user);

            var builder = new SqlConnectionStringBuilder
            {
                DataSource = host + "," + port,
                InitialCatalog = database,
                UserID = user,
                Password = password,
                Encrypt = true,
                TrustServerCertificate = false,
                ConnectTimeout = 30,
                MaxPoolSize = 20,
                MinPoolSize = 5,
                Pooling = true
            };

            return builder.ConnectionString;
        }

        /// <summary>
        /// Retrieves the database password / IAM auth token from AWS Secrets Manager.
        /// </summary>
        private static string GetIamAuthToken(string secretName, string region, string host, string port, string user)
        {
            try
            {
                using (var client = new AmazonSecretsManager.AmazonSecretsManagerClient(
                    Amazon.RegionEndpoint.GetBySystemName(region)))
                {
                    var response = client.GetSecretValueAsync(
                        new AmazonSecretsManager.Model.GetSecretValueRequest
                        {
                            SecretId = secretName
                        }).GetAwaiter().GetResult();

                    // The secret may contain a JSON with username/password or be a plain password
                    if (response.SecretString != null)
                    {
                        // Try to parse as JSON first
                        try
                        {
                            var json = System.Text.Json.JsonDocument.Parse(response.SecretString);
                            if (json.RootElement.TryGetProperty("password", out var pwd))
                                return pwd.GetString();
                            if (json.RootElement.TryGetProperty("Password", out var pwd2))
                                return pwd2.GetString();
                        }
                        catch
                        {
                            // If not JSON, return the raw secret string as the password
                            return response.SecretString;
                        }
                    }

                    // Fallback: generate IAM auth token
                    return Amazon.RDS.Util.RDSAuthTokenGenerator.GenerateAuthToken(
                        region, host, int.Parse(port), user);
                }
            }
            catch
            {
                // Fallback: generate IAM auth token
                return Amazon.RDS.Util.RDSAuthTokenGenerator.GenerateAuthToken(
                    region, host, int.Parse(port), user);
            }
        }
    }
}
