namespace ATranslate.Infrastructure.Windows;

public interface IElevationDetector
{
    /// <summary>True when the focused app runs as administrator and ATranslate does not.</summary>
    bool IsFocusedAppOutOfReach();
}

public sealed class ElevationDetector : IElevationDetector
{
    private const uint QueryLimitedInformation = 0x1000;  // PROCESS_QUERY_LIMITED_INFORMATION
    private const uint TokenQuery = 0x0008;               // TOKEN_QUERY
    private const int TokenElevation = 20;                // TOKEN_INFORMATION_CLASS.TokenElevation

    public bool IsFocusedAppOutOfReach()
    {
        if (Environment.IsPrivilegedProcess)
        {
            return false;
        }

        var window = NativeMethods.GetForegroundWindow();
        if (window == IntPtr.Zero || NativeMethods.GetWindowThreadProcessId(window, out var processId) == 0)
        {
            return false;
        }

        return IsElevated(processId);
    }

    // A process we may not even inspect is treated as running with more rights than ours.
    private static bool IsElevated(uint processId)
    {
        var process = NativeMethods.OpenProcess(QueryLimitedInformation, false, processId);
        if (process == IntPtr.Zero)
        {
            return true;
        }

        try
        {
            if (!NativeMethods.OpenProcessToken(process, TokenQuery, out var token))
            {
                return true;
            }

            try
            {
                return NativeMethods.GetTokenInformation(token, TokenElevation, out var elevated, sizeof(int), out _)
                    && elevated != 0;
            }
            finally
            {
                NativeMethods.CloseHandle(token);
            }
        }
        finally
        {
            NativeMethods.CloseHandle(process);
        }
    }
}
