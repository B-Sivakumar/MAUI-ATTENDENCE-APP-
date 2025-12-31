namespace AttendanceApp;

public partial class StudentLoginPage : ContentPage
{
    public StudentLoginPage()
    {
        InitializeComponent();
    }

    async void OnLoginClicked(object sender, EventArgs e)
    {
        try
        {
            var roll = RollEntry.Text?.Trim();

            if (string.IsNullOrEmpty(roll))
            {
                await DisplayAlert("Error", "Enter roll number", "OK");
                return;
            }

            await Navigation.PushAsync(new StudentPage(roll));
        }
        catch (Exception ex)
        {
            await DisplayAlert("Crash", ex.Message, "OK");
        }
    }
}
