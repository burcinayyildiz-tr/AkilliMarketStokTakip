using AkilliStokTakip.Forms;
using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;

namespace AkilliStokTakip;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        WindowsFormsSettings.ForceDirectXPaint();
        WindowsFormsSettings.EnableFormSkins();
        WindowsFormsSettings.DefaultFont = new Font("Segoe UI", 9.5f);

        UserLookAndFeel.Default.SetSkinStyle("WXI");

        Application.Run(new AnaForm());
    }
}