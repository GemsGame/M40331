using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace M40331.Domain.Entities
{
    public class Power
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public string? NormalizedName { get; set; } // имя героя
        public string? Description { get; set; } // описание cпособности

    }
}
