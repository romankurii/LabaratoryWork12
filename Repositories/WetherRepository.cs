using LabaratoryWork12.Models;
using System.Text.Json;

namespace LaboratoryWork12.Repositories;

public class WeatherRepository
{
    private readonly HttpClient _httpClient;
    private readonly string _baseUrl;
    private readonly string _apiKey;

    public WeatherRepository(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _baseUrl = configuration["OpenWeather:BaseUrl"]!;
        _apiKey = configuration["OpenWeather:ApiKey"]!;
    }

    public async Task<WeatherResponse> GetWeatherAsync(string city)
    {
        var url = $"{_baseUrl}weather?q={Uri.EscapeDataString(city)}&appid={_apiKey}&units=metric";

        var response = await _httpClient.GetAsync(url);

        var content = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            throw new Exception($"Status: {response.StatusCode}, Message: {content}");
        }

        return JsonSerializer.Deserialize<WeatherResponse>(
            content,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }) ?? throw new Exception("Invalid weather response");
    }
}