using Telegram.Bot;

namespace web_telegram_bot
{
    public class ScheduleService : BackgroundService
    {
        private ITelegramBotClient botClient;
        private ChatStorage chatStorage;
        private Random random = new Random();
        private WordsService wordsService;

        public ScheduleService(ITelegramBotClient botClient, ChatStorage chatStorage, WordsService wordsService)
        {
            this.botClient = botClient;
            this.chatStorage = chatStorage;
            this.wordsService = wordsService;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var now = DateTime.Now;
                    var nextRun = new DateTime(now.Year, now.Month, now.Day, now.Hour, now.Minute + 1, 31);

                    if (now > nextRun)
                    {
                        nextRun = nextRun.AddDays(1);
                    }

                    var delay = nextRun - now;
                    await Task.Delay(delay, stoppingToken);

                    if (!stoppingToken.IsCancellationRequested)
                    {
                        // Проходим по всем подписанным чатам
                        foreach (var chatId in chatStorage.GetAllChats())
                        {
                            try
                            {
                                await botClient.SendMessage(
                                    chatId: chatId,
                                    text: "Доброе утро! Время учить новые слова 😍",
                                    cancellationToken: stoppingToken);
                                await botClient.SendNewWord(chatId, random, wordsService);

                            }
                            catch (Exception ex)
                            {
                                // Важно обернуть в try-catch: если один пользователь заблокирует бота,
                                // рассылка остальным не должна прерваться
                                Console.WriteLine($"Не удалось отправить сообщение в чат {chatId}: {ex.Message}");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка в ScheduleService: {ex.Message}");
                    try
                    {
                        await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken); // Ждем минуту и пробуем снова
                    }
                    catch (Exception ex2)
                    {
                        Console.WriteLine($"Ошибка в ScheduleService: {ex2.Message}");
                    }
                }
            }
        }
    }
}