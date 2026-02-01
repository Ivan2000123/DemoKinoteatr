using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DemoKinoteatr.Models
{
    public class User
    {
        public int UserId { get; set; }
        [MaxLength(50)]
        public string? Role { get; set; }
        [MaxLength(50)]
        public string? UserName { get; set; }
        [MaxLength(50)]
        public string? Login { get; set; }
        [MaxLength(50)]
        public string? Password { get; set; }
        [MaxLength(50)]
        public string? Phone {  get; set; }

        public ICollection<Sean>? Seans { get; set; }
    }
}
