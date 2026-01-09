using M40331.Domain.Entities;
using M40331.Domain.Entities.Models;

namespace M40331.UI.Services
{
    public class MemoryHeroService : IHeroService
    {
        public Task<ResponseData<List<Hero>>> GeteHeroListAsync()
        {
            var heroes = new List<Hero>
        {
            new Hero
            {
                Id = 1,
                Name = "Аэро",
                Description = "Мастер воздушных потоков, способный парить над землёй.",
                Image = "images/heroes/1.jpg",
                PowerId = 0, // Левитация
                powerRate = 85,
                NormalizedName = "aiero"
            },
            new Hero
            {
                Id = 2,
                Name = "Менталис",
                Description = "Обладает силой телекинеза, двигает предметы силой мысли.",
                Image = "images/heroes/2.jpg",
                PowerId = 1, // Телекинез
                powerRate = 92,
                NormalizedName = "metalis"
            },
            new Hero
            {
                Id = 3,
                Name = "Фантом",
                Description = "Становится невидимым и исчезает из поля зрения.",
                Image = "images/heroes/3.jpg",
                PowerId = 2, // Невидимость
                powerRate = 70,
                NormalizedName = "fanthhom"
            },
            new Hero
            {
                Id = 4,
                Name = "Блиц",
                Description = "Передвигается быстрее звука, оставляя за собой молниеносный след.",
                Image = "images/heroes/4.jpg",
                PowerId = 3, // Сверхскорость
                powerRate = 95,
                NormalizedName = "blits"
            },
            new Hero
            {
                Id = 5,
                Name = "Игнис",
                Description = "Повелевает пламенем, создаёт огненные вихри.",
                Image = "images/heroes/5.jpg",
                PowerId = 4, // Пирокинез
                powerRate = 88,
                NormalizedName = "ignis"

            },
            new Hero
            {
                Id = 6,
                Name = "Глетчер",
                Description = "Может замораживать воду и создавать ледяные стены.",
                Image = "images/heroes/6.jpg",
                PowerId = 5, // Криокинез
                powerRate = 76,
                NormalizedName = "glatcher"
            },
            new Hero
            {
                Id = 7,
                Name = "Вольт",
                Description = "Генерирует электричество и управляет молниями.",
                Image = "images/heroes/7.jpg",
                PowerId = 6, // Электрокинез
                powerRate = 90,
                NormalizedName = "volt"
            },
            new Hero
            {
                Id = 8,
                Name = "Портал",
                Description = "Мгновенно перемещается в любую точку пространства.",
                Image = "images/heroes/8.jpg",
                PowerId = 7, // Телепортация
                powerRate = 82,
                NormalizedName = "portal"
            },
            new Hero
            {
                Id = 9,
                Name = "Сана",
                Description = "Обладает даром исцеления, ускоряет регенерацию.",
                Image = "images/heroes/9.jpg",
                PowerId = 8, // Исцеление
                powerRate = 97,
                NormalizedName = "sana"
            },
            new Hero
            {
                Id = 10,
                Name = "Хронос",
                Description = "Может замедлять или ускорять течение времени.",
                Image = "images/heroes/1.jpg",
                PowerId = 9, // Управление временем
                powerRate = 65,
                NormalizedName = "chronos"
            }
        };

            var result = new ResponseData<List<Hero>>();
            result.Data = heroes;
            return Task.FromResult(result);
        }
    }

        
    
}
