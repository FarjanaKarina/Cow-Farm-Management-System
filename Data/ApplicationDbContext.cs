using CowFarm.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection.PortableExecutable;

namespace CowFarm.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<CowFarm.Models.Cow> Cow { get; set; } = default!;
        public DbSet<MilkProduction> MilkProductions { get; set; } = default!;
        public DbSet<Feeding> Feedings { get; set; } = default!;
        public DbSet<Expense> Expenses { get; set; } = default!;
        public DbSet<HealthRecord> HealthRecords { get; set; } = default!;
        public DbSet<Income> Incomes { get; set; } = default!;
        public DbSet<Vaccine> Vaccines { get; set; } = default!;

    }
}
