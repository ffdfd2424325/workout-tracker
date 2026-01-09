using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using WorkoutReminderApp.Core.Interfaces;
using WorkoutReminderApp.Core.Models;

namespace WorkoutReminderApp.Infrastructure.Repositories
{
    public class FileActivityRepository : IActivityRepository
    {
        private readonly string _filePath = "activities.json";

        public void AddActivityRecord(ActivityRecord record)
        {
            var records = GetAllActivityRecords() as List<ActivityRecord> ?? new List<ActivityRecord>();
            records.Add(record);
            File.WriteAllText(_filePath, JsonConvert.SerializeObject(records));
        }

        public IEnumerable<ActivityRecord> GetAllActivityRecords()
        {
            if (!File.Exists(_filePath)) return new List<ActivityRecord>();
            var json = File.ReadAllText(_filePath);
            return JsonConvert.DeserializeObject<List<ActivityRecord>>(json) ?? new List<ActivityRecord>();
        }
    }
}
