using System;
using Microsoft.EntityFrameworkCore;
using WorkoutReminderApp.Models;

namespace WorkoutReminderApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Workout> Workouts { get; set; }
        public DbSet<Activity> Activities { get; set; }
        public DbSet<Weight> Weights { get; set; }

        public DbSet<Reminder> Reminders { get; set; }
        


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql("Host=localhost;Database=WorkoutReminderDB;Username=postgres;Password=Qwerty00");
        }
    }
}
