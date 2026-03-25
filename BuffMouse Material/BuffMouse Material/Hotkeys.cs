using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace BuffMouse_Material
{
    internal class Hotkeys
    {

        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, IntPtr wParam, IntPtr lParam);
        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();
        [DllImport("user32.dll")]
        public static extern bool RegisterHotKey(IntPtr hWnd, int id, int fsModifiers, int vk);
        [DllImport("user32.dll")]
        public static extern bool UnregisterHotKey(IntPtr hWnd, int id);
        public static void Init(ComboBox comboBox)
        {
            var hotkeys = new List<string>() { "F6" };
            comboBox.DataSource = hotkeys;
        }

        public static void SetHotKey(string comboBox, IntPtr hWnd, int e)
        {
            UnregisterHotKey(hWnd, 0);
            if (comboBox == "F6")
            {
                RegisterHotKey(hWnd, 0, 0, e);
            }
        }

    }
}
