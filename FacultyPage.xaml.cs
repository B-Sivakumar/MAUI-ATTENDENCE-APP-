using System.Collections.Generic;
using System.Linq;

namespace AttendanceApp;

public partial class FacultyPage : ContentPage
{
    List<Student> allStudents = new();

    public FacultyPage()
    {
        InitializeComponent();
        AttendanceDatepicker.Date = DateTime.Today;
        LoadStudents();
    }

    async void LoadStudents()
    {
        allStudents = await GoogleService.GetStudents();
        StudentList.ItemsSource = allStudents;
    }

    void OnSearchChanged(object sender, TextChangedEventArgs e)
    {
        var key = e.NewTextValue?.ToLower() ?? "";

        StudentList.ItemsSource = allStudents
            .Where(s =>
                s.RollNo.ToLower().Contains(key) ||
                s.Name.ToLower().Contains(key))
            .ToList();
    }

    async void OnSubmitClicked(object sender, EventArgs e)
    {
        var date = AttendanceDatepicker.Date ?? DateTime.Today;
        var result = await GoogleService.UploadAttendance(allStudents, date);

        if (result == "LOCKED")
        {
            await DisplayAlertAsync("Locked", "Attendance already marked", "OK");
            return;
        }

        await DisplayAlertAsync("Success", "Attendance submitted", "OK");
    }
}
