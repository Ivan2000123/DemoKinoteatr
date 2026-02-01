using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DemoKinoteatr.Models
{
        public class DemoContextKinoteatr : DbContext
        {
            public DbSet<User> Users { get; set; }
            public DbSet<Film> Films { get; set; }
            public DbSet<Sean> Seans { get; set; }
            public DbSet<Ticket> Tickets { get; set; }
            public DbSet<Zal> Zals { get; set; }

            protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            {
                optionsBuilder.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=DemoKinoteatr;Trusted_Connection=True;TrustServerCertificate=True;");
            }
            public DemoContextKinoteatr()
            {
                Database.EnsureCreated();
            }
        }
}
