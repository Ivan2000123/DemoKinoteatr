using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Windows.Controls;

namespace DemoKinoteatr.Models
{
    public class Film
    {
        public int FilmId { get; set; }
        [MaxLength(100)]
        public string? FilmName { get; set; }
        [MaxLength(100)]
        public string? Genre { get; set; }
        public int? Prodolzhitelnost {  get; set; }
        [MaxLength(100)]
        public string? Director { get; set; }
        [MaxLength(100)]
        public string? Akter { get; set; }
        [MaxLength(150)]
        public string? FilmDescription { get; set; }
        [MaxLength(100)]
        public string? Vozrast { get; set; }
        public DateOnly? Data_Exit { get; set; }
        public string? Photo {  get; set; }

        public ICollection<Sean>? Seans { get; set; }
    }
}
