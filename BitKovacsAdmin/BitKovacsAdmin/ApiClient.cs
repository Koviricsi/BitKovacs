using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace BitKovacsAdmin
{
    public static class ApiClient
    {
        private static readonly HttpClient _http = new HttpClient();

        public static string BaseUrl { get; set; } = "http://localhost:5010";
        public static string? Token { get; private set; }
        public static string? BejelentkezettEmail { get; private set; }

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        private static string BuildUrl(string endpoint)
        {
            return $"{BaseUrl.TrimEnd('/')}/{endpoint.TrimStart('/')}";
        }

        private static async Task<Exception> CreateHttpExceptionAsync(HttpResponseMessage response, bool deleteMode = false)
        {
            var body = await response.Content.ReadAsStringAsync();
            body = body.Trim().Trim('"');

            if (response.StatusCode == HttpStatusCode.Unauthorized)
                return new Exception("Nincs bejelentkezve vagy lejárt a token.");

            if (response.StatusCode == HttpStatusCode.Forbidden)
                return new Exception("Nincs jogosultsága a művelethez.");

            if (deleteMode && response.StatusCode == HttpStatusCode.InternalServerError)
            {
                var detail = string.IsNullOrWhiteSpace(body)
                    ? "Valószínűleg más rekord hivatkozik rá (idegen kulcs megkötés)."
                    : body;
                return new Exception($"A törlés nem sikerült (500): {detail}");
            }

            var message = string.IsNullOrWhiteSpace(body)
                ? $"Szerver hiba: {(int)response.StatusCode} ({response.ReasonPhrase})"
                : $"Hiba ({(int)response.StatusCode}): {body}";

            return new Exception(message);
        }

        public static async Task<(bool Siker, string? Hiba)> LoginAsync(string email, string jelszo)
        {
            var res = await _http.PostAsJsonAsync(BuildUrl("api/Login"), new { email, jelszo }, JsonOptions);
            if (!res.IsSuccessStatusCode)
            {
                if (res.StatusCode == HttpStatusCode.NotFound)
                    return (false, "Nem található ilyen email cím.");
                if (res.StatusCode == HttpStatusCode.Unauthorized)
                    return (false, "Hibás jelszó!");

                var body = (await res.Content.ReadAsStringAsync()).Trim().Trim('"');
                return (false, string.IsNullOrWhiteSpace(body)
                    ? $"Bejelentkezési hiba ({(int)res.StatusCode})."
                    : body);
            }

            if (res.RequestMessage?.RequestUri is Uri veglegesUri)
            {
                BaseUrl = veglegesUri.GetLeftPart(UriPartial.Authority);
            }

            var token = (await res.Content.ReadAsStringAsync()).Trim().Trim('"');
            if (string.IsNullOrWhiteSpace(token))
                return (false, "Érvénytelen token érkezett a szervertől.");

            Token = token;
            _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var adminCheck = await _http.GetAsync(BuildUrl("api/Felhasznalo"));
            if (!adminCheck.IsSuccessStatusCode)
            {
                await LogoutAsync();
                if (adminCheck.StatusCode == HttpStatusCode.Forbidden)
                    return (false, "Csak Admin szerepkörű felhasználó léphet be az admin felületre!");

                var checkBody = (await adminCheck.Content.ReadAsStringAsync()).Trim().Trim('"');
                if (string.IsNullOrWhiteSpace(checkBody) && adminCheck.Headers.WwwAuthenticate.Count > 0)
                    checkBody = adminCheck.Headers.WwwAuthenticate.ToString();

                return (false, string.IsNullOrWhiteSpace(checkBody)
                    ? $"Jogosultság ellenőrzési hiba ({(int)adminCheck.StatusCode})."
                    : $"Jogosultság ellenőrzési hiba ({(int)adminCheck.StatusCode}): {checkBody}");
            }

            BejelentkezettEmail = email;
            return (true, null);
        }

        public static async Task LogoutAsync()
        {
            if (!string.IsNullOrEmpty(Token))
            {
                try
                {
                    await _http.DeleteAsync(BuildUrl("api/Login"));
                }
                catch
                {
                    // Hálózati hiba esetén is töröljük a helyi tokent
                }
            }

            Token = null;
            BejelentkezettEmail = null;
            _http.DefaultRequestHeaders.Authorization = null;
        }

        public static async Task<List<T>> GetListAsync<T>(string endpoint)
        {
            var res = await _http.GetAsync(BuildUrl(endpoint));
            if (!res.IsSuccessStatusCode)
                throw await CreateHttpExceptionAsync(res);

            var json = await res.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<T>>(json, JsonOptions) ?? new List<T>();
        }

        public static async Task PostAsync<TBody>(string endpoint, TBody body)
        {
            var res = await _http.PostAsJsonAsync(BuildUrl(endpoint), body, JsonOptions);
            if (!res.IsSuccessStatusCode)
                throw await CreateHttpExceptionAsync(res);
        }

        public static async Task PutAsync<TBody>(string endpoint, TBody body)
        {
            var res = await _http.PutAsJsonAsync(BuildUrl(endpoint), body, JsonOptions);
            if (!res.IsSuccessStatusCode)
                throw await CreateHttpExceptionAsync(res);
        }

        public static async Task PatchAsync<TBody>(string endpoint, TBody body)
        {
            using var req = new HttpRequestMessage(HttpMethod.Patch, BuildUrl(endpoint))
            {
                Content = JsonContent.Create(body, options: JsonOptions)
            };
            var res = await _http.SendAsync(req);
            if (!res.IsSuccessStatusCode)
                throw await CreateHttpExceptionAsync(res);
        }

        public static async Task DeleteAsync(string endpoint)
        {
            var res = await _http.DeleteAsync(BuildUrl(endpoint));
            if (!res.IsSuccessStatusCode)
                throw await CreateHttpExceptionAsync(res, deleteMode: true);
        }
    }
}
