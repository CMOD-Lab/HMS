using System;
using System.Web;

namespace DBProject
{
    // /health endpoint - a simple HTTP GET handler that answers a JSON status.
    // Answers from start-up for as long as the process runs; it carries no
    // dependency on external services (database, Redis) so it can be used as a
    // liveness/readiness probe by the container platform.
    public class HealthController : IHttpHandler
    {
        public void ProcessRequest(HttpContext context)
        {
            context.Response.Clear();
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = 200;
            context.Response.Write("{\"status\":\"Healthy\",\"timestamp\":\"" + DateTime.UtcNow.ToString("o") + "\"}");
        }

        public bool IsReusable
        {
            get { return false; }
        }
    }
}
