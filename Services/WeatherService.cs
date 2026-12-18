using LaboratoryWork12.Repositories;

namespace LaboratoryWork12.Services;

public class WeatherService
{
    private readonly WeatherRepository _weatherRepository;

    public WeatherService(WeatherRepository weatherRepository)
    {
        _weatherRepository = weatherRepository;
    }

    public async Task<string> GetFormattedWeatherAsync(string city)
    {
        var weather = await _weatherRepository.GetWeatherAsync(city);

        return $"Температура в {city}: {weather.Main.Temp}°C";
    }
}