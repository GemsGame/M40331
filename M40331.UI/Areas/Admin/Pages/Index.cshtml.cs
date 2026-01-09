using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using M40331.Domain.Entities;
using M40331.UI;
using M40331.UI.Services;
using Microsoft.AspNetCore.Authorization;

namespace M40331.UI.Areas.Admin.Pages
{


    [Authorize(Policy = "admin")]
    public class IndexModel(IHeroService heroService) : PageModel
    {
        //private readonly M40331.UI.AppTempContext _context;

        //public IndexModel(IHeroService context)
        //{
        //    _context = context;
        //}

        public IList<Hero> Hero { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Hero = (await heroService.GeteHeroListAsync()).Data;
        }
    }
}
