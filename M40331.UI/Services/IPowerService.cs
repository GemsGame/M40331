using M40331.Domain.Entities;
using M40331.Domain.Entities.Models;

namespace M40331.UI.Services
{
    public interface IPowerService
    {
        /// <summary>
        /// Получение списка всех категорий
        /// </summary>
        /// <returns></returns>
        public Task<ResponseData<List<Power>>> GetPowerListAsync();
    }


}
