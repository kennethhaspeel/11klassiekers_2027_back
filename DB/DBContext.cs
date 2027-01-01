using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;

namespace _11klassiekers_2027_back.DB
{

    //add-migration init -outputdir "DB/Migrations"
    public class DB_Context : DbContext, IDataProtectionKeyContext
    {
        public DB_Context(DbContextOptions<DB_Context> options) : base(options)
        {
        }
        public DbSet<Deelnemer> Deelnemers { get; set; }
        public DbSet<Ploeg> Ploegen { get; set; }
        public DbSet<Renner> Renners { get; set; }
        public DbSet<Selectie> Selecties { get; set; }
        public DbSet<Wedstrijd> Wedstrijden { get; set; }
        public DbSet<Uitslag> Uitslagen { get; set; }
        public DbSet<FinTransactie> FinTransacties { get; set; }
        public DbSet<CodeAanvraag> CodeAanvragen { get; set; }
        public DbSet<LoginAanvraag> LoginAanvragen { get; set; }
        public DbSet<PushAbonnement> PushAbonnementen { get; set; }
        public DbSet<DataProtectionKey> DataProtectionKeys { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Deelnemer>().ToTable("deelnemers");
            modelBuilder.Entity<Ploeg>().ToTable("ploegen").HasIndex(p => p.UciId).IsUnique();
            modelBuilder.Entity<Renner>().ToTable("renners").HasIndex(r => r.UciId).IsUnique();
            modelBuilder.Entity<Selectie>().ToTable("selecties");
            modelBuilder.Entity<Wedstrijd>().ToTable("wedstrijden");
            modelBuilder.Entity<Uitslag>().ToTable("uitslagen");
            modelBuilder.Entity<FinTransactie>().ToTable("fintransacties");
            modelBuilder.Entity<CodeAanvraag>().ToTable("codeaanvragen");
            modelBuilder.Entity<LoginAanvraag>().ToTable("loginaanvragen");

            modelBuilder.Entity<Ploeg>()
                .HasMany(p => p.Renners)
                .WithOne(r => r.Ploeg)
                .HasForeignKey(r => r.PloegId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Selectie>()
                .HasIndex(s => new { s.DeelnemerId, s.RennerId })
                .IsUnique()
                .HasFilter("\"PloegUit\" IS NULL");

            modelBuilder.Entity<Selectie>()
                .HasOne(s => s.Deelnemer)
                .WithMany(d => d.Selecties)
                .HasForeignKey(s => s.DeelnemerId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Selectie>()
                .HasOne(s => s.Renner)
                .WithMany()
                .HasForeignKey(s => s.RennerId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Uitslag>()
                
                .HasOne(u => u.Renner)
                .WithMany(r => r.Uitslagen)
                .HasForeignKey(u => u.RennerId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Uitslag>()
                .HasOne(u => u.Wedstrijd)
                .WithMany(w => w.Uitslagen)
                .HasForeignKey(u => u.WedstrijdId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Uitslag>()
                .HasIndex(u => new { u.WedstrijdId, u.RennerId }).IsUnique();
            modelBuilder.Entity<Uitslag>()
                .HasIndex(u => new { u.WedstrijdId, u.Positie }).IsUnique();

            modelBuilder.Entity<PushAbonnement>(entity =>
            {
                entity.ToTable("pushabonnementen");

                entity.HasOne(p => p.Deelnemer)
                    .WithMany(d => d.PushAbonnementen)
                    .HasForeignKey(p => p.DeelnemerId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(p => p.Endpoint).IsUnique();
            });

            modelBuilder.Entity<Deelnemer>()
                .Property(d => d.AchterNaam)
                .IsRequired();

            modelBuilder.Entity<Deelnemer>()
                .Property(d => d.VoorNaam)
                .IsRequired();

            modelBuilder.Entity<Deelnemer>()
                .Property(d => d.Email)
                .IsRequired();

            modelBuilder.Entity<Ploeg>()
                .Property(p => p.Naam)
                .IsRequired();

            modelBuilder.Entity<Renner>()
                .Property(r => r.Naam)
                .IsRequired();

            modelBuilder.Entity<Wedstrijd>()
                .Property(w => w.Benaming)
                .IsRequired();

            modelBuilder.Entity<CodeAanvraag>()
                .Property(a => a.Id)
                .HasColumnName("id");

            modelBuilder.Entity<LoginAanvraag>()
                .Property(a => a.Id)
                .HasColumnName("id");

            modelBuilder.Entity<Deelnemer>()
                .HasIndex(d => d.GenormaliseerdEmail)
                .IsUnique()
                .HasDatabaseName("ux_deelnemers_genormaliseerd_email");
        }
    }
}
