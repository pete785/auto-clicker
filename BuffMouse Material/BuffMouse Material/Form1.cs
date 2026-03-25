using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MaterialSkin;
using MaterialSkin.Controls;
using System.Threading;
using System.Windows.Input;
using System.Windows;
using System.Drawing.Text;

namespace BuffMouse_Material
{
    public partial class Form1 : MaterialForm
    {

        public static string Hotkey;

        public Form1()
        {
            InitializeComponent();
            SetHotKey(Handle);
            var materialSkinManager = MaterialSkinManager.Instance;
            materialSkinManager.AddFormToManage(this);
            materialSkinManager.Theme = MaterialSkinManager.Themes.DARK;
            materialSkinManager.ColorScheme = new ColorScheme(Primary.BlueGrey800, Primary.BlueGrey900, Primary.BlueGrey500, Accent.LightBlue200, TextShade.WHITE);
        }

        public static void SetHotKey(IntPtr hWnd)
        {
            Hotkeys.SetHotKey("F6", hWnd, Prefs.Default.hotkey);
        }

        bool stop = true;

        protected override void WndProc(ref Message hotkey)
        {
            bool Visible = this.Visible;
            base.WndProc(ref hotkey);

            if (Visible && hotkey.Msg == 0x0312)
            {
                if (stop == true)
                {
                    materialButton1.Enabled = false;
                    materialButton2.Enabled = true;
                    ToggleClicker();
                }
                else if (stop == false)
                {
                    materialButton1.Enabled = true;
                    materialButton2.Enabled = false;
                    ToggleClicker();
                }
            }
        }

        [DllImport("user32.dll")]
        static extern void mouse_event(int dwFlags, int dx, int dy, int dwdata, int dwextrainfo);
        public enum mouseeventflags
        {
            LeftDown = 2,
            LeftUp = 4,
        }
        public void leftclick(Point p)
        {
            mouse_event((int)(mouseeventflags.LeftDown), p.X, p.Y, 0, 0);
            mouse_event((int)(mouseeventflags.LeftUp), p.X, p.Y, 0, 0);
        }
        public void ToggleClicker()
        {
            stop = (stop) ? false : true;
            if (materialTextBox1.Text == "")
            {
                materialTextBox1.Text = "100";
            }
            if (materialTextBox2.Text == "")
            {
                materialTextBox2.Text = "0";
            }
            if (materialTextBox3.Text == "")
            {
                materialTextBox3.Text = "0";
            }
            if (int.Parse(materialTextBox1.Text) + int.Parse(materialTextBox2.Text) * 1000 + int.Parse(materialTextBox3.Text) * 60000 == 0)
            {
                materialTextBox1.Text = "100";
            }
            timer1.Interval = int.Parse(materialTextBox1.Text) + int.Parse(materialTextBox2.Text) * 1000 + int.Parse(materialTextBox3.Text) * 60000;
            materialTextBox1.Enabled = !materialTextBox1.Enabled;
            materialTextBox2.Enabled = !materialTextBox2.Enabled;
            materialTextBox3.Enabled = !materialTextBox3.Enabled;
            materialButton3.Enabled = !materialButton3.Enabled;
            timer1.Enabled = true;
            if (!stop) timer1.Start();
            if (stop) timer1.Stop();
        }

        private void materialButton1_Click_1(object sender, EventArgs e)
        {
            materialButton1.Enabled = false;
            materialButton2.Enabled = true;
            ToggleClicker();
        }

        private void materialTextBox1_TextChanged(object sender, EventArgs e)
        {
            int number;
            if (!int.TryParse(materialTextBox1.Text, out number))
            {
                materialTextBox1.Text = "";
            }
            else if (int.Parse(materialTextBox1.Text) > 1000)
            {
                materialTextBox1.Text = "1000";
            }
        }

        private void materialTextBox2_TextChanged(object sender, EventArgs e)
        {
            int number;
            if (!int.TryParse(materialTextBox2.Text, out number))
            {
                materialTextBox2.Text = "";
            }
            else if (int.Parse(materialTextBox2.Text) > 60)
            {
                materialTextBox2.Text = "60";
            }
        }

        private void materialTextBox3_TextChanged(object sender, EventArgs e)
        {
            int number;
            if (!int.TryParse(materialTextBox3.Text, out number))
            {
                materialTextBox3.Text = "";
            }
            else if (int.Parse(materialTextBox3.Text) > 24)
            {
                materialTextBox3.Text = "24";
            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }


        private void materialButton2_Click(object sender, EventArgs e)
        {
            materialButton1.Enabled = true;
            materialButton2.Enabled = false;
            ToggleClicker();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            leftclick(new Point(MousePosition.X, MousePosition.Y));
        }

        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {

        }

        private void materialButton3_Click(object sender, EventArgs e)
        {

        }

        private void materialLabel1_Click(object sender, EventArgs e)
        {

        }

        private void materialButton3_Click_2(object sender, EventArgs e)
        {
            materialButton3.Enabled = false;
            var settingForm = new Form2();
            settingForm.FormClosedEvent += Form2_FormClosedEvent;
            settingForm.Show();
        }

        private void Form2_FormClosedEvent(object sender, EventArgs e)
        {
            // Enable the button when Form2 is closed
            materialButton3.Enabled = true;
        }
    }
} 
