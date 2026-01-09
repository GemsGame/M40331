using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace M40331.Domain.Entities
{
    public class Hero
    {
        /* Супергерои – способности (обязательное свойство – степень
развития способности в процентах от максимально возможной). */


        public int Id { get; set; } // id блюда
        public string Name { get; set; } // имя героя

        public string? NormalizedName { get; set; } // имя героя
        public string? Description { get; set; } // описание героя

        public string? Image { get; set; } // путь к файлу изображения
        public int PowerId { get; set; } // ID способности
        public int powerRate { get; set; } // уровень прокачки до 100%

    
    }
}
