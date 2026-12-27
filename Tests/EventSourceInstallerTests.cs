using System;
using System.Collections;
using System.Configuration.Install;
using V8SessionCleaner;

internal static class EventSourceInstallerTests
{
    internal static void Run()
    {
        IDictionary state = new Hashtable();
        bool created = false;
        bool deleted = false;
        EventSourceInstaller.EnsureSource(state, () => false, () => "Application", () => created = true);
        Assert(created, "Missing source was not created");
        EventSourceInstaller.RollbackSource(state, () => true, () => "Application", () => deleted = true);
        Assert(deleted, "New source was not removed on rollback");

        state = new Hashtable();
        created = false;
        deleted = false;
        EventSourceInstaller.EnsureSource(state, () => true, () => "application", () => created = true);
        EventSourceInstaller.RollbackSource(state, () => true, () => "Application", () => deleted = true);
        Assert(!created && !deleted, "Existing source must not be changed");

        bool conflict = false;
        try
        {
            EventSourceInstaller.EnsureSource(new Hashtable(), () => true, () => "System", () => created = true);
        }
        catch (InstallException)
        {
            conflict = true;
        }
        Assert(conflict && !created, "A source in another log must be rejected");

        state = new Hashtable();
        EventSourceInstaller.EnsureSource(state, () => false, () => "Application", () => { });
        deleted = false;
        EventSourceInstaller.RollbackSource(state, () => true, () => "System", () => deleted = true);
        Assert(!deleted, "Rollback must not delete a source moved to another log");
        EventSourceInstaller.RollbackSource(null, () => true, () => "Application", () => deleted = true);
        Assert(!deleted, "Rollback with missing state must not delete a source");
    }

    private static void Assert(bool condition, string message)
    {
        if (!condition)
            throw new Exception(message);
    }
}
