using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using WorkoutReminderApp.Core.Interfaces;
using WorkoutReminderApp.Core.Models;

namespace WorkoutReminderApp.Infrastructure.Repositories
{
    public class FileWeightRepository : IWeightRepository
    {
        private readonly string _filePath = "weights.json";

        public void AddWeightRecord(WeightRecord record)
        {
            var records = GetAllWeightRecords() as List<WeightRecord> ?? new List<WeightRecord>();
            records.Add(record);
            File.WriteAllText(_filePath, JsonConvert.SerializeObject(records));
        }

        public IEnumerable<WeightRecord> GetAllWeightRecords()
        {
            if (!File.Exists(_filePath)) return new List<WeightRecord>();
            var json = File.ReadAllText(_filePath);
            return JsonConvert.DeserializeObject<List<WeightRecord>>(json) ?? new List<WeightRecord>();
        }
    }
}
