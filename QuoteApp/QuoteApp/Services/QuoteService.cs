using QuoteApp.Models;

namespace QuoteApp.Services
{
    public class QuoteService
    {
        private readonly List<Quote> _quotes = new()
        {
            new Quote { Text = "The only way to do great work is to love what you do.", Author = "Steve Jobs" },
            new Quote { Text = "In the middle of every difficulty lies opportunity.", Author = "Albert Einstein" },
            new Quote { Text = "It does not matter how slowly you go as long as you do not stop.", Author = "Confucius" },
            new Quote { Text = "Life is what happens when you're busy making other plans.", Author = "John Lennon" },
            new Quote { Text = "The future belongs to those who believe in the beauty of their dreams.", Author = "Eleanor Roosevelt" },
            new Quote { Text = "Spread love everywhere you go. Let no one ever come to you without leaving happier.", Author = "Mother Teresa" },
            new Quote { Text = "When you reach the end of your rope, tie a knot in it and hang on.", Author = "Franklin D. Roosevelt" },
            new Quote { Text = "Always remember that you are absolutely unique. Just like everyone else.", Author = "Margaret Mead" },
            new Quote { Text = "Don't judge each day by the harvest you reap but by the seeds that you plant.", Author = "Robert Louis Stevenson" },
            new Quote { Text = "The best time to plant a tree was 20 years ago. The second best time is now.", Author = "Chinese Proverb" },
            new Quote { Text = "An unexamined life is not worth living.", Author = "Socrates" },
            new Quote { Text = "Spread your wings and let the fairy in you fly!", Author = "Author Unknown" },
            new Quote { Text = "You will face many defeats in life, but never let yourself be defeated.", Author = "Maya Angelou" },
            new Quote { Text = "The greatest glory in living lies not in never falling, but in rising every time we fall.", Author = "Nelson Mandela" },
            new Quote { Text = "In the end, it's not the years in your life that count. It's the life in your years.", Author = "Abraham Lincoln" },
            new Quote { Text = "Never let the fear of striking out keep you from playing the game.", Author = "Babe Ruth" },
            new Quote { Text = "Life is either a daring adventure or nothing at all.", Author = "Helen Keller" },
            new Quote { Text = "Many of life's failures are people who did not realize how close they were to success when they gave up.", Author = "Thomas A. Edison" },
            new Quote { Text = "You have brains in your head. You have feet in your shoes. You can steer yourself any direction you choose.", Author = "Dr. Seuss" },
            new Quote { Text = "If life were predictable it would cease to be life, and be without flavor.", Author = "Eleanor Roosevelt" },
        };

        private readonly Random _rng = new();
        private int _lastIndex = -1;

        public Quote GetRandom()
        {
            int index;
            do { index = _rng.Next(_quotes.Count); }
            while (index == _lastIndex && _quotes.Count > 1);
            _lastIndex = index;
            return _quotes[index];
        }
    }
}
