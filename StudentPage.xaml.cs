namespace AttendanceApp;

public partial class StudentPage : ContentPage
{
    public StudentPage(string rollNo)
    {
        InitializeComponent();
        Load(rollNo);
    }

    async void Load(string rollNo)
    {
        var students = await GoogleService.GetStudents();
        var student = students.FirstOrDefault(s => s.RollNo == rollNo);

        NameLabel.Text = student != null
            ? $"{student.Name} ({rollNo})"
            : rollNo;

        var records = await GoogleService.GetMyAttendance(rollNo);
        AttendanceList.ItemsSource = records;

        if (records.Count > 0)
        {
            var present = records.Count(r => r.Status == "Present");
            var percent = (present * 100) / records.Count;
            PercentLabel.Text = $"Attendance: {percent}%";
        }
        else
        {
            PercentLabel.Text = "Attendance: 0%";
        }
    }
}
