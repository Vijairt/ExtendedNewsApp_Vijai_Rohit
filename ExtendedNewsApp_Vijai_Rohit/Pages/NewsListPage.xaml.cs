using ExtendedNewsApp_Vijai_Rohit.Models;
using ExtendedNewsApp_Vijai_Rohit.Services;

namespace ExtendedNewsApp_Vijai_Rohit.Pages
{
    public partial class NewsListPage : ContentPage
    {
        private readonly GNewsService _newsService;
        private readonly string _categoryName;

        public NewsListPage(string categoryName)
        {
            InitializeComponent();
            _newsService = new GNewsService();
            _categoryName = categoryName;
            Title = categoryName;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            var articles = await _newsService.GetNewsByCategoryAsync(_categoryName);
            NewsCollectionView.ItemsSource = articles;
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
