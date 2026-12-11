using System;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace web_telegram_bot
{
    static class SendMessageExtension
    {
        public static async Task SendNewWord(this ITelegramBotClient bot, long chatId, Random random, WordsService wordsService)
        {
            Word word = wordsService.GetRandomWord(random);
            string translation = word.translation[0];
            for (int i = 1; i < word.translation.Length; i++)
            {
                translation += ", " + word.translation[i];
            }
            await bot.SendMessage(
                chatId,
                $"🔍 <b>Слово</b>: {word.word}\n\n🤩 <b>Перевод</b>:\n<i>{translation}</i>" +
                $"\n\n👇 <b>Пример использования</b>:\n<blockquote>{word.example}</blockquote>",
                parseMode: ParseMode.Html
            );
        }

        public static async Task SendQuizPoll(this ITelegramBotClient bot, long chatId, Random random, WordsService wordsService)
        {
            var words = wordsService.GetWords();
            string quizQuestion = "Какое слово переводится как: ?";
            InputPollOption[] quizAnswers = new InputPollOption[4];
            bool IsAnonymous = false;
            int index = random.Next(0, words.Count);
            int answerIndex = random.Next(0, 4);
            quizAnswers[answerIndex] = words[index].word;

            string translation = words[index].translation[0];
            for (int i = 1; i < words[index].translation.Length; i++)
            {
                translation += ", " + words[index].translation[i];
            }
            quizQuestion = $"🧠 Какое из слов переводится как:\n{translation}?";
            for (int i = 0; i < answerIndex; i++)
            {
                int optIndex = random.Next(0, words.Count);
                while (optIndex == index)
                {
                    optIndex = random.Next(0, words.Count);
                }
                quizAnswers[i] = words[optIndex].word;
            }
            for (int i = answerIndex + 1; i < 4; i++)
            {
                int optIndex = random.Next(0, words.Count);
                while (optIndex == index)
                {
                    optIndex = random.Next(0, words.Count);
                }
                quizAnswers[i] = words[optIndex].word;
            }

            await bot.SendPoll(
                chatId,
                quizQuestion,
                quizAnswers,
                IsAnonymous,
                PollType.Quiz,
                false,
                new int[] { answerIndex });
        }
    }
}
