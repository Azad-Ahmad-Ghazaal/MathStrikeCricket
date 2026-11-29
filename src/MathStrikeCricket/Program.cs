namespace MathStrikeCricket;

/// <summary>
/// Starts the MathStrike Cricket desktop application.
/// </summary>
internal static class Program
{
    [STAThread]
    private static void Main()
    {
        // Load the standard Windows Forms configuration before showing the main window.
        ApplicationConfiguration.Initialize();
        Application.Run(new Forms.MainForm());
    }
}
