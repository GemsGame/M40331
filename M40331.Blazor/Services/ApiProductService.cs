using M40331.Domain.Entities;
using M40331.Domain.Entities.Models;

namespace M40331.Blazor.Services
{
	public class ApiProductService(HttpClient Http) : IProductService<Hero>
	{
		List<Hero> _heroes;
		int _currentPage = 1;
		int _totalPages = 1;
		public IEnumerable<Hero> Products => _heroes;
		public int CurrentPage => _currentPage;
		public int TotalPages => _totalPages;
		public event Action ListChanged;
        public async Task GetProducts(int pageNo = 1, int pageSize = 3)
        {
            try
            {
                // Отправить запрос http
                var result = await Http.GetAsync(Http.BaseAddress);

                // В случае успешного ответа
                if (result.IsSuccessStatusCode)
                {
                    // Десериализуем как ApiResponse
                    var apiResponse = await result.Content
                        .ReadFromJsonAsync<ApiResponse<Hero>>();

                    // Получаем данные из поля Data
                    var responseData = apiResponse?.Data ?? new List<Hero>();

                    // обновить параметры страниц
                    _currentPage = pageNo;
                    _totalPages = (int)Math.Ceiling(responseData.Count / (double)pageSize);

                    // получить нужную страницу
                    _heroes = responseData
                        .Skip((pageNo - 1) * pageSize)
                        .Take(pageSize)
                        .ToList();

                    ListChanged?.Invoke();
                }
                // В случае ошибки
                else
                {
                    _heroes = new List<Hero>();
                    _currentPage = 1;
                    _totalPages = 0;
                    ListChanged?.Invoke();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
                _heroes = new List<Hero>();
                _currentPage = 1;
                _totalPages = 0;
                ListChanged?.Invoke();
            }
        }


    }
}
