using Serilog;
using System;
using System.Diagnostics;

namespace Informa.Insights.SearchApi.Diagnostics
{
    /// <summary>
    /// Used to wrap a block of code with timing data.
    /// Usage:
    /// <code>using(var timingLogger = TimingLogger.NewTiming())</code>
    /// </summary>
    public class TimingLogger : IDisposable
    {

        private readonly string _action;

        private readonly Stopwatch _stopwatch;

        TimingLogger(string action)
        {
            _action = action;
            _stopwatch = new Stopwatch();
        }

        public static TimingLogger NewTiming(string action)
        {
            var timingLogger = new TimingLogger(action);
            Log.Debug($"Starting {action}");
            timingLogger._stopwatch.Start();
            return timingLogger;
        }


        #region IDisposable Support
        private bool disposedValue = false; // To detect redundant calls

        protected virtual void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                if (disposing)
                {
                    _stopwatch.Stop();
                    Log.Information($"Completed Action={_action}, Elapsed={_stopwatch.Elapsed}");
                }

                disposedValue = true;
            }
        }

        // This code added to correctly implement the disposable pattern.
        public void Dispose()
        {
            // Do not change this code. Put cleanup code in Dispose(bool disposing) above.
            Dispose(true);
        }
        #endregion
    }
}
