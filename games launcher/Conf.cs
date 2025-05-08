using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace custom_exe_launcher
{
    class Conf
    {
        public static string path = Properties.Settings.Default.configpath;
        public static void IsConfFile(){
            if(path!=null&&path!="") if (!Directory.Exists(path)) Directory.CreateDirectory(path); //only if path != null and path != ""
            if (!File.Exists(path + "config.txt"))
            {
                string number = "";
                for (int i = 1; i <= 256; i++) { number += i; number += Environment.NewLine; }
                File.WriteAllText(path + "config.txt", number);
            }
        }
        private static void LineChanger(string newText, string fileName, int line_to_edit)
        {
            string[] arrLine = File.ReadAllLines(fileName);
            arrLine[line_to_edit - 1] = newText;
            File.WriteAllLines(fileName, arrLine);
        }
        internal static void SaveConfFile(int nr, string exepath, string appname, string extraargs) {
            IsConfFile();
            try
            {
                string text = Convert.ToString(nr) + " , ";
                text += exepath; text += " , ";
                text += appname; text += " , ";
                text += extraargs;
                LineChanger(text, "config.txt", nr);
            }
            catch (System.IO.IOException) { MessageBox.Show("Something happenned while saving file, please try again and if this is not the first time, please reopen app; in SaveConfFile", "Error"); }
        }

        internal static string GetLine(string fileName, int line)
        {
            try
            {
                using (var sr = new StreamReader(fileName))
                {
                    for (int i = 1; i < line; i++)
                        sr.ReadLine();
                    return sr.ReadLine();
                }
            }
            catch (System.IO.IOException) { MessageBox.Show("Something happenned while saving file, please try again and if this is not the first time, please reopen app; in GetLine", "Error"); return "0"; }
        }

        internal static string LoadConfFile(int id)
        {
            IsConfFile();
            string values = " ,  ,  , ";
            try 
            {
                string values2 = GetLine(path + "config.txt", id);
                if (values2 != null && values2 != "0" && values2.Contains(" , ")) values = values2;
                values = values.Substring(values.IndexOf(" , ") + 3); 
            }
            catch (System.NullReferenceException) { System.Diagnostics.Debug.WriteLine("empty text file"); };
            return values;
        }
        internal static void EraseLine(int id)
        {
            IsConfFile();
            try
            {
                string text = Convert.ToString(id);
                LineChanger(text, "config.txt", id);
            }
            catch (System.IO.IOException) { MessageBox.Show("Something happenned while saving file, please try again and if this is not the first time, please reopen app; in EraseLine()", "Error"); }
        }
    }
}
