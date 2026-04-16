using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameAvalonia.Models
{
    public class Game
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Relese { get; set; }
        public Studio Studio { get; set; }

    }
}
