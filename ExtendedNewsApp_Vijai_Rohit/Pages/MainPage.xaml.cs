using ExtendedNewsApp_Vijai_Rohit.Models;
using ExtendedNewsApp_Vijai_Rohit.PageModels;

namespace ExtendedNewsApp_Vijai_Rohit.Pages
{
    public partial class MainPage : ContentPage
    {
        public MainPage(MainPageModel model)
        {
            InitializeComponent();
            BindingContext = model;
        }
    }
}