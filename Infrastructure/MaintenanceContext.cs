using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging;
using Domain;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Infrastructure
{
    public class MaintenanceContext : IdentityDbContext<ApplicationUser>
    {
        public DbSet<Vehicle> Vehicles { get; set; }
        public DbSet<Part> Parts { get; set; }
        public DbSet<Mechanic> Mechanics { get; set; }
        public DbSet<ServiceRecord> ServiceRecords { get; set; }

        public DbSet<ServiceItem> ServiceItems { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Data Source=(localdb)\mssqllocaldb; Initial Catalog=VehicleMaintenance; Integrated Security=True;")
                .LogTo(Console.WriteLine, [RelationalEventId.CommandExecuted], LogLevel.Information);


        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            base.OnModelCreating(modelBuilder);

            // Vehicle
            modelBuilder.Entity<Vehicle>().HasKey(v => v.LicensePlate);
            modelBuilder.Entity<Vehicle>().Property(v => v.LicensePlate).HasMaxLength(10);
            modelBuilder.Entity<Vehicle>().Property(v => v.Make).HasMaxLength(50);
            modelBuilder.Entity<Vehicle>().Property(v => v.Model).HasMaxLength(50);

            // Part
            modelBuilder.Entity<Part>().HasKey(p => p.Code);
            modelBuilder.Entity<Part>().Property(p => p.Code).HasMaxLength(20);
            modelBuilder.Entity<Part>().Property(p => p.Name).HasMaxLength(100);
            modelBuilder.Entity<Part>().Property(p => p.Price).HasPrecision(10, 2);


            // Mechanic
            modelBuilder.Entity<Mechanic>().Property(m => m.FirstName).HasMaxLength(50);
            modelBuilder.Entity<Mechanic>().Property(m => m.LastName).HasMaxLength(50);
            modelBuilder.Entity<Mechanic>().Property(m => m.Email).HasMaxLength(100);

            // ServiceRecord
            modelBuilder.Entity<ServiceRecord>().Property(s => s.Description).HasMaxLength(500);

            modelBuilder.Entity<ServiceRecord>()
                .HasOne(s => s.Vehicle)
                .WithMany(v => v.ServiceRecords)
                .HasForeignKey(s => s.VehicleLicensePlate)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ServiceRecord>()
                .HasOne(s => s.Mechanic)
                .WithMany(m => m.ServiceRecords)
                .HasForeignKey(s => s.MechanicId)
                .OnDelete(DeleteBehavior.Restrict);


            // ServiceItem (M:N between ServiceRecord and Part, with payload)
            modelBuilder.Entity<ServiceRecord>()
                .HasMany(s => s.Parts)
                .WithMany()
                .UsingEntity<ServiceItem>(mb =>
                {
                    mb.HasKey(si => new { si.ServiceRecordId, si.PartCode });

                    mb.HasOne(si => si.ServiceRecord)
                        .WithMany(s => s.Items)
                        .HasForeignKey(si => si.ServiceRecordId)
                        .OnDelete(DeleteBehavior.Cascade);

                    mb.HasOne(si => si.Part)
                        .WithMany()
                        .HasForeignKey(si => si.PartCode)
                        .OnDelete(DeleteBehavior.Restrict);

                    mb.Property(si => si.UnitPrice).HasPrecision(10, 2);
                });

            // ApplicationUser (optional 1:1 with Mechanic)
            modelBuilder.Entity<ApplicationUser>()
                .HasOne(u => u.Mechanic)
                .WithOne()
                .HasForeignKey<ApplicationUser>(u => u.MechanicId)
                .OnDelete(DeleteBehavior.Restrict);

            // Seed data
            modelBuilder.Entity<Vehicle>().HasData(
                new Vehicle { LicensePlate = "BG123AB", Make = "Volkswagen", Model = "Golf", ManufactureYear = 2018, Mileage = 125000 },
                new Vehicle { LicensePlate = "NS456CD", Make = "Toyota", Model = "Corolla", ManufactureYear = 2020, Mileage = 68000 },
                new Vehicle { LicensePlate = "BG789EF", Make = "Skoda", Model = "Octavia", ManufactureYear = 2016, Mileage = 210000 },
                new Vehicle { LicensePlate = "KG321GH", Make = "Renault", Model = "Clio", ManufactureYear = 2021, Mileage = 41000 }
            );

            modelBuilder.Entity<Part>().HasData(
                new Part { Code = "OIL-5W30", Name = "Engine oil 5W-30 (1L)", Price = 12.50m },
                new Part { Code = "FLT-OIL", Name = "Oil filter", Price = 9.90m },
                new Part { Code = "FLT-AIR", Name = "Air filter", Price = 14.00m },
                new Part { Code = "FLT-CAB", Name = "Cabin filter", Price = 11.50m },
                new Part { Code = "FLT-FUEL", Name = "Fuel filter", Price = 18.00m },
                new Part { Code = "BRK-PAD-F", Name = "Front brake pads", Price = 45.00m },
                new Part { Code = "BRK-PAD-R", Name = "Rear brake pads", Price = 38.00m },
                new Part { Code = "BRK-DSC-F", Name = "Front brake disc", Price = 62.00m },
                new Part { Code = "SPK-PLG", Name = "Spark plug", Price = 8.50m },
                new Part { Code = "WPR-BLD", Name = "Wiper blade", Price = 15.00m },
                new Part { Code = "BAT-60AH", Name = "Battery 60Ah", Price = 95.00m },
                new Part { Code = "BLT-TIM", Name = "Timing belt kit", Price = 160.00m},
                new Part { Code = "CLT-FLD", Name = "Coolant (1L)", Price = 7.50m },
                new Part { Code = "BRK-FLD", Name = "Brake fluid DOT4 (1L)", Price = 9.00m },
                new Part { Code = "THR-STAT", Name = "Thermostat", Price = 28.00m },
                new Part { Code = "WTR-PMP", Name = "Water pump", Price = 85.00m },
                new Part { Code = "BLT-AUX", Name = "Auxiliary belt", Price = 24.00m },
                new Part { Code = "BLB-H7", Name = "Headlight bulb H7", Price = 6.50m },
                new Part { Code = "SHK-FRT", Name = "Front shock absorber", Price = 70.00m },
                new Part { Code = "ARM-CTL", Name = "Control arm", Price = 55.00m },
                new Part { Code = "BRG-WHL", Name = "Wheel bearing", Price = 42.00m },
                new Part { Code = "SNS-O2", Name = "Oxygen sensor", Price = 65.00m }
            );

            modelBuilder.Entity<Mechanic>().HasData(
    new Mechanic { Id = 1, FirstName = "Marko", LastName = "Petrovic", Email = "marko.petrovic@example.com" },
    new Mechanic { Id = 2, FirstName = "Jelena", LastName = "Jovanovic", Email = "jelena.jovanovic@example.com" },
    new Mechanic { Id = 3, FirstName = "Nikola", LastName = "Ilic", Email = "nikola.ilic@example.com" }
);
        }
    }
}