using Microsoft.EntityFrameworkCore;
using Skill_Schedule_API.Infra.Models;

namespace Skill_Schedule_API.Infra.Contexts;

internal class DatabaseContext : DbContext
{
    public DatabaseContext(DbContextOptions<DatabaseContext> options) : base(options)
    {
    }

    public DbSet<ProjectModel> Projects { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        _ = modelBuilder.Entity<ProjectModel>(entity =>
        {
            _ = entity.ToTable("Projects");

            _ = entity.HasKey(p => p.IdProject);

            _ = entity.Property(p => p.IdProject)
                .HasColumnName("id_project")
                .ValueGeneratedOnAdd();

            _ = entity.Property(p => p.Technologies)
                .HasColumnName("technologies")
                .HasColumnType("text[]")
                .IsRequired();

            _ = entity.Property(p => p.Priority)
                .HasColumnName("priority")
                .IsRequired();

            _ = entity.Property(p => p.Status)
                .HasColumnName("status")
                .HasColumnType("text[]")
                .IsRequired();

            _ = entity.Property(p => p.Description)
                .HasColumnName("description")
                .HasMaxLength(255);

            _ = entity.Property(p => p.InitialDate)
                .HasColumnName("initial_date")
                .IsRequired();

            _ = entity.Property(p => p.Deadline)
                .HasColumnName("deadline");

            _ = entity.Property(p => p.Tags)
                .HasColumnName("tags")
                .HasColumnType("text[]")
                .IsRequired();

            _ = entity.Property(p => p.MinutesByWeek)
                .HasColumnName("minutes_by_week")
                .IsRequired();

            _ = entity.Property(p => p.Name)
                .HasColumnName("name")
                .HasMaxLength(255)
                .IsRequired();
        });
    }
}

