using System;
using ContactService.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace ContactService.Infrastructure.Data;


public class ContactDbContext : DbContext
{
        public ContactDbContext(DbContextOptions<ContactDbContext> options) : base(options)
        {
        }

        public DbSet<Contact> Contacts { get; set; }
        public DbSet<ContactInfo> ContactInformation { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            
            modelBuilder.Entity<Contact>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Surname).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Company).HasMaxLength(200);
                entity.Property(e => e.CreatedAt).IsRequired();

                entity.HasMany(e => e.ContactInformation)
                      .WithOne(e => e.Contact)
                      .HasForeignKey(e => e.ContactId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            
            modelBuilder.Entity<ContactInfo>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.InfoType).IsRequired();
                entity.Property(e => e.InfoContent).IsRequired().HasMaxLength(500);
                entity.Property(e => e.CreatedAt).IsRequired();
            });
        }
}
