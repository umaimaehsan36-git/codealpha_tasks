using FlashcardApp.Models;

namespace FlashcardApp.Services
{
    public class FlashcardService
    {
        private List<Flashcard> _cards = new()
        {
            new Flashcard { Id = 1, Question = "What is the capital of France?", Answer = "Paris" },
            new Flashcard { Id = 2, Question = "What does HTML stand for?", Answer = "HyperText Markup Language" },
            new Flashcard { Id = 3, Question = "What is 12 × 12?", Answer = "144" },
            new Flashcard { Id = 4, Question = "Who wrote 'Romeo and Juliet'?", Answer = "William Shakespeare" },
            new Flashcard { Id = 5, Question = "What planet is closest to the Sun?", Answer = "Mercury" },
        };

        private int _nextId = 6;

        public List<Flashcard> GetAll() => _cards.ToList();

        public void Add(Flashcard card)
        {
            card.Id = _nextId++;
            _cards.Add(card);
        }

        public void Update(Flashcard updated)
        {
            var existing = _cards.FirstOrDefault(c => c.Id == updated.Id);
            if (existing != null)
            {
                existing.Question = updated.Question;
                existing.Answer = updated.Answer;
            }
        }

        public void Delete(int id)
        {
            _cards.RemoveAll(c => c.Id == id);
        }
    }
}