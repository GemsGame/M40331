using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace M40331.Domain.Entities
{
    public class HeroIndexViewModel
    {
        public IEnumerable<Hero> Heroes { get; set; }
        public IEnumerable<Power> Powers { get; set; }
        public int? SelectedPowerId { get; set; }
    }
}
