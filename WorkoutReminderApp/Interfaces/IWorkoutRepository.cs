using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkoutReminderApp.Core.Models;
namespace WorkoutReminderApp.Core.Interfaces
{
    public interface IWorkoutRepository
    {
        void AddWorkoutRecord(WorkoutRecord record);
        IEnumerable<WorkoutRecord> GetAllWorkoutRecords();
    }
}