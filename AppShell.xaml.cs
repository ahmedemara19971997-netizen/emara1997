using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;

namespace SecurityArchive
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            string role = Preferences.Default.Get("CurrentOfficerRole", "Officer");
            OfficersMenuItem.IsVisible = (role == "Admin");
        }

        private void SfSegmentedControl_SelectionChanged(object sender, Syncfusion.Maui.Toolkit.SegmentedControl.SelectionChangedEventArgs e)
        {
            Application.Current!.UserAppTheme = e.NewIndex == 0 ? AppTheme.Light : AppTheme.Dark;
        }

        public static async Task DisplayToastAsync(string message)
        {
            var toast = Toast.Make(message, ToastDuration.Short, 14);
            await toast.Show();
        }

        public static async Task DisplaySnackbarAsync(string message)
        {
            var snackbar = Snackbar.Make(message);
            await snackbar.Show();
        }
    }
}
