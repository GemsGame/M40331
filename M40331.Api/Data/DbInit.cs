using M40331.Domain.Entities;

namespace M40331.Api.Data
{
    public static class DbInit
    {
        public static async Task SetupAsync (WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            using var db = scope.ServiceProvider.GetService<AppDbContext>();
            await db.heroes.AddRangeAsync(

                new Hero
                {

                    Name = "Аэро",
                    Description = "Мастер воздушных потоков, способный парить над землёй.",
                    Image = "images/heroes/1.jpg",
                    PowerId = 0, // Левитация
                    powerRate = 85,
                    NormalizedName = "aiero"
                },
            new Hero
            {

                Name = "Менталис",
                Description = "Обладает силой телекинеза, двигает предметы силой мысли.",
                Image = "images/heroes/2.jpg",
                PowerId = 1, // Телекинез
                powerRate = 92,
                NormalizedName = "metalis"
            },
            new Hero
            {

                Name = "Фантом",
                Description = "Становится невидимым и исчезает из поля зрения.",
                Image = "images/heroes/3.jpg",
                PowerId = 2, // Невидимость
                powerRate = 70,
                NormalizedName = "fanthhom"
            },
            new Hero
            {

                Name = "Блиц",
                Description = "Передвигается быстрее звука, оставляя за собой молниеносный след.",
                Image = "images/heroes/4.jpg",
                PowerId = 3, // Сверхскорость
                powerRate = 95,
                NormalizedName = "blits"
            },
            new Hero
            {
            
                Name = "Игнис",
                Description = "Повелевает пламенем, создаёт огненные вихри.",
                Image = "images/heroes/5.jpg",
                PowerId = 4, // Пирокинез
                powerRate = 88,
                NormalizedName = "ignis"

            },
            new Hero
            {

                Name = "Глетчер",
                Description = "Может замораживать воду и создавать ледяные стены.",
                Image = "images/heroes/6.jpg",
                PowerId = 5, // Криокинез
                powerRate = 76,
                NormalizedName = "glatcher"
            },
            new Hero
            {

                Name = "Вольт",
                Description = "Генерирует электричество и управляет молниями.",
                Image = "images/heroes/7.jpg",
                PowerId = 6, // Электрокинез
                powerRate = 90,
                NormalizedName = "volt"
            },
            new Hero
            {

                Name = "Портал",
                Description = "Мгновенно перемещается в любую точку пространства.",
                Image = "images/heroes/8.jpg",
                PowerId = 7, // Телепортация
                powerRate = 82,
                NormalizedName = "portal"
            },
            new Hero
            {

                Name = "Сана",
                Description = "Обладает даром исцеления, ускоряет регенерацию.",
                Image = "images/heroes/9.jpg",
                PowerId = 8, // Исцеление
                powerRate = 97,
                NormalizedName = "sana"
            },
            new Hero
            {

                Name = "Хронос",
                Description = "Может замедлять или ускорять течение времени.",
                Image = "images/heroes/1.jpg",
                PowerId = 9, // Управление временем
                powerRate = 65,
                NormalizedName = "chronos"
            }

            );

            await db.SaveChangesAsync();

            await db.powers.AddRangeAsync([
                 new Power { Name="Левитация", Description="Настоящая левитация, достойная супергероя"},
                new Power {Name="Невидимость", Description="Способность становиться полностью невидимым для глаз и камер наблюдения"},
                new Power {Name="Сверхскорость", Description="Передвижение быстрее звука, позволяющее мгновенно преодолевать огромные расстояния"},
                new Power {Name="Пирокинез", Description="Контроль над огнём: создание пламени и управление его формой и температурой"},
                new Power {Name="Криокинез", Description="Умение понижать температуру и создавать ледяные конструкции"},
                new Power {Name="Электрокинез", Description="Генерация и управление электричеством, от искры до молнии"},
                new Power {Name="Телепортация", Description="Мгновенное перемещение в любую точку пространства"},
                new Power {Name="Исцеление", Description="Способность ускорять регенерацию тканей и лечить раны"},
                new Power  {Name="Управление временем", Description="Замедление или ускорение течения времени для себя и окружающих"},
                new Power {Name="Гипноз", Description="Влияние на сознание других людей через взгляд или голос"},
                ]);

            await db.SaveChangesAsync();
        }
    }
}
