namespace Tyuiu.AvramenkoMA.Sprint7.Project.V15
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new FormMain_AMA());
        }
    }
}
