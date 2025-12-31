namespace AttendanceApp;

public partial class FacultyLoginPage : ContentPage
{
    public FacultyLoginPage()
    {
        InitializeComponent();
    }

    async void OnLoginClicked(object sender, EventArgs e)
    {
        if (PasswordEntry.Text == "admin123")
        {
            await Navigation.PushAsync(new FacultyPage());
        }
        else
        {
            await DisplayAlertAsync("Error", "Wrong password", "OK");
        }
    }
}
