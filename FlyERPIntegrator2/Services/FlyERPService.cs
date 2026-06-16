using System.Net.Http.Headers;
using System.Text;
using FlyERPIntegrador.Models;
using Newtonsoft.Json;

namespace FlyERPIntegrador.Services
{
    public class FlyERPService
    {
        private readonly HttpClient _http = new(new HttpClientHandler { AllowAutoRedirect = false });
        private string _baseUrl = "";

        public void Configure(string empresa, string apiKey)
        {
            _baseUrl = $"https://{empresa.Trim()}.flyerp.com.br";
            _http.DefaultRequestHeaders.Clear();
            _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey.Trim()}");
            _http.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            _http.Timeout = TimeSpan.FromSeconds(30);
        }

        public async Task<(bool ok, string msg)> EnviarAsync(
            string endpoint,
            Dictionary<string, string> dados,
            Dictionary<string, object?>? extras = null)
        {
            // Campos vazios são omitidos; extras são mesclados como estão (int, bool, etc.)
            var body = dados
                .Where(kv => !string.IsNullOrWhiteSpace(kv.Value))
                .ToDictionary(kv => kv.Key, kv => (object?)kv.Value);

            if (extras != null)
                foreach (var kv in extras)
                    body[kv.Key] = kv.Value;

            return await PostAsync(endpoint, body);
        }

        private async Task<(bool ok, string msg)> PostAsync(string endpoint, object body)
        {
            var url = $"{_baseUrl}{endpoint}";
            try
            {
                var json = JsonConvert.SerializeObject(body, new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore
                });
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var resp = await _http.PostAsync(url, content);
                var respBody = await resp.Content.ReadAsStringAsync();

                if (resp.IsSuccessStatusCode)
                    return (true, $"HTTP {(int)resp.StatusCode}");

                if ((int)resp.StatusCode is 301 or 302 or 303 or 307 or 308)
                    return (false, "Autenticação inválida (API Key incorreta ou empresa não encontrada)");

                try
                {
                    dynamic? err = JsonConvert.DeserializeObject(respBody);
                    string errMsg = err?.message ?? err?.error ?? respBody;
                    return (false, $"HTTP {(int)resp.StatusCode} — {errMsg}");
                }
                catch { return (false, $"HTTP {(int)resp.StatusCode} — {respBody}"); }
            }
            catch (Exception ex)
            {
                return (false, $"Exceção: {ex.Message}");
            }
        }
    }
}
