using HtmlAgilityPack;

namespace Task2
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            string url = "https://example.com";
            using HttpClient client = new HttpClient();
            string html = await client.GetStringAsync(url);

            HtmlDocument doc = new HtmlDocument();
            doc.LoadHtml(html);

            var titleNode = doc.DocumentNode.SelectSingleNode("//title");
            if (titleNode != null)
            {
                Console.WriteLine($"Заголовок страницы: {titleNode.InnerText}");
            }
            else
            {
                Console.WriteLine("Заголовок не найден");
            }
        }
    }
}