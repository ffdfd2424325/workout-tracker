using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkoutReminderApp.Models
{
    public class Workout
    {
        public int Id { get; set; }
        public string Type { get; set; }
        public TimeSpan Duration { get; set; }
        public DateTime Date { get; set; }
    }
}

    public class Activity
{
    public int Id { get; set; }
    public string Type { get; set; }
    public TimeSpan Duration { get; set; }
    public DateTime Date { get; set; }
}

public class Weight
{
    public int Id { get; set; }
    public decimal Value { get; set; }
    public DateTime Date { get; set; }
}
public class Reminder
{
    public int Id { get; set; }
    public string Title { get; set; }
    public DateTime ReminderDateTime { get; set; }
}