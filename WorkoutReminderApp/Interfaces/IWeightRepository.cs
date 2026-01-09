using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkoutReminderApp.Core.Models;
namespace WorkoutReminderApp.Core.Interfaces
{
    public interface IWeightRepository
    {
        void AddWeightRecord(WeightRecord record);
        IEnumerable<WeightRecord> GetAllWeightRecords();
    }
}