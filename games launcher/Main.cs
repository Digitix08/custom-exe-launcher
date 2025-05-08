using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Management.Automation;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace custom_exe_launcher
{
    public partial class Main : Form
    {
        string extraargs = "";
        int id = 1;
        public Main()
        {
            InitializeComponent();
            this.labelProductName.Text = AssemblyProduct;
            this.labelVersion.Text = String.Format("Version {0}", AssemblyVersion);
            this.labelCopyright.Text = AssemblyCopyright;
            this.labelCompanyName.Text = AssemblyCompany;
            this.textBoxDescription.Text = AssemblyDescription;
        }

        #region Assembly Attribute Accessors

        public string AssemblyTitle
        {
            get
            {
                object[] attributes = Assembly.GetExecutingAssembly().GetCustomAttributes(typeof(AssemblyTitleAttribute), false);
                if (attributes.Length > 0)
                {
                    AssemblyTitleAttribute titleAttribute = (AssemblyTitleAttribute)attributes[0];
                    if (titleAttribute.Title != "")
                    {
                        return titleAttribute.Title;
                    }
                }
                return System.IO.Path.GetFileNameWithoutExtension(Assembly.GetExecutingAssembly().CodeBase);
            }
        }

        public string AssemblyVersion
        {
            get
            {
                return Assembly.GetExecutingAssembly().GetName().Version.ToString();
            }
        }

        public string AssemblyDescription
        {
            get
            {
                object[] attributes = Assembly.GetExecutingAssembly().GetCustomAttributes(typeof(AssemblyDescriptionAttribute), false);
                if (attributes.Length == 0)
                {
                    return "";
                }
                return ((AssemblyDescriptionAttribute)attributes[0]).Description;
            }
        }

        public string AssemblyProduct
        {
            get
            {
                object[] attributes = Assembly.GetExecutingAssembly().GetCustomAttributes(typeof(AssemblyProductAttribute), false);
                if (attributes.Length == 0)
                {
                    return "";
                }
                return ((AssemblyProductAttribute)attributes[0]).Product;
            }
        }

        public string AssemblyCopyright
        {
            get
            {
                object[] attributes = Assembly.GetExecutingAssembly().GetCustomAttributes(typeof(AssemblyCopyrightAttribute), false);
                if (attributes.Length == 0)
                {
                    return "";
                }
                return ((AssemblyCopyrightAttribute)attributes[0]).Copyright;
            }
        }

        public string AssemblyCompany
        {
            get
            {
                object[] attributes = Assembly.GetExecutingAssembly().GetCustomAttributes(typeof(AssemblyCompanyAttribute), false);
                if (attributes.Length == 0)
                {
                    return "";
                }
                return ((AssemblyCompanyAttribute)attributes[0]).Company;
            }
        }
        #endregion

        private void Form1_Load(object sender, EventArgs e)
        {
            FormLoad();
        }

        private void FormLoad()
        {
            int nr = Properties.Settings.Default.nrconfigs;
            for (int i = 1; i <= nr; i++)
            {
                tableLayoutPanel3.RowCount = tableLayoutPanel3.RowCount++;
                tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 82F));
                tableLayoutPanel3.Controls.Add(new Tile1() { id = i , Dock = DockStyle.Fill, Tag = "autogen"});
            }
        }

        private void RemoveAutogen()
        {
            while (tableLayoutPanel3.Controls.Count > 0)
            {
                tableLayoutPanel3.Controls[0].Dispose();
            }
        }
        public void changetab(int id2)
        {
            tabControl1.SelectedTab = modifyprop;
            id = id2;
        }

        private void setup_Click(object sender, EventArgs e)
        {
            panel1.Visible = true;
        }

        private void modifyno_Click(object sender, EventArgs e)
        {
            DialogResult sure = MessageBox.Show("Do you want to cancel changes?", "Are you sure?", MessageBoxButtons.YesNo);
            if (sure == DialogResult.Yes) panel1.Visible = false;
        }

        private void modifyyes_Click(object sender, EventArgs e)
        {
            string extraargs = textBox3.Text;
            if (extraargs == null) extraargs = "";
            panel1.Visible = false;
            Conf.SaveConfFile(id, textBox1.Text, textBox2.Text, extraargs);
            LoadData();
        }

        private void openfile_Click(object sender, EventArgs e)
        {
            OpenFileDialog exesearch = new OpenFileDialog
            {
                Title = "Open file...",
                InitialDirectory = "%homedir%",
                Filter = "All files (*.*)|*.*|Executable files (*.exe)|*.exe; *.bat; *.com",
                FilterIndex = 2,
                RestoreDirectory = true
            };
            if (exesearch.ShowDialog() == DialogResult.OK)
            {
                textBox1.Text = exesearch.FileName;
            }
        }

        private void autogen_Click(object sender, EventArgs e)
        {
            string path = textBox1.Text;
            string filename = Path.GetFileName(path);
            if (filename.Length > 4)
            {
                filename = filename.Substring(0, filename.Length - 4);
                textBox2.Text = filename;
            }
        }

        private void textBox3_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode.Equals(Keys.Enter))
            {
                e.SuppressKeyPress = true;
            }
        }
        private void modifyprop_Enter(object sender, EventArgs e)
        {
            pictureBox1.Image = Properties.Resources.exe;
            LoadData();
        }

        public void LoadData()
        {
            string values = Conf.LoadConfFile(id);
            exepath.Text = values.Substring(0, values.IndexOf(" , "));
            textBox1.Text = exepath.Text;
            values = values.Substring(values.IndexOf(" , ") + 3);
            appname.Text = values.Substring(0, values.IndexOf(" , "));
            textBox2.Text = appname.Text;
            values = values.Substring(values.IndexOf(" , ") + 3);
            extraargs = values;
            textBox3.Text = extraargs;
            if (exepath.Text != null && exepath.Text != "" && File.Exists(exepath.Text))
                pictureBox1.Image = Icon.ExtractAssociatedIcon(exepath.Text).ToBitmap();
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

        private void newconfig_Click(object sender, EventArgs e)
        {
            Properties.Settings.Default.nrconfigs++;
            Properties.Settings.Default.Save();
            LoadData();
            RemoveAutogen();
            FormLoad();
        }

        private void tabControl1_Click(object sender, EventArgs e)
        {
            LoadData();
            RemoveAutogen();
            FormLoad();
        }

        private void eraseconfig_Click(object sender, EventArgs e)
        {
            if (Properties.Settings.Default.nrconfigs >= 2) {
                Conf.EraseLine(Properties.Settings.Default.nrconfigs);
                Properties.Settings.Default.nrconfigs--; 
            }
            Properties.Settings.Default.Save();
            RemoveAutogen();
            FormLoad();
        }

        private void OptionPage_Enter(object sender, EventArgs e)
        {
            ConfFilePath.Text = Properties.Settings.Default.configpath;
            ConfigNrSelect.Value = Properties.Settings.Default.nrconfigs;
        }

        private string FolderSelect()
        {
            using (var fbd = new FolderBrowserDialog())
            {
                DialogResult result = fbd.ShowDialog();
                if (result == DialogResult.OK)
                    return Convert.ToString(fbd.SelectedPath);
                else return "0";
            }
        }
        private void browse_Click(object sender, EventArgs e)
        {
            string folder = FolderSelect();
            if (folder != null && folder != "0")
                ConfFilePath.Text = folder;
        }

        private void cancel_Click(object sender, EventArgs e)
        {
            DialogResult sure = MessageBox.Show("Do you want to cancel changes?", "Are you sure?", MessageBoxButtons.YesNo);
            if (sure == DialogResult.Yes) tabControl1.SelectedIndex = 0;
        }

        private void save_Click(object sender, EventArgs e)
        {
            int oldnr = Properties.Settings.Default.nrconfigs;
            Properties.Settings.Default.nrconfigs = (int)ConfigNrSelect.Value;
            Properties.Settings.Default.configpath = ConfFilePath.Text;
            Properties.Settings.Default.Save();
            if(Properties.Settings.Default.nrconfigs < oldnr)
            {
                for(int i = oldnr; i> Properties.Settings.Default.nrconfigs; i--)
                {
                    Conf.EraseLine(i);
                }
            }
        }

        private void browseForFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog exesearch = new OpenFileDialog
            {
                Title = "Open file...",
                InitialDirectory = "%homedir%",
                Filter = "All files (*.*)|*.*|Executable files (*.exe)|*.exe; *.bat; *.com",
                FilterIndex = 2,
                RestoreDirectory = true
            };
            if (exesearch.ShowDialog() == DialogResult.OK)
            {
                textBox1.Text = exesearch.FileName;
            }
        }
        private void selectyAppToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SelApp nou = new SelApp();
            nou.Show();
            
            /*
            OpenFileDialog exesearch = new OpenFileDialog
            {
                Title = "Open file...",
                InitialDirectory = "{4234d49b-0245-4df3-b780-3893943456e1}",
                Filter = "All files (*.*)|*.*",
                FilterIndex = 1,
                RestoreDirectory = true
            };
            if (exesearch.ShowDialog() == DialogResult.OK)
            {
                textBox1.Text = exesearch.FileName;
            }*/
        }
    }
}
