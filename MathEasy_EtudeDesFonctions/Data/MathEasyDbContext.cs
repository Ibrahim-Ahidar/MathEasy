using MathEasy_EtudeDesFonctions.Models;
using Microsoft.EntityFrameworkCore;

namespace MathEasy_EtudeDesFonctions.Data;

public class MathEasyDbContext(DbContextOptions<MathEasyDbContext> options) : DbContext(options)
{
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Chapter> Chapters => Set<Chapter>();
    public DbSet<Exercise> Exercises => Set<Exercise>();
    public DbSet<Attempt> Attempts => Set<Attempt>();
    public DbSet<StudentAnswer> StudentAnswers => Set<StudentAnswer>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Student>(student =>
        {
            student.Property(s => s.FirstName).HasMaxLength(100);
            student.Property(s => s.LastName).HasMaxLength(100);
            student.Property(s => s.Email).HasMaxLength(256);
            student.HasIndex(s => s.Email).IsUnique();
        });

        modelBuilder.Entity<Chapter>(chapter =>
        {
            chapter.Property(c => c.Title).HasMaxLength(150);
            chapter.Property(c => c.Description).HasMaxLength(500);
            chapter.HasIndex(c => c.Title).IsUnique();
        });

        modelBuilder.Entity<Exercise>(exercise =>
        {
            exercise.Property(e => e.Statement).HasMaxLength(500);
            exercise.Property(e => e.CorrectAnswer).HasMaxLength(100);
            exercise.Property(e => e.Explanation).HasMaxLength(1000);
            exercise.Property(e => e.Points).HasPrecision(5, 2);
            exercise.HasOne(e => e.Chapter).WithMany(c => c.Exercises)
                .HasForeignKey(e => e.ChapterId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Attempt>(attempt =>
        {
            attempt.Property(a => a.Score).HasPrecision(6, 2);
            attempt.HasOne(a => a.Student).WithMany(s => s.Attempts)
                .HasForeignKey(a => a.StudentId).OnDelete(DeleteBehavior.Cascade);
            attempt.HasOne(a => a.Chapter).WithMany(c => c.Attempts)
                .HasForeignKey(a => a.ChapterId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<StudentAnswer>(answer =>
        {
            answer.Property(a => a.Answer).HasMaxLength(200);
            answer.HasIndex(a => new { a.AttemptId, a.ExerciseId }).IsUnique();
            answer.HasOne(a => a.Attempt).WithMany(a => a.Answers)
                .HasForeignKey(a => a.AttemptId).OnDelete(DeleteBehavior.Cascade);
            answer.HasOne(a => a.Exercise).WithMany()
                .HasForeignKey(a => a.ExerciseId).OnDelete(DeleteBehavior.Restrict);
        });

        SeedData.Apply(modelBuilder);
    }
}
