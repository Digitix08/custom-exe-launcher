using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace custom_exe_launcher
{
    public partial class Tile1 : UserControl
    {
        public int id;
        string extraargs = "";
        public Tile1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Main MAIN = this.ParentForm as Main;
            if (MAIN != null)
            {
                MAIN.changetab(id);
                MAIN.LoadData();
            }
        }
        private void textBox3_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode.Equals(Keys.Enter))
            {
                e.SuppressKeyPress = true;
            }
        }

        private void UserControl1_Load(object sender, EventArgs e)
        {
            if (id < 1) id = 1;
            string values = Conf.LoadConfFile(id);
            exepath.Text = values.Substring(0, values.IndexOf(" , "));
            values = values.Substring(values.IndexOf(" , ") + 3);
            appname.Text = values.Substring(0, values.IndexOf(" , "));
            values = values.Substring(values.IndexOf(" , ") + 3);
            extraargs = values;
            if (exepath.Text != null && exepath.Text != "" && File.Exists(exepath.Text))
                pictureBox1.Image = Icon.ExtractAssociatedIcon(exepath.Text).ToBitmap();
            else run.Enabled = false;
        }

        private void run_Click(object sender, EventArgs e)
        {
            ProcessStartInfo startInfo = new ProcessStartInfo();
            startInfo.FileName = exepath.Text;
            startInfo.Arguments = extraargs;
            try
            {
                Process.Start(startInfo);
            }
            catch (System.ComponentModel.Win32Exception) { MessageBox.Show("The provided EXE does not work on this version of Windows!", "Invalid EXE!"); }
        }
    }
}
