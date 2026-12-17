using System.Net.Http.Json;
using System.Text.Json;

namespace SistemaEscolarCS
{
    public class ApiService
    {
        private readonly HttpClient _http;
        private readonly JsonSerializerOptions _jsonOpts = new() { PropertyNameCaseInsensitive = true };

        public ApiService(string baseUrl = "http://127.0.0.1:5000/api/")
        {
            _http = new HttpClient { BaseAddress = new Uri(baseUrl) };
        }

        public async Task<LoginResponse?> LoginAsync(string usuario, string password)
        {
            var resp = await _http.PostAsJsonAsync("login", new LoginRequest { Usuario = usuario, Password = password });
            return await resp.Content.ReadFromJsonAsync<LoginResponse>(_jsonOpts);
        }

        public async Task<List<T>> ObtenerTodosAsync<T>(string endpoint)
        {
            var lista = await _http.GetFromJsonAsync<List<T>>(endpoint, _jsonOpts);
            return lista ?? new List<T>();
        }

        public async Task<(bool Ok, string Error)> CrearAsync<T>(string endpoint, T entidad)
        {
            var resp = await _http.PostAsJsonAsync(endpoint, entidad);
            return resp.IsSuccessStatusCode ? (true, "") : (false, await resp.Content.ReadAsStringAsync());
        }

        public async Task<(bool Ok, string Error)> ActualizarAsync<T>(string endpoint, int id, T entidad)
        {
            var resp = await _http.PutAsJsonAsync($"{endpoint}/{id}", entidad);
            return resp.IsSuccessStatusCode ? (true, "") : (false, await resp.Content.ReadAsStringAsync());
        }

        public async Task<(bool Ok, string Error)> EliminarAsync(string endpoint, int id)
        {
            var resp = await _http.DeleteAsync($"{endpoint}/{id}");
            return resp.IsSuccessStatusCode ? (true, "") : (false, await resp.Content.ReadAsStringAsync());
        }
    }
}