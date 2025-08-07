using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Management.Automation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace custom_exe_launcher
{
    public partial class SelApp : Form
    {
        string AppsLocation = Properties.Settings.Default.configpath, Apps;
        int isNew = 0;
        public SelApp()
        {
            InitializeComponent();
        }

        private async void SelApp_Load(object sender, EventArgs e)
        {
            Apps = AppsLocation + "\\apps.csv";
            if (!File.Exists(Apps))
            {
                isNew = 1;
                StringBuilder S = new StringBuilder();
                S.Append("(New-Object -Com Shell.Application).NameSpace(\"shell:::{4234d49b-0245-4df3-b780-3893943456e1}\").Items() | Export-Csv -Path ");
                S.Append(AppsLocation);
                S.Append("\\apps.csv -NoTypeInformation");
                string Script = S.ToString();
                PowerShell ps = PowerShell.Create();
                ps.AddScript(Script);
                try { ps.Invoke(); }
                catch (System.Management.Automation.ParseException) { MessageBox.Show("Invalid code!"); }
            }
            await startText();
        }

        private async Task startText()
        {
            MainText.Clear();
            if (isNew == 1)
            {
                string line;
                StreamReader filecontent = new StreamReader(Apps);
                line = filecontent.ReadLine();
                line = filecontent.ReadLine();
                while (line != null)
                {
                    line = line.Remove(0, 42);
                    MainText.AppendText(line);
                    MainText.AppendText(Environment.NewLine);
                    line = filecontent.ReadLine();
                }
                filecontent.Close();
                MainText.Text = MainText.Text.Substring(0, MainText.Text.Length - 3);
                MainText.Text = await Task.Run(() => setText());
                File.Delete(Apps);
                File.AppendAllText(Apps, MainText.Text);
            }
            else
            {
                string line;
                StreamReader filecontent = new StreamReader(Apps);
                line = filecontent.ReadLine();
                while (line != null)
                {
                    MainText.AppendText(line);
                    MainText.AppendText(Environment.NewLine);
                    line = filecontent.ReadLine();
                }
                filecontent.Close();
            }
            isNew = 0;
            MainText.SelectionStart = 0; MainText.ScrollToCaret();
            string temptext, ttext2;
            int pos;
            var listViewItem = new ListViewItem();
            if(MainText.Lines.Length>0)
            for (int i = 0; i <= MainText.Lines.Length; i++)
                {
                    temptext = MainText.Lines[i];
                    if (temptext.Contains("\",\""))
                    {
                        pos = temptext.IndexOf("\",\"")+2;
                        ttext2 = temptext.Substring(pos);
                        temptext = temptext.Substring(1, pos-3);
                        ttext2 = ttext2.Substring(1, ttext2.Length - 2);
                        string[] row = { ttext2 };
                        listViewItem = listView1.Items.Add(temptext);
                        listViewItem.SubItems.AddRange(row);
                    }
                }
        }

        private void GetItem()
        {
            if (listView1.SelectedItems.Count > 0)
            {
                textName.Text = listView1.SelectedItems[0].Text;
                textComm.Text = listView1.SelectedItems[0].SubItems[1].Text;
            }
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void startButton_Click(object sender, EventArgs e)
        {
            StringBuilder S = new StringBuilder();
            S.Append("start \"shell:AppsFolder\\");
            S.Append(textComm.Text);
            S.Append("\"");
            PowerShell ps = PowerShell.Create();
            string Script = S.ToString();
            ps.AddScript(Script);
            try { ps.Invoke(); }
            catch (System.Management.Automation.ParseException) { MessageBox.Show("Invalid code!"); }
        }

        private void textName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode.Equals(Keys.Enter)) listView1.Items.Find(textName.Text, false);
        }

        private void listView1_KeyUp(object sender, KeyEventArgs e) => GetItem();
        private void listView1_Click(object sender, EventArgs e) => GetItem();

        private void listView1_ColumnClick(object sender, ColumnClickEventArgs e)
        {
            if(e.Column == 0)
                if(listView1.Sorting == (SortOrder)1) listView1.Sorting = (SortOrder)2;
                else listView1.Sorting = (SortOrder)1;
        }

        private void listView1_DoubleClick(object sender, EventArgs e) => TestApp();

        private void TestApp()
        {
            if (listView1.SelectedItems.Count > 0)
            {
                textName.Text = listView1.SelectedItems[0].Text;
                textComm.Text = listView1.SelectedItems[0].SubItems[1].Text;
                StringBuilder S = new StringBuilder();
                S.Append("start \"shell:AppsFolder\\");
                S.Append(textComm.Text);
                S.Append("\"");
                PowerShell ps = PowerShell.Create();
                string Script = S.ToString();
                ps.AddScript(Script);
                try { ps.Invoke(); }
                catch (System.Management.Automation.ParseException) { MessageBox.Show("Invalid code!"); }
            }
        }

        private void listView1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode.Equals(Keys.Enter)) TestApp();
        }

        private string setText()
        {
            int pos, i;
            string text = MainText.Text;
            for (i = 0; i < text.Length - 1; i++)
                if (i >= 0 && text[i] == ',' && text[i + 1] == ',')
                {
                    pos = i;
                    while (text[pos] != '\r' && pos < text.Length - 1) pos++;
                    pos -= i;
                    text = text.Remove(i, pos);
                    //MessageBox.Show("yes," + MainText.Text.Length + " " + i);
                    i -= pos;
                }
            return text;
        }
    }
}
