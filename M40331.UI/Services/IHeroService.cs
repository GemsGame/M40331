using M40331.Domain.Entities.Models;
using M40331.Domain.Entities;

namespace M40331.UI.Services
{
    public interface IHeroService
    {
        /// <summary>
        /// Получение списка всех объектов
        /// </summary>
        /// <param name="power">нормализованное имя категории для фильтрации</param>
        /// <returns></returns>
        public Task<ResponseData<List<Hero>>> GeteHeroListAsync();


        ///// <summary>
        ///// Поиск объекта по Id
        ///// </summary>
        ///// <param name="id">Идентификатор объекта</param>
        ///// <returns>Найденный объект или null, если объект не найден</returns>
        //public Task<ResponseData<Hero>> GetHeroByIdAsync(int id);


        ///// <summary>
        ///// Обновление объекта
        ///// </summary>
        ///// <param name="id">Id изменяемомго объекта</param>
        ///// <param name="hero">объект с новыми параметрами</param>
        ///// <param name="formFile">Файл изображения</param>
        ///// <returns></returns>
        //public Task UpdateProductAsync(int id, Hero hero, IFormFile? formFile);

    }
}
