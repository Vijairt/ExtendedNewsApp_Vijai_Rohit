using System.Net.Http.Json;
using ExtendedNewsApp_Vijai_Rohit.Models;

namespace ExtendedNewsApp_Vijai_Rohit.Services
{
    public class GNewsService
    {
        private const string ApiKey = "da6b650e0f24e874c3018469446f22f6";
        private const string BaseUrl = "https://gnews.io/api/v4";
        private readonly HttpClient _httpClient;

        public GNewsService()
        {
            _httpClient = new HttpClient();
        }

        public async Task<List<NewsArticle>> GetTopHeadlinesAsync()
        {
            try
            {
                var url = $"{BaseUrl}/top-headlines?lang=en&apikey={ApiKey}";
                var response = await _httpClient.GetFromJsonAsync<GNewsResponse>(url);
                return response?.Articles ?? new List<NewsArticle>();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error fetching news: {ex.Message}");
                return new List<NewsArticle>();
            }
        }

        public async Task<List<NewsArticle>> GetNewsByCategoryAsync(string category)
        {
            try
            {
                var url = $"{BaseUrl}/top-headlines?category={category}&lang=en&apikey={ApiKey}";
                var response = await _httpClient.GetFromJsonAsync<GNewsResponse>(url);
                return response?.Articles ?? new List<NewsArticle>();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error fetching news: {ex.Message}");
                return new List<NewsArticle>();
            }
        }
    }
}
