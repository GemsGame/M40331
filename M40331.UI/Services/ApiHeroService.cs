using System.Net.Http;
using System.Net.Http.Json;
using M40331.Domain.Entities;
using M40331.Domain.Entities.Models;

namespace M40331.UI.Services
{
    public class ApiHeroService : IHeroService
    {
        private readonly HttpClient _httpClient;

        public ApiHeroService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<ResponseData<List<Hero>>> GeteHeroListAsync()
        {
            // Запрос к API
            var response = await _httpClient.GetFromJsonAsync<ResponseData<List<Hero>>>("");

            // Если API вернул null — создаём пустой объект
            return response ?? ResponseData<List<Hero>>.Error("Не удалось получить данные от API");
        }
    }
}
