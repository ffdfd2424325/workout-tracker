using System;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace WorkoutReminderApp.Services
{
    public class TimeService
    {
        private static readonly HttpClient client = new HttpClient();

        public async Task<DateTime> GetCurrentTimeAsync(string timezone)
        {
            string url = $"https://worldtimeapi.org/api/timezone/{timezone}";
            var response = await client.GetStringAsync(url);
            var timeResponse = JsonConvert.DeserializeObject<TimeResponse>(response);

            return DateTime.Parse(timeResponse.DateTime);
        }
    }

    public class TimeResponse
    {
        [JsonProperty("datetime")]
        public string DateTime { get; set; }
    }
}
