using System;
using System.Drawing;

namespace PacketHandlerFramework.Drawing {
    /// <summary>
    /// Central place to gate System.Drawing usage on non-Windows platforms.
    /// </summary>
    internal static class DrawingSupport {
        private static readonly Lazy<bool> isAvailable = new Lazy<bool>(CheckAvailability);
        private static bool warningIssued;

        internal static bool IsAvailable {
            get {
                bool available = isAvailable.Value;
                if (!available && !warningIssued) {
                    warningIssued = true;
                    SharedUtils.Logger.Log("System.Drawing not available on this platform. Image reconstruction is disabled.", SharedUtils.Logger.EventLogEntryType.Warning);
                }
                return available;
            }
        }

        private static bool CheckAvailability() {
            try {
                if (OperatingSystem.IsWindows())
                    return true;

                string? env = Environment.GetEnvironmentVariable("SYSTEM_DRAWING_ENABLE_WINDOWS_COMPAT");
                if (!string.IsNullOrEmpty(env) && (env.Equals("1") || env.Equals("true", StringComparison.OrdinalIgnoreCase)))
                    return true;

                using var bmp = new Bitmap(1, 1);
                bmp.SetPixel(0, 0, Color.Black);
                return true;
            }
            catch (PlatformNotSupportedException) {
                return false;
            }
            catch {
                return false;
            }
        }
    }
}
