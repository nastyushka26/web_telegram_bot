using System.Text.Json;

namespace web_telegram_bot
{
    public class WordsService
    {
        private List<Word> words;

        public WordsService()
        {
            var json = File.ReadAllText("words.json");
            words = JsonSerializer.Deserialize<List<Word>>(json) ?? new List<Word>();
        }

        public Word GetRandomWord(Random random)
        {
            if (words == null || words.Count == 0)
            {
                throw new InvalidOperationException("Список английских слов пуст!");
            }
            int index = random.Next(0, words.Count);
            return words[index];
        }

        public List<Word> GetWords() {
            return words; 
        }
    }

    public class Word
    {
        public string word { get; set; }
        public string[] translation { get; set; }
        public string example { get; set; }
        public Word(string word, string[] translation, string example)
        {
            this.word = word;
            this.translation = translation;
            this.example = example;
        }
    }
}
