using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DemoKinoteatr.Models
{
    public class Sean
    {
        public int SeanId { get; set; }
        public int FilmId { get; set; }
        public Film? Film { get; set; }
        public int ZalId { get; set; }
        public Zal? Zal { get; set; }
        public DateOnly? Data {  get; set; }
        public int? Price { get; set; }
        [MaxLength(100)]
        public string? Format { get; set; }
        public int? Dost_mesta { get; set; }
        [MaxLength(100)]
        public string? Status_seance { get; set; }
        public int UserId { get; set; }
        public User? User { get; set; }
    }
}
