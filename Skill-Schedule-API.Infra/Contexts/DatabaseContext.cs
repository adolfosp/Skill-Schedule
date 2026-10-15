using Microsoft.EntityFrameworkCore;
using SkillScheduleAPI.Application.Projects.Models;

namespace SkillScheduleAPI.Infra.Contexts;

internal class DatabaseContext(DbContextOptions<DatabaseContext> options) : DbContext(options)
{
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

            _ = entity.Property(p => p.CreatedAt)
                .HasColumnName("created_at")
                .IsRequired();

            _ = entity.Property(p => p.UpdatedAt)
                .HasColumnName("updated_at")
                .IsRequired();

            _ = entity.Property(p => p.Active)
                .HasColumnName("active")
                .IsRequired();

            // Soft-deleted projects are hidden from every query.
            _ = entity.HasQueryFilter(p => p.Active);
        });
    }
}

