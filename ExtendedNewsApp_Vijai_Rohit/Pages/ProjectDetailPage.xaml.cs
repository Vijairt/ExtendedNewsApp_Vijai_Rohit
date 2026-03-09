using ExtendedNewsApp_Vijai_Rohit.Models;

namespace ExtendedNewsApp_Vijai_Rohit.Pages
{
    public partial class ProjectDetailPage : ContentPage
    {
        public ProjectDetailPage(ProjectDetailPageModel model)
        {
            InitializeComponent();

            BindingContext = model;
        }
    }
}
