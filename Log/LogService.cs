using System.Collections.Concurrent;

namespace OnlineMarketplace.Core.Log
{
    public class LogService
    {
        private readonly ConcurrentBag<LogFile> _logs = new();

        public IEnumerable<LogFile> Logs => _logs;

        public void Add(LogFile log)
        {
            _logs.Add(log);
        }
    }
}
