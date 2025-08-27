using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System.Windows;

namespace RevitScheduleEditor
{
    [Transaction(TransactionMode.Manual)]
    public class ShowScheduleEditorCommand : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIApplication uiapp = commandData.Application;
            UIDocument uidoc = uiapp.ActiveUIDocument;
            Document doc = uidoc.Document;

            // Khởi tạo và hiển thị cửa sổ WPF
            var window = new ScheduleEditorWindow(doc);
            window.ShowDialog();

            return Result.Succeeded;
        }
    }
}
