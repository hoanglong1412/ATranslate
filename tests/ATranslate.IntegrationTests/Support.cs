using System.Runtime.ExceptionServices;

namespace ATranslate.IntegrationTests;

internal static class Support
{
    /// <summary>Runs code on a single-threaded apartment thread, which windows and the clipboard need.</summary>
    public static void OnUiThread(Action action)
    {
        Exception? failure = null;
        var thread = new Thread(() =>
        {
            try
            {
                action();
            }
            catch (Exception e)
            {
                failure = e;
            }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();
        if (failure is not null)
        {
            ExceptionDispatchInfo.Throw(failure);
        }
    }

    public static string TemporaryFolder() => Directory.CreateTempSubdirectory("atranslate-test-").FullName;

    /// <summary>Where screenshots and rendered pictures are written for review.</summary>
    public static string Pictures()
    {
        var folder = Environment.GetEnvironmentVariable("ATRANSLATE_SHOTS")
            ?? Path.Combine(AppContext.BaseDirectory, "pictures");
        return Directory.CreateDirectory(folder).FullName;
    }
}
