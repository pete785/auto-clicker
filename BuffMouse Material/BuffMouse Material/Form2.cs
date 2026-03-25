using MaterialSkin;
using MaterialSkin.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BuffMouse_Material
{
    public partial class Form2 : MaterialForm
    {

        public event EventHandler FormClosedEvent;

        bool record = false;

        public Form2()
        {
            InitializeComponent();
            var materialSkinManager = MaterialSkinManager.Instance;
            materialSkinManager.AddFormToManage(this);
            materialSkinManager.Theme = MaterialSkinManager.Themes.DARK;
            materialSkinManager.ColorScheme = new ColorScheme(Primary.BlueGrey800, Primary.BlueGrey900, Primary.BlueGrey500, Accent.LightBlue200, TextShade.WHITE);
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            materialLabel1.Text = "Current Key: " + Prefs.Default.hotkeydata;

            FormClosedEvent += Form2_FormClosedEvent;
        }

        private void Form2_KeyDown(object sender, KeyEventArgs e)
        {
            if (record)
            {
                Prefs.Default.hotkeydata = e.KeyData.ToString();
                Prefs.Default.hotkey = e.KeyValue;
                Prefs.Default.Save();
                Application.Restart();
            }
        }

        private void materialButton1_Click(object sender, EventArgs e)
        {
            record = !record;
            materialButton1.Enabled = !materialButton1.Enabled;
            materialLabel1.Text = "RECORDING";
        }

        private void Form2_FormClosed(object sender, FormClosedEventArgs e)
        {
            FormClosedEvent?.Invoke(this, EventArgs.Empty);
        }

        private void Form2_FormClosedEvent(object sender, EventArgs e)
        {
            // ... handle the event if needed ...
        }
    }
}
