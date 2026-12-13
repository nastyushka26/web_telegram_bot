using DotNetEnv;
using Microsoft.AspNetCore.Identity;
using System;
using System.Text.Json;
using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;
using web_telegram_bot;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.ConfigureTelegramBot<Microsoft.AspNetCore.Http.Json.JsonOptions>(opt => opt.SerializerOptions);
builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
});

// получаем строку подключения к бд из файла конфигурации
var connection = builder.Configuration.GetConnectionString("DefaultConnection");
// добавляем контекст appcontext в качестве сервиса в приложение
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(connection));

//List<Word> words =  new List<Word>();

// берем массив слов с переводом и примером из json (может потом переделаю на бд)
//words = JsonSerializer.Deserialize<List<Word>>(File.ReadAllText("words.json"));

// загружаю переменные из файла .env
Env.Load();
string boToken = Environment.GetEnvironmentVariable("BOT_TOKEN");
var port = Environment.GetEnvironmentVariable("PORT") ?? "8080";
ReceiverOptions receiverOptions = new ReceiverOptions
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
builder.Services.AddSingleton<ITelegramBotClient>(bot);
builder.Services.AddSingleton<WordsService>();
builder.Services.AddHostedService<ScheduleService>();

var app = builder.Build();
//var chatStorage = app.Services.GetRequiredService<ChatStorage>();
var wordsService = app.Services.GetService<WordsService>();
app.MapGet("/", () => Results.Ok("Bot is running"));

app.MapPost("/bot", (Update update) => HandleUpdate(update, wordsService));
try
{
    await bot.SetWebhook("https://woodyenglish.runasp.net/bot",
                          allowedUpdates: receiverOptions.AllowedUpdates,
                          dropPendingUpdates: receiverOptions.DropPendingUpdates);
}
catch (Exception ex)
{
    Console.WriteLine($"Webhook setup skipped: {ex.Message}");
}
app.Run();

async Task HandleUpdate(Update update, WordsService wordsService)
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

    try {
        switch (update.Type) {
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
                                    using (var scope = app.Services.CreateScope())
                                    {
                                        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                                        // Проверяем, нет ли уже такого идентификатора чата в БД
                                        bool exists = await db.chats.AnyAsync(c => c.chatId == chat.Id);
                                        if (!exists)
                                        {
                                            db.chats.Add(new ChatInfo { chatId = chat.Id, userId = user.Id, userName = user.FirstName });
                                            await db.SaveChangesAsync();
                                        }
                                    }
                                    await bot.SendMessage(
                                        chat.Id,
                                        "Добро пожаловать! Бот для изучения английского языка \"Woody English\" постарается тебе помочь с освоением! Выбери с чего начать:",
                                        replyMarkup: replyKeyboard
                                    ); // передаем клавиатуру в параметр replyMarkup

                                    //chatStorage.AddChatId(chat.Id);
                                    return;
                                }

                                if (message.Text.ToLower() == "новое слово")
                                {
                                    await bot.SendNewWord(chat.Id, random, wordsService);
                                    return;
                                }
                                if (message.Text.ToLower() == "викторина")
                                {
                                    await bot.SendQuizPoll(chat.Id, random, wordsService);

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
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine(ex.ToString());
    }
}

