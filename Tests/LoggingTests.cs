using System;
using System.Diagnostics;
using System.IO;
using V8SessionCleaner;

internal static class LoggingTests
{
    private static void Assert(bool condition, string message)
    {
        if (!condition)
            throw new Exception(message);
    }

    private static void Main()
    {
        EventSourceInstallerTests.Run();
        bool fallbackCalled = false;
        var goodEvent = new AppLog((message, type) => { }, message => fallbackCalled = true, null);
        goodEvent.WriteEntry("ok", EventLogEntryType.Information);
        Assert(!fallbackCalled && goodEvent.FailedWrites == 0, "Event Log success");

        string fallbackEntry = null;
        var fallback = new AppLog((message, type) => { throw new IOException("event failure"); },
            message => fallbackEntry = message, null);
        fallback.WriteEntry("original session error", EventLogEntryType.Error);
        Assert(fallbackEntry.Contains("original session error") && fallbackEntry.Contains("event failure"),
            "Fallback must preserve the original error and Event Log failure");
        Assert(fallback.FailedWrites == 0, "Fallback success must not be a failed write");

        string reported = null;
        var failed = new AppLog((message, type) => { throw new IOException("event failure"); },
            message => { throw new UnauthorizedAccessException("file failure"); }, message => reported = message);
        failed.WriteEntry("server and session", EventLogEntryType.Error);
        Assert(failed.FailedWrites == 1 && reported.Contains("server and session") &&
            reported.Contains("event failure") && reported.Contains("file failure"), "Both logs failed");
        failed.WriteEntry("another session", EventLogEntryType.Error);
        Assert(failed.FailedWrites == 2 && failed.Failures[0].Contains("server and session") &&
            failed.Failures[1].Contains("another session"), "All failed entries must remain available");

        var failedReporter = new AppLog((message, type) => { throw new IOException("event failure"); },
            message => { throw new IOException("file failure"); }, message => { throw new IOException("stderr failure"); });
        failedReporter.WriteEntry("original", EventLogEntryType.Error);
        Assert(failedReporter.FailedWrites == 1, "Unavailable stderr must not hide logging failure");

        string directory = Path.Combine(Path.GetTempPath(), "V8SessionCleanerTests-" + Guid.NewGuid().ToString("N"));
        try
        {
            var fileLog = new AppLog((message, type) => { throw new IOException("event failure"); },
                entry => AppLog.WriteFallback(entry, directory), null);
            for (int i = 0; i < 50; i++)
                fileLog.WriteEntry("entry " + i + " " + new string('x', 31900), EventLogEntryType.Error);
            string path = Path.Combine(directory, "V8SessionCleaner.log");
            Assert(fileLog.FailedWrites == 0 && File.Exists(path) && File.Exists(path + ".1"), "File rotation");
            Assert(new FileInfo(path).Length <= 1024 * 1024 && new FileInfo(path + ".1").Length <= 1024 * 1024,
                "Rotated files exceed the size limit");
            Assert(File.ReadAllText(path).Contains("entry 49"), "Latest entry is missing");
        }
        finally
        {
            if (Directory.Exists(directory))
                Directory.Delete(directory, true);
        }
        Console.WriteLine("Logging checks passed.");
    }
}
