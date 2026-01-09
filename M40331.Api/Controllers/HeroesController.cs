using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using M40331.Api.Data;
using M40331.Domain.Entities;
using M40331.Domain.Entities.Models;

namespace M40331.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HeroesController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;
        public HeroesController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        //// GET: api/heroes
        //[HttpGet]
        //public async Task<ActionResult<IEnumerable<Hero>>> GetHeroes()
        //{
        //    return await _context.heroes.ToListAsync();
        //}


        [HttpGet]
        public async Task<ActionResult<IEnumerable<Hero>>> GetHeroes([FromQuery] int? category)
        {
            // базовый запрос
            IQueryable<Hero> query = _context.heroes;

            // фильтрация по PowerId, если параметр задан
            if (category.HasValue)
            {
                query = query.Where(h => h.PowerId == category.Value);
            }

            var data = await query.ToListAsync();

            if (data.Count == 0)
            {
                return BadRequest(ResponseData<List<Hero>>.Error("Нет объектов в выбранной категории"));
            }

            return Ok(ResponseData<List<Hero>>.OK(data));
        }

        // GET: api/heroes?category=1
        //[HttpGet]
        //public async Task<ActionResult<IEnumerable<Hero>>> GetHeroes(
        //string? category
        //)
        //{
        //    // Создать объект результата
        //    var result = new ResponseData<IEnumerable<Hero>>();
        //    // Фильтрация по категории загрузка данных категории
        //    var data = await _context.heroes
        //    .Include(d => d.PowerId)
        //    .Where(d => String.IsNullOrEmpty(category)
        //    || d.PowerId.Equals(category))
        //    .ToListAsync();
        //    if (data.Count() == 0)
        //    {
        //        return ResponseData<List<Hero>>.Error("Нет объектов в выбраннной категории");
        //    }
        //    return ResponseData<List<Hero>>.OK(data);
        //}
        //[HttpGet]
        //public async Task<ActionResult<IEnumerable<Hero>>> GetHeroes([FromQuery] string? category)
        //{
        //    // Базовый запрос + загрузка связанной способности
        //    IQueryable<Hero> query = _context.heroes
        //        .Include(h => h.Power);

        //    // Фильтрация по категории (NormalizedName способности), если параметр задан
        //    if (!string.IsNullOrWhiteSpace(category))
        //    {
        //        // Case-insensitive сравнение для устойчивости
        //        query = query.Where(h => h.Power != null &&
        //                                 h.Power.NormalizedName != null &&
        //                                 h.Power.NormalizedName.Equals(category, StringComparison.OrdinalIgnoreCase));
        //    }

        //    var list = await query.ToListAsync();
        //    return list;
        //}



        // GET: api/heroes/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Hero>> GetHero(int id)
        {
            var hero = await _context.heroes.FindAsync(id);

            if (hero == null)
                return NotFound();

            return hero;
        }

        // POST: api/heroes
        [HttpPost]
        public async Task<ActionResult<Hero>> PostHero(Hero hero)
        {
            _context.heroes.Add(hero);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetHero), new { id = hero.Id }, hero);
        }

        // PUT: api/heroes/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutHero(int id, Hero hero)
        {
            if (id != hero.Id)
                return BadRequest();

            _context.Entry(hero).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.heroes.Any(e => e.Id == id))
                    return NotFound();
                else
                    throw;
            }

            return NoContent();
        }

        // DELETE: api/heroes/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteHero(int id)
        {
            var hero = await _context.heroes.FindAsync(id);
            if (hero == null)
                return NotFound();

            _context.heroes.Remove(hero);
            await _context.SaveChangesAsync();

            return NoContent();
        }




        [HttpPost("{id}/image")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> SaveImage(int id, IFormFile image)
        {
            // Найти героя по Id
            var hero = await _context.heroes.FindAsync(id);
            if (hero == null)
            {
                return NotFound();
            }

            // Путь к папке wwwroot/Images
            var imagesPath = Path.Combine(_env.WebRootPath, "Images");

            // Создать папку, если её нет
            if (!Directory.Exists(imagesPath))
            {
                Directory.CreateDirectory(imagesPath);
            }

            // получить случайное имя файла
            var randomName = Path.GetRandomFileName();

            // получить расширение исходного файла
            var extension = Path.GetExtension(image.FileName);

            // задать новое имя с расширением
            var fileName = Path.ChangeExtension(randomName, extension);

            // полный путь к файлу
            var filePath = Path.Combine(imagesPath, fileName);

            // создать файл и скопировать содержимое
            using var stream = System.IO.File.OpenWrite(filePath);
            await image.CopyToAsync(stream);

            // получить Url хоста API
            var host = $"{Request.Scheme}://{Request.Host}";

            // Url файла изображения
            var url = $"{host}/Images/{fileName}";

            // Сохранить url файла в объекте Hero
            hero.Image = url;
            await _context.SaveChangesAsync();

            return Ok(new { hero.Id, hero.Image });
        }

    }
}
