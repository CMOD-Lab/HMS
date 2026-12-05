using System;
using System.Security.Cryptography;
using System.Web;

namespace DBProject.Security
{
    /// <summary>
    /// HTTP module that injects Content-Security-Policy and other security headers
    /// into every response. Deployed alongside AWS WAF managed rules for defense-in-depth.
    /// </summary>
    public class SecurityHeadersModule : IHttpModule
    {
        public void Init(HttpApplication context)
        {
            context.PreSendRequestHeaders += OnPreSendRequestHeaders;
        }

        private void OnPreSendRequestHeaders(object sender, EventArgs e)
        {
            var app = (HttpApplication)sender;
            var response = app.Response;
            var request = app.Request;

            // Generate a cryptographic nonce per request for inline scripts/styles
            var nonce = GenerateNonce();
            app.Context.Items["CspNonce"] = nonce;

            // Remove server disclosure headers
            response.Headers.Remove("Server");
            response.Headers.Remove("X-Powered-By");
            response.Headers.Remove("X-AspNet-Version");

            // Content-Security-Policy: self + CloudFront CDN for styles, nonce for inline scripts
            string cspPolicy =
                "default-src 'self'; " +
                "script-src 'self' 'nonce-" + nonce + "'; " +
                "style-src 'self' 'nonce-" + nonce + "' https://fonts.googleapis.com; " +
                "img-src 'self' data: https:; " +
                "font-src 'self' https://fonts.gstatic.com; " +
                "connect-src 'self'; " +
                "frame-ancestors 'none'; " +
                "form-action 'self'; " +
                "base-uri 'self'; " +
                "object-src 'none'; " +
                "report-uri /csp-report";

            response.AppendHeader("Content-Security-Policy", cspPolicy);
            response.AppendHeader("X-Content-Type-Options", "nosniff");
            response.AppendHeader("X-Frame-Options", "DENY");
            response.AppendHeader("X-XSS-Protection", "1; mode=block");
            response.AppendHeader("Referrer-Policy", "strict-origin-when-cross-origin");
            response.AppendHeader("Permissions-Policy", "camera=(), microphone=(), geolocation=()");

            // HSTS for HTTPS requests
            if (request.IsSecureConnection)
            {
                response.AppendHeader("Strict-Transport-Security",
                    "max-age=31536000; includeSubDomains; preload");
            }
        }

        private static string GenerateNonce()
        {
            var bytes = new byte[16];
            using (var rng = RandomNumberGenerator.Create())
                rng.GetBytes(bytes);
            return Convert.ToBase64String(bytes);
        }

        public void Dispose() { }
    }
}
