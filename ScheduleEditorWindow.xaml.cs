using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Data;
using System.Diagnostics; // Đảm bảo bạn đã thêm using này
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace RevitScheduleEditor
{
    public partial class ScheduleEditorWindow : Window
    {
        private Document _doc;
        private ViewSchedule _selectedSchedule;
        private DataTable _scheduleDataTable;

        public ScheduleEditorWindow(Document doc)
        {
            InitializeComponent();
            _doc = doc;

            // Ghi log khi cửa sổ được khởi tạo
            Debug.WriteLine("--- ScheduleEditorWindow Initialized ---");
            LoadSchedules();
        }

        private void LoadSchedules()
        {
            try
            {
                var schedules = new FilteredElementCollector(_doc)
                    .OfClass(typeof(ViewSchedule))
                    .Cast<ViewSchedule>()
                    .Where(s => !s.IsTemplate && s.ViewType == ViewType.Schedule)
                    .OrderBy(s => s.Name)
                    .ToList();

                ScheduleComboBox.ItemsSource = schedules;
                Debug.WriteLine($"Found and loaded {schedules.Count} schedules into ComboBox.");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"!!! ERROR loading schedules: {ex.Message}");
                MessageBox.Show($"Error loading schedules: {ex.Message}");
            }
        }

        // SỰ KIỆN MỚI CHO NÚT "Preview/Edit"
        private void PreviewButton_Click(object sender, RoutedEventArgs e)
        {
            _selectedSchedule = ScheduleComboBox.SelectedItem as ViewSchedule;
            if (_selectedSchedule == null)
            {
                MessageBox.Show("Please select a schedule first.", "Warning");
                Debug.WriteLine("Preview button clicked but no schedule was selected.");
                return;
            }

            Debug.WriteLine($"User selected schedule: '{_selectedSchedule.Name}' and clicked Preview.");
            PopulateDataGrid();
        }

        private void PopulateDataGrid()
        {
            if (_selectedSchedule == null) return;

            // Dùng TableDefinition thay vì Definition để lấy dữ liệu
            TableData tableData = _selectedSchedule.GetTableData();
            TableSectionData sectionData = tableData.GetSectionData(SectionType.Body);

            var collector = new FilteredElementCollector(_doc, _selectedSchedule.Id).WhereElementIsNotElementType();
            var elements = collector.ToElements();
            
            _scheduleDataTable = new DataTable();
            var scheduleDefinition = _selectedSchedule.Definition;

            // Thêm cột ẩn ElementId để theo dõi
            _scheduleDataTable.Columns.Add("ElementId", typeof(long));

            // Lấy danh sách các trường có thể thấy được
            var visibleFields = scheduleDefinition.GetFieldOrder()
                                    .Select(id => scheduleDefinition.GetField(id))
                                    .Where(f => !f.IsHidden)
                                    .ToList();

            // Tạo các cột trong DataTable
            foreach (var field in visibleFields)
            {
                _scheduleDataTable.Columns.Add(field.GetName());
            }

            Debug.WriteLine($"Populating DataGrid for '{_selectedSchedule.Name}' with {elements.Count} elements.");

            foreach (Element elem in elements)
            {
                DataRow newRow = _scheduleDataTable.NewRow();
                newRow["ElementId"] = elem.Id.IntegerValue;
                foreach (var field in visibleFields)
                {
                    string columnName = field.GetName();
                    Parameter param = elem.LookupParameter(columnName);
                    if (param != null)
                    {
                        newRow[columnName] = param.AsValueString() ?? param.AsString();
                    }
                    else
                    {
                        newRow[columnName] = string.Empty;
                    }
                }
                _scheduleDataTable.Rows.Add(newRow);
            }

            ScheduleDataGrid.ItemsSource = _scheduleDataTable.DefaultView;
            Debug.WriteLine($"DataGrid populated successfully with {_scheduleDataTable.Rows.Count} rows.");
        }

        private void UpdateModel_Click(object sender, RoutedEventArgs e)
        {
            // (Giữ nguyên code của phương thức này như trong câu trả lời trước)
            Debug.WriteLine("'Update Model' button clicked.");
            if (_scheduleDataTable == null || _scheduleDataTable.Rows.Count == 0) return;

            using (Transaction trans = new Transaction(_doc, "Update parameters from Schedule Editor"))
            {
                trans.Start();
                try
                {
                    foreach (DataRowView rowView in ScheduleDataGrid.ItemsSource)
                    {
                        DataRow row = rowView.Row;
                        long elementIdValue = (long)row["ElementId"];
                        ElementId elemId = new ElementId((int)elementIdValue);
                        Element elem = _doc.GetElement(elemId);

                        if (elem == null) continue;

                        var visibleFields = _selectedSchedule.Definition.GetFieldOrder()
                                              .Select(id => _selectedSchedule.Definition.GetField(id))
                                              .Where(f => !f.IsHidden)
                                              .ToList();

                        foreach (var field in visibleFields)
                        {
                            Parameter param = elem.LookupParameter(field.GetName());

                            if (param != null && !param.IsReadOnly)
                            {
                                string newValue = row[field.GetName()].ToString();
                                string originalValue = param.AsValueString() ?? param.AsString();
                                
                                if (originalValue != newValue)
                                {
                                    param.Set(newValue);
                                    Debug.WriteLine($"Updated ElementId {elem.Id}: Parameter '{param.Definition.Name}' to '{newValue}'");
                                }
                            }
                        }
                    }
                    trans.Commit();
                    MessageBox.Show("Model updated successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    this.Close();
                }
                catch (Exception ex)
                {
                    trans.RollBack();
                    Debug.WriteLine($"!!! ERROR updating model: {ex.Message}");
                    MessageBox.Show($"Failed to update model. Error: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}
