using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using WorkoutReminderApp.Core.Interfaces;
using WorkoutReminderApp.Core.Models;

namespace WorkoutReminderApp.Infrastructure.Repositories
{
    public class FileWorkoutRepository : IWorkoutRepository
    {
        private readonly string _filePath = "workouts.json";

        public void AddWorkoutRecord(WorkoutRecord record)
        {
            var records = GetAllWorkoutRecords() as List<WorkoutRecord> ?? new List<WorkoutRecord>();
            records.Add(record);
            File.WriteAllText(_filePath, JsonConvert.SerializeObject(records));
        }

        public IEnumerable<WorkoutRecord> GetAllWorkoutRecords()
        {
            if (!File.Exists(_filePath)) return new List<WorkoutRecord>();
            var json = File.ReadAllText(_filePath);
            return JsonConvert.DeserializeObject<List<WorkoutRecord>>(json) ?? new List<WorkoutRecord>();
        }
    }
}
