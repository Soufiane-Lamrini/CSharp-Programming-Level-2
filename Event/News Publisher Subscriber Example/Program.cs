using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace News_Publisher_Subscriber_Example
{

    public class NewsArticle { 
        
        public string Title { get; }
        public string Content { get; }

        public NewsArticle(string title, string content)
        {
            this.Title = title;
            this.Content = content;
        }

    }

    public class NewPublisher
    {
        public event EventHandler<NewsArticle> NewNewsPublished;

        public void PublishNews(string title, string content)
        {
            NewsArticle Article = new NewsArticle(title, content);
            OnNewNewsPublished(Article);
        }

        public void OnNewNewsPublished(NewsArticle Article)
        {
            NewNewsPublished?.Invoke(this, Article);
        }

    }

    public class NewsSubscriber { 
        public string Name {  get; }
        public NewsSubscriber(string name)
        {
            Name = name;
        }

        public void Subscribe(NewPublisher Publisher)
        {
            Publisher.NewNewsPublished += HandleNewNews;
        }

        public void Unsubscribe(NewPublisher Publisher)
        {
            Publisher.NewNewsPublished -= HandleNewNews;
        }

        protected void HandleNewNews(object sender, NewsArticle Article)
        {
            Console.WriteLine($"{Name} recived a new news article");
            Console.WriteLine($"Title: {Article.Title}");
            Console.WriteLine($"Content: {Article.Content}");

        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {

        }
    }
}
