using System.Net.Http;
using System.Net.Http.Json;
using M40331.Domain.Entities;
using M40331.Domain.Entities.Models;

namespace M40331.UI.Services
{
    public class ApiPowerService : IPowerService
    {
        private readonly HttpClient _httpClient;

        public ApiPowerService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<ResponseData<List<Power>>> GetPowerListAsync()
        {
            // Запрос к API
            var response = await _httpClient.GetFromJsonAsync<ResponseData<List<Power>>>("");

            // Если API вернул null — создаём пустой объект
            return response ?? ResponseData<List<Power>>.Error("Не удалось получить данные от API");
        }
    }
}
