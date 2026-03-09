using ExtendedNewsApp_Vijai_Rohit.Pages;

namespace ExtendedNewsApp_Vijai_Rohit
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            MainPage = new NavigationPage(new NewsHomePage());
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(MainPage);
        }
    }
}