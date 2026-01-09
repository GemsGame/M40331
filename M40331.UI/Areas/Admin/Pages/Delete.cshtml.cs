using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using M40331.Domain.Entities;
using M40331.UI;

namespace M40331.UI.Areas.Admin.Pages
{
    public class DeleteModel : PageModel
    {
        private readonly M40331.UI.AppTempContext _context;

        public DeleteModel(M40331.UI.AppTempContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Hero Hero { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var hero = await _context.heroes.FirstOrDefaultAsync(m => m.Id == id);

            if (hero == null)
            {
                return NotFound();
            }
            else
            {
                Hero = hero;
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var hero = await _context.heroes.FindAsync(id);
            if (hero != null)
            {
                Hero = hero;
                _context.heroes.Remove(Hero);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
