using System;
using System.IO;

namespace GomokuVision.Desktop;

internal static class PortableEntry
{
    [STAThread]
    public static int Main(string[] args)
    {
        if (args.Length == 2 && args[0] == "--portable-self-test")
        {
            try
            {
                File.WriteAllText(args[1], "STARTED");
                var app = new App();
                app.InitializeComponent();
                PortableAssets.Initialize();
                File.WriteAllText(args[1], "RESOURCES_READY");
                PortableSelfTest.Run(args[1]);
                GC.KeepAlive(app);
                return 0;
            }
            catch (Exception ex)
            {
                try { File.WriteAllText(args[1], ex.ToString()); } catch { }
                return 1;
            }
            finally { PortableAssets.Cleanup(); }
        }
        var application = new App();
        application.InitializeComponent();
        return application.Run();
    }
}
