using System;
using System.IO;

namespace SecureUserApp
{
    public static class Logger
    {
        private static readonly string logFile = "app_log.txt";

        public static void Log(string message)
        {
            File.AppendAllText(logFile,
                $"{DateTime.Now} : {message}{Environment.NewLine}");
        }
    }
}
