# Revit Schedule Editor Add-in

Đây là một add-in cho Autodesk Revit cho phép chỉnh sửa dữ liệu từ Schedule (bảng thống kê) trực tiếp trong giao diện WPF, tương tự như Excel.

## Tính năng

- Hiển thị danh sách các Schedule có sẵn trong dự án Revit.
- Chọn một Schedule để hiển thị dữ liệu trong DataGrid WPF.
- Chỉnh sửa dữ liệu trực tiếp trong DataGrid.
- Cập nhật các thay đổi trở lại mô hình Revit.

## Cài đặt

1. Build dự án để tạo DLL.
2. Sao chép file `RevitScheduleEditor.dll` và `RevitScheduleEditor.addin` vào thư mục add-in của Revit (thường là `%APPDATA%\Autodesk\Revit\Addins\2023\`).
3. Khởi động lại Revit.

## Sử dụng

1. Mở một dự án Revit.
2. Trong ribbon, tìm tab "Schedule Editor" và click nút "Edit Schedule".
3. Chọn một Schedule từ dropdown.
4. Chỉnh sửa dữ liệu trong bảng.
5. Click "Update Model" để lưu thay đổi.

## Yêu cầu

- Autodesk Revit 2023
- .NET Framework 4.8

## Cấu trúc dự án

- `App.cs`: Điểm khởi đầu của add-in, tạo ribbon button.
- `ShowScheduleEditorCommand.cs`: Lệnh để mở cửa sổ WPF.
- `ScheduleEditorWindow.xaml`: Giao diện WPF.
- `ScheduleEditorWindow.xaml.cs`: Logic xử lý dữ liệu và cập nhật mô hình.
