using Microsoft.Extensions.DependencyInjection;

namespace SecurityArchive
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            // جعل التطبيق يبدأ من خلال نظام الـ Shell المعتمد لتنظيم الصفحات
            MainPage = new AppShell();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(MainPage);
        }
    }
}
