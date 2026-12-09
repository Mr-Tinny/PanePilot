using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

partial class WorkspaceCommandsTest {
    static async Task CheckAudioSetting(string scenario) {
        bool expected=scenario!="off";
        Check((bool)Field(desk,"shareAudioAtStartup")==expected,"Wrong initial routing: "+scenario);
        var group=desk.MainMenuStrip.Items.OfType<ToolStripMenuItem>().Single(i=>i.Text.Replace("&","")=="Settings");
        group.ShowDropDown();
        await Task.Delay(80);
        var setting=group.DropDownItems.OfType<ToolStripMenuItem>().Single(i=>i.Text.StartsWith("Discord window-share audio"));
        Check(setting.Checked==expected,"Menu and routing differ");
        if(scenario=="on"||scenario=="off") {
            setting.PerformClick();
            group.HideDropDown();group.ShowDropDown();
            Check(setting.Checked!=expected && setting.Text.Contains("restart required"),"Menu did not record the changed preference");
        }
        group.HideDropDown();
        Console.WriteLine("PASS "+scenario+" startup and menu value "+expected);
    }
}
