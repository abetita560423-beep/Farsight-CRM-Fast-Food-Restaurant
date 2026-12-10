using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;
using Farsight.domain.entities;

namespace Farsight.infrastructure.data
{
    public class MasterCRMDbContext : IdentityDbContext
    {
        public DbSet<Company> Companies => Set<Company>();
        public DbSet<CompanyDatabase> CompanyDatabases => Set<CompanyDatabase>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<AppUser> AppUsers => Set<AppUser>();

        public MasterCRMDbContext(DbContextOptions<MasterCRMDbContext> options)
            : base(options) { }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Company>(entity =>
            {
                entity.HasKey(x => x.CompanyId);

                entity.Property(x => x.CompanyCode)
                    .HasMaxLength(50)
                    .IsRequired();

                entity.Property(x => x.CompanyName)
                    .HasMaxLength(200)
                    .IsRequired();

                entity.HasIndex(x => x.CompanyCode)
                    .IsUnique();


            });

            builder.Entity<Order>(entity =>
            {
                entity.HasKey(x => x.OrderId);

                entity.Property(x => x.OrderCode)
                    .HasMaxLength(50)
                    .IsRequired();
                
                entity.Property(x => x.OrderName)
                    .HasMaxLength(200)
                    .IsRequired();

                entity.HasOne(x => x.Company)
                    .WithMany(c => c.Orders)
                    .HasForeignKey(x => x.CompanyId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(x => new { x.CompanyId, x.OrderCode })
                    .IsUnique();
            });

            builder.Entity<CompanyDatabase>(entity =>
            {
                entity.HasKey(x => x.CompanyDatabaseId);

                entity.Property(x => x.ServerName)
                    .HasMaxLength(200)
                    .IsRequired();

                entity.Property(x => x.DatabaseName)
                    .HasMaxLength(200)
                    .IsRequired();

                entity.HasOne(x => x.Company)
                    .WithMany()
                    .HasForeignKey(x => x.CompanyId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<AppUser>(entity =>
            {
                entity.HasKey(x => x.UserId);

                entity.HasOne(x => x.Company)
                    .WithMany()
                    .HasForeignKey(x => x.CompanyId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .IsRequired(false);

                entity.HasData(
                    new AppUser
                    {
                        UserId = 1,
                        FullName = "Super Administrator",
                        Email = "superadmin@farsight.com",
                        Password = "Password123!",
                        Role = "SuperAdmin",
                        CompanyId = null,
                        IsActive = true
                    },
                    new AppUser
                    {
                        UserId = 2,
                        FullName = "Company Admin",
                        Email = "admin@farsight.com",
                        Password = "Password123!",
                        Role = "Admin",
                        CompanyId = 1,
                        IsActive = true
                    },
                    new AppUser
                    {
                        UserId = 3,
                        FullName = "Branch Manager",
                        Email = "manager@farsight.com",
                        Password = "Password123!",
                        Role = "Manager",
                        CompanyId = 1,
                        IsActive = true
                    },
                    new AppUser
                    {
                        UserId = 4,
                        FullName = "Counter Staff",
                        Email = "staff@farsight.com",
                        Password = "Password123!",
                        Role = "Staff",
                        CompanyId = 1,
                        IsActive = true
                    }
                );
            });
        }
    }
}