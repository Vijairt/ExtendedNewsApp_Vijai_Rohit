using ExtendedNewsApp_Vijai_Rohit.Models;
using ExtendedNewsApp_Vijai_Rohit.Services;

namespace ExtendedNewsApp_Vijai_Rohit.Pages
{
    public partial class NewsHomePage : ContentPage
    {
        private readonly GNewsService _newsService;

        public List<NewsCategory> CategoryList = new List<NewsCategory>()
        {
            new NewsCategory(){Name="World", ImageUrl = "world.png"},
            new NewsCategory(){Name = "Nation" , ImageUrl="nation.png"},
            new NewsCategory(){Name = "Business" , ImageUrl="business.png"},
            new NewsCategory(){Name = "Technology" , ImageUrl="technology.png"},
            new NewsCategory(){Name = "Entertainment", ImageUrl = "entertainment.png"},
            new NewsCategory(){Name = "Sports" , ImageUrl="sports.png"},
            new NewsCategory(){Name = "Science", ImageUrl= "science.png"},
            new NewsCategory(){Name = "Health", ImageUrl="health.png"},
        };

        public NewsHomePage()
        {
            InitializeComponent();
            _newsService = new GNewsService();
            CategoryCollectionView.ItemsSource = CategoryList;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            CategoryCollectionView.SelectedItem = null;
            var articles = await _newsService.GetTopHeadlinesAsync();
            NewsCollectionView.ItemsSource = articles;
        }

        private async void OnCategorySelected(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault() is NewsCategory category)
            {
                await Navigation.PushAsync(new NewsListPage(category.Name.ToLowerInvariant()));
            }
        }

        private async void OnNewsSelected(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault() is NewsArticle article)
            {
                await Navigation.PushAsync(new NewsDetailPage(article));
                ((CollectionView)sender).SelectedItem = null;
            }
        }
    }
}
