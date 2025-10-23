using System;

namespace OscGeneratorProject.Utils
{
    public interface ILogger
    {
        void LogInformation(string message);
        void LogError(Exception ex, string message);
        void LogDebug(string message);
        void LogWarning(string message);
    }
}