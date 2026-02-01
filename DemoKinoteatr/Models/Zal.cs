using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DemoKinoteatr.Models
{
    public class Zal
    {
        public int ZalId { get; set; }
        [MaxLength(50)]
        public string? ZalName { get; set; }    
        public int? Kol_mest { get; set; }
        [MaxLength(50)]
        public string? Tip { get; set; }
        [MaxLength(100)]
        public string? Discription { get; set; }

        public ICollection<Sean>? Seans { get; set; }
        public ICollection<Ticket>? Tickets { get; set; }
    }
}
