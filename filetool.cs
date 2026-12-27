using System;
using System.IO;
using System.Windows.Forms;

class Program
{
    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();

        Form form = new Form();
        form.Text = "PC Diagnostic Tool;
        form.Width = 500;
        form.Height = 350;

        ListBox info = new ListBox();
        info.Dock = DockStyle.Fill;
        form.Controls.Add(info);

        info.Items.Add("OS: " + Environment.OSVersion);
        info.Items.Add("PC name: " + Environment.MachineName);
        info.Items.Add("CPU Cores: " + Environment.ProcessorCount);
        info.Items.Add("RAM: " +
            (GC.GetGCMemoryInfo().TotalAvailableMemoryBytes / 1024 / 1024) + " MB");

        foreach (DriveInfo drive in DriveInfo.GetDrives())
        {
            if (drive.IsReady)
                info.Items.Add(drive.Name + " free Space " +
                    (drive.AvailableFreeSpace / 1024 / 1024 / 1024) + " GB");
        }

        Application.Run(form);
    }
}
