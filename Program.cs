using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;
using System.Text.Json;
using DotNetEnv;
//using Telegram.Bot.Exceptions;

var builder = WebApplication.CreateBuilder(args);
builder.Services.ConfigureTelegramBot<Microsoft.AspNetCore.Http.Json.JsonOptions>(opt => opt.SerializerOptions);
builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
});

var app = builder.Build();

ReceiverOptions receiverOptions;
List<Word> words =  new List<Word>();

string quizQuestion = "Какое слово переводится как: ?";
InputPollOption[] quizAnswers = new InputPollOption[4];
bool IsAnonymous = false;

PollType botQuizType = PollType.Quiz;
bool IsMultiple = false;
DateTime? CloseDate = null;

int quizTime = 60; // 1m
int CorrectOptionId = 0;
string Explaination = "Unknown";

Poll LastPollData = null;

// берем массив слов с переводом и примером из json (может потом переделаю на бд)
words = JsonSerializer.Deserialize<List<Word>>(File.ReadAllText("words.json"));

// загружаю переменные из файла .env
Env.Load();
string boToken = Environment.GetEnvironmentVariable("BOT_TOKEN");
receiverOptions = new ReceiverOptions
{
    AllowedUpdates = new[] // типы получаемых Update`ов
    {
                // Сообщения (текст, фото/видео, голосовые/видео сообщения и т.д.)
                UpdateType.Message, 
                // обработчик нажатия inline-кнопок
                UpdateType.CallbackQuery,
            },
    // False - обработать прешедшие (пока бот был оффлайн) сообщения
    DropPendingUpdates = false,
};

using var cts = new CancellationTokenSource();
var bot = new TelegramBotClient(boToken);

app.MapGet("/", () => "Hello World!");
app.MapPost("/bot", (Update update) => HandleUpdate(update));
await bot.SetWebhook("https://pranker-evaluator-april.ngrok-free.dev/bot",
                      allowedUpdates: receiverOptions.AllowedUpdates, 
                      dropPendingUpdates: receiverOptions.DropPendingUpdates);

app.Run();

async Task HandleUpdate(Update update)
{
    Random random = new Random();
    var replyKeyboard = new ReplyKeyboardMarkup(
        new List<KeyboardButton[]>()
        {
                new KeyboardButton[]
                {
                    new KeyboardButton("Новое слово"),
                    new KeyboardButton("Викторина"),
                },
        })
    {  // автоматическое изменение размера клавиатуры, если не стоит true,
       // тогда клавиатура растягивается 
        ResizeKeyboard = true
    };

    // Обязательно ставим блок try-catch, чтобы наш бот не "падал" в случае каких-либо ошибок
    try
    {
        // Сразу же ставим конструкцию switch, чтобы обрабатывать приходящие Update
        switch (update.Type)
        {
            case UpdateType.Message:
                {
                    // эта переменная будет содержать в себе все связанное с сообщениями
                    var message = update.Message;
                    var user = message.From;

                    // Выводим на экран то, что пишут нашему боту, а также небольшую информацию об отправителе
                    Console.WriteLine($"{user.FirstName} ({user.Id}) написал сообщение: {message.Text}");

                    // Chat - содержит всю информацию о чате
                    var chat = message.Chat;
                    // Добавляем проверку на тип Message
                    switch (message.Type)
                    {
                        // текстовый тип сообщения
                        case MessageType.Text:
                            {
                                // обрабатываем команду /start
                                if (message.Text == "/start")
                                {
                                    await bot.SendMessage(
                                        chat.Id,
                                        "Добро пожаловать! Бот для изучения английского языка \"Woody English\" постарается тебе помочь с освоением! Выбери с чего начать:",
                                        replyMarkup: replyKeyboard
                                    ); // передаем клавиатуру в параметр replyMarkup

                                    return;
                                }

                                //if (message.Text.ToLower() == "начать заново")
                                //{
                                //    await botClient.SendMessage(
                                //        chat.Id,
                                //        "Ты уверен(а), что хочешь начать заново?",
                                //        replyMarkup: inlineKeyboard
                                //    ); // Все клавиатуры передаются в параметр replyMarkup
                                //    return;
                                //}

                                //if (message.Text.ToLower() == "мой прогресс")
                                //{
                                //    await botClient.SendMessage(
                                //        chat.Id,
                                //        "Твой прогресс:"
                                //    );
                                //    return;
                                //}

                                if (message.Text.ToLower() == "новое слово")
                                {
                                    int index = random.Next(0, words.Count);
                                    string translation = words[index].translation[0];
                                    for (int i = 1; i < words[index].translation.Length; i++)
                                    {
                                        translation += ", " + words[index].translation[i];
                                    }
                                    await bot.SendMessage(
                                        chat.Id,
                                        $"🔍 <b>Слово</b>: {words[index].word}\n\n🤩 <b>Перевод</b>:\n<i>{translation}</i>" +
                                        $"\n\n👇 <b>Пример использования</b>:\n<blockquote>{words[index].example}</blockquote>",
                                        parseMode: ParseMode.Html
                                    );
                                    return;
                                }
                                if (message.Text.ToLower() == "викторина")
                                {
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
                                        int optIndex = random.Next(0, 26);
                                        while (optIndex == index)
                                        {
                                            optIndex = random.Next(0, 26);
                                        }
                                        quizAnswers[i] = words[optIndex].word;
                                    }
                                    for (int i = answerIndex + 1; i < 4; i++)
                                    {
                                        int optIndex = random.Next(0, 26);
                                        while (optIndex == index)
                                        {
                                            optIndex = random.Next(0, 26);
                                        }
                                        quizAnswers[i] = words[optIndex].word;
                                    }
                                    //await botClient.SendMessage(
                                    //    chat.Id,
                                    //    "Отлично!\nВыбери правильный вариант ответа:"
                                    //);

                                    await bot.SendPoll(
                                        chat.Id,
                                        quizQuestion,
                                        quizAnswers,
                                        IsAnonymous,
                                        PollType.Quiz,
                                        false,
                                        new int[] { answerIndex });

                                    return;
                                }
                                return;
                            }

                        default:
                            {
                                await bot.SendMessage(
                                    chat.Id,
                                    "Используй только текст!");
                                return;
                            }
                    }
                }
            case UpdateType.CallbackQuery:
                {
                    var callBack = update.CallbackQuery;
                    var button = callBack.Data;
                    var chat = callBack.Message.Chat;
                    var user = callBack.Message.From;
                    Console.WriteLine($"Inline query received: {button}");
                    //var button = inlineQuery.Query;
                    if (button == "dntStart")
                    {
                        await bot.AnswerCallbackQuery(callBack.Id);
                        await bot.EditMessageReplyMarkup(
                            chat.Id,
                            callBack.Message.Id,
                            replyMarkup: null
                        );
                        await bot.SendMessage(chat.Id, "Ура, продолжим дальше!");
                        return;
                    }
                    if (button == "start")
                    {
                        await bot.AnswerCallbackQuery(callBack.Id);
                        await bot.EditMessageReplyMarkup(
                            chat.Id,
                            callBack.Message.Id,
                            replyMarkup: null
                        );
                        await bot.SendMessage(chat.Id, "Хорошо, начнем заново!");

                        return;
                    }

                    return;
                }
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine(ex.ToString());
    }
}
class Word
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