using System;

namespace RaidCalloutPrompter.Models
{
    public class RaidEvent
    {
        public TimeSpan Timestamp { get; set; }
        public string Name { get; set; } = string.Empty;

        public RaidEvent(TimeSpan timestamp, string name)
        {
            Timestamp = timestamp;
            Name = name;
        }
    }
}