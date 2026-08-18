using System.Text.Json;
using System.Xml.Serialization;
using Microsoft.JSInterop;
using DocuTrack.Models;

namespace DocuTrack.Services;

public class LocalStore {
    private readonly IJSRuntime _js;
    private readonly HttpClient _http;

    public LocalStore(IJSRuntime js, HttpClient http) {
        _js = js;
        _http = http;
    }

    public async Task InitializeSeedAsync() {
        var existing = await _js.InvokeAsync<string?>("localStorage.getItem", "dt_initialized");
        if (string.IsNullOrEmpty(existing)) {
            var seed = await _http.GetFromJsonAsync<SeedDataWrapper>("data/seed.json");
            if (seed != null) {
                await SaveAllAsync("users", seed.Users);
                await SaveAllAsync("documents", seed.Documents);
                await _js.InvokeVoidAsync("localStorage.setItem", "dt_initialized", "true");
            }
        }
    }

    public async Task<List<T>> GetAllAsync<T>(string key) {
        var raw = await _js.InvokeAsync<string?>("localStorage.getItem", $"dt_{key}");
        if (string.IsNullOrEmpty(raw)) return new List<T>();
        return JsonSerializer.Deserialize<List<T>>(raw, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<T>();
    }

    public async Task SaveAllAsync<T>(string key, List<T> data) {
        var json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
        await _js.InvokeVoidAsync("localStorage.setItem", $"dt_{key}", json);
    }

    public async Task ExportAsJsonAsync<T>(string fileName, List<T> data) {
        var json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
        await _js.InvokeVoidAsync("downloadFile", $"{fileName}.json", json, "application/json");
    }

    public async Task ExportAsXmlAsync<T>(string fileName, List<T> data) {
        using var writer = new StringWriter();
        var serializer = new XmlSerializer(typeof(List<T>));
        serializer.Serialize(writer, data);
        await _js.InvokeVoidAsync("downloadFile", $"{fileName}.xml", writer.ToString(), "application/xml");
    }
}
