using System.Runtime.InteropServices;
using Windows.Win32;
using Windows.Win32.UI.WindowsAndMessaging;
using Windows.Win32.Foundation;
using System.Diagnostics;

namespace Codepic.StarCitizen.Mfd.Server.Services.Platform
{
    public class Class1
    {
        const uint WM_KEYDOWN = 0x0100;
        const uint WM_KEYUP = 0x0101;

        const int VK_ESC = 0x1B;
        const int VK_X = 0x58;
        public const uint VK_SPACE = 0x20;

        const int SW_RESTORE = 9;

        //public static void SendKeyPress(IntPtr hWnd, Keys key)
        //{
        //    PostMessage(hWnd, WM_KEYDOWN, (IntPtr)key, IntPtr.Zero);
        //    Thread.Sleep(100); // Small delay to simulate key press duration
        //    PostMessage(hWnd, WM_KEYUP, (IntPtr)key, IntPtr.Zero);
        //}
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Interoperability", "CA1416:Validate platform compatibility", Justification = "<Pending>")]
        public static void Blah()
        {
            var hWnd = PInvoke.FindWindow(null, "Star Citizen ");
            if (hWnd != IntPtr.Zero)
            {
                // Restore and set the window to the foreground
                PInvoke.ShowWindow(hWnd, SHOW_WINDOW_CMD.SW_RESTORE);
                PInvoke.SetForegroundWindow(hWnd);
                Thread.Sleep(5000);

                var retKd = PInvoke.PostMessage(hWnd, WM_KEYDOWN, VK_SPACE, IntPtr.Zero);
                Thread.Sleep(100); // Small delay to simulate key press duration
                var retKu = PInvoke.PostMessage(hWnd, WM_KEYUP, VK_SPACE, IntPtr.Zero);
            }
        }
    }
}
