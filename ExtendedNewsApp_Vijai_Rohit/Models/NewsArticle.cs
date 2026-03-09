namespace ExtendedNewsApp_Vijai_Rohit.Models
{
    public class GNewsResponse
    {
        public int TotalArticles { get; set; }
        public List<NewsArticle> Articles { get; set; } = new();
    }

    public class NewsArticle
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
        public string Image { get; set; } = string.Empty;
        public string PublishedAt { get; set; } = string.Empty;
        public NewsSource Source { get; set; } = new();
    }

    public class NewsSource
    {
        public string Name { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
    }
}
