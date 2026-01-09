using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace WorkoutReminderApp.Core.Models
{
    public class ActivityRecord
    {
        public DateTime Date { get; set; }
        public string Activity { get; set; }
        public TimeSpan Duration { get; set; }
    }
}