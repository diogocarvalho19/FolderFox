using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.WindowsAPICodePack.Dialogs;

namespace FolderFox
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        string path = "";

        private void button1_Click(object sender, EventArgs e)
        {
            CommonOpenFileDialog dialog = new CommonOpenFileDialog();
            dialog.InitialDirectory = "C:\\";
            dialog.IsFolderPicker = true;
            if (dialog.ShowDialog() == CommonFileDialogResult.Ok)
            {
                filesList.Items.Clear();
                path = dialog.FileName;
                string[] files = Directory.GetFiles(dialog.FileName);
                foreach (string file in files)
                {
                    filesList.Items.Add(Path.GetFileName(file));
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (path == "")
            {
                MessageBox.Show("You need select a folder.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (filesList.CheckedItems.Count == 0)
            {
                MessageBox.Show("Select atleast one file.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            stopButton.Enabled = true;
            startButton.Enabled = false;
            selectButton.Enabled = false;
            filesList.Enabled = false;
            timer1.Enabled = true;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            stopButton.Enabled = false;
            startButton.Enabled = true;
            selectButton.Enabled = true;
            filesList.Enabled = true;
            timer1.Enabled = false;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            string[] files = Directory.GetFiles(path);

            var filesToKeep = new HashSet<string>();
            foreach (var item in filesList.CheckedItems)
            {
                filesToKeep.Add(item.ToString());
            }

            foreach (string filePath in files)
            {
                string fileName = Path.GetFileName(filePath);

                if(!filesToKeep.Contains(fileName))
                {
                    try
                    {
                        File.Delete(filePath);
                        Console.WriteLine($"File Deleted: {fileName}");
                    } 
                    catch (Exception ex) 
                    {
                        Console.WriteLine($"Fail to delete {fileName}: {ex.Message}");
                    }
                }
            }
        }
    }
}
