namespace M40331.Blazor.Services
{
	public interface IProductService<T> where T: class
	{

		event Action ListChanged;

		// Список объектов
		IEnumerable<T> Products { get; }
		// Номер текущей страницы
		int CurrentPage { get; }
		// Общее количество страниц
		int TotalPages { get; }
		// Получение списка объектов
		Task GetProducts(int pageNo = 1, int pageSize = 3);
		//Task GetProducts(int pageNo = 1);


		/* предоставляющий следующее:
-
метод для получения списка
-
список объектов,
-
номер текущей страницы,
-
общее количество страниц
-
событие (сообщение о том, что список изменился) */



	}
}
