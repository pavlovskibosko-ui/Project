using TechManager.Data;

namespace TechManager.UI;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        string connectionString;
        try
        {
            connectionString = AppConfiguration.GetConnectionString();
            DatabaseHealth.Check(connectionString);
        }
        catch (Exception ex)
        {
            var detail = ex.InnerException == null
                ? ex.Message
                : ex.Message + Environment.NewLine + Environment.NewLine + ex.InnerException.Message;
            MessageBox.Show(detail, "TechManager", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        Application.Run(new MainForm(connectionString));
    }
}
