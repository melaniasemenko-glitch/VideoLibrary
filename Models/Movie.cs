using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VideoLibrary.Models
{
    public class Movie
    {
        public int Id { get; set; }

        public string Title { get; set; }

        public string Director { get; set; }

        public string Genre { get; set; }

        public int Year { get; set; }

        public string Country { get; set; }

        public int Duration { get; set; }

        public double Rating { get; set; }

        public string Description { get; set; }
    }


}
