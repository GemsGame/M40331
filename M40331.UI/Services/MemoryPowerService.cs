using M40331.Domain.Entities;
using M40331.Domain.Entities.Models;

namespace M40331.UI.Services
{
    public class MemoryPowerService : IPowerService
    {
        public Task<ResponseData<List<Power>>>
        GetPowerListAsync()
        {
            var powers = new List<Power>
            {
                new Power {Id=0, Name="Левитация", Description="Настоящая левитация, достойная супергероя"},
                new Power {Id=2, Name="Невидимость", Description="Способность становиться полностью невидимым для глаз и камер наблюдения"},
                new Power {Id=3, Name="Сверхскорость", Description="Передвижение быстрее звука, позволяющее мгновенно преодолевать огромные расстояния"},
                new Power {Id=4, Name="Пирокинез", Description="Контроль над огнём: создание пламени и управление его формой и температурой"},
                new Power {Id=5, Name="Криокинез", Description="Умение понижать температуру и создавать ледяные конструкции"},
                new Power {Id=6, Name="Электрокинез", Description="Генерация и управление электричеством, от искры до молнии"},
                new Power {Id=7, Name="Телепортация", Description="Мгновенное перемещение в любую точку пространства"},
                new Power {Id=8, Name="Исцеление", Description="Способность ускорять регенерацию тканей и лечить раны"},
                new Power {Id=9, Name="Управление временем", Description="Замедление или ускорение течения времени для себя и окружающих"},
                new Power {Id=10, Name="Гипноз", Description="Влияние на сознание других людей через взгляд или голос"},

            };
            var result = new ResponseData<List<Power>>();
            result.Data = powers;
            return Task.FromResult(result);
        }
    }
}
