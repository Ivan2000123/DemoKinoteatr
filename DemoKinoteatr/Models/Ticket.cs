using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DemoKinoteatr.Models
{
    public class Ticket
    {
        public int TicketId { get; set; }
        public DateOnly? Data_Seans { get; set; }
        public int ZalId { get; set; }
        public Zal? Zal { get; set; }
        [MaxLength(100)]
        public string? ClientName { get; set; }
        [MaxLength(50)]
        public string? Code_pol { get; set; }
        [MaxLength(50)]
        public string? Status { get; set; }
    }
}
