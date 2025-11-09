using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Scarlat_Iris_Lab2.Models;

namespace Scarlat_Iris_Lab2.Data
{
    public class Scarlat_Iris_Lab2Context : DbContext
    {
        public Scarlat_Iris_Lab2Context (DbContextOptions<Scarlat_Iris_Lab2Context> options)
            : base(options)
        {
        }

        public DbSet<Scarlat_Iris_Lab2.Models.Book> Book { get; set; } = default!;
        public DbSet<Scarlat_Iris_Lab2.Models.Publisher> Publisher { get; set; } = default!;
        public DbSet<Scarlat_Iris_Lab2.Models.Author> Author { get; set; } = default!;
        public DbSet<Scarlat_Iris_Lab2.Models.Category> Category { get; set; } = default!;
        public DbSet<Scarlat_Iris_Lab2.Models.Member> Member { get; set; } = default!;
        public DbSet<Scarlat_Iris_Lab2.Models.Borrowing> Borrowing { get; set; } = default!;
    }
}
