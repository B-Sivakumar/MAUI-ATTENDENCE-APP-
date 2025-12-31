namespace AttendanceApp;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    async void OnStudentTapped(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new StudentLoginPage());
    }

    async void OnTeacherTapped(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new FacultyLoginPage());
    }
}
