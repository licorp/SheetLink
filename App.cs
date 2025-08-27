using Autodesk.Revit.ApplicationServices;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System.Reflection;

namespace RevitScheduleEditor
{
    public class App : IExternalApplication
    {
        public Result OnStartup(UIControlledApplication application)
        {
            // Tạo ribbon panel
            string tabName = "Schedule Editor";
            application.CreateRibbonTab(tabName);

            RibbonPanel panel = application.CreateRibbonPanel(tabName, "Tools");

            // Tạo button để mở cửa sổ
            PushButtonData buttonData = new PushButtonData(
                "ScheduleEditorButton",
                "Edit Schedule",
                Assembly.GetExecutingAssembly().Location,
                "RevitScheduleEditor.ShowScheduleEditorCommand");

            PushButton button = panel.AddItem(buttonData) as PushButton;
            button.ToolTip = "Open Schedule Editor Window";

            return Result.Succeeded;
        }

        public Result OnShutdown(UIControlledApplication application)
        {
            return Result.Succeeded;
        }
    }
}
