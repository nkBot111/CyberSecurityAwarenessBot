using System;
using System.Collections.Generic;
using CyberSecurityAwarenessBotGUI.Models;

namespace CyberSecurityAwarenessBotGUI.Services
{
    public class ActivityLogger
    {
        private List<LogEntry> logs = new List<LogEntry>();

        public void AddLog(string action)
        {
            logs.Add(new LogEntry
            {
                Time = DateTime.Now,
                Action = action
            });
        }

        public List<LogEntry> GetRecentLogs()
        {
            int count = Math.Min(10, logs.Count);

            return logs.GetRange(
                Math.Max(0, logs.Count - count),
                count);
        }
    }
}