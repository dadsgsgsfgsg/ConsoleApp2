using Telegram.Bot;
using Telegram.Bot.Types.ReplyMarkups;
using System.Text.Json;

var bot = new TelegramBotClient("8920826835:AAHmPD5--6Bs_uYaOdMmwxq9lxqkOZUxmEg");

Console.WriteLine("Бот запущен!");

string? lastMovieTitle = null;

bot.OnMessage += async (message, type) =>
{
    if (message.Text is null)
        return;

    try
    {
        if (message.Text == "/start")
        {
            var keyboard = new ReplyKeyboardMarkup(new[]
            {
                new KeyboardButton[]
                {
                    new("Найти фильм")
                }
            })
            {
                ResizeKeyboard = true
            };

            await bot.SendMessage(
                message.Chat.Id,
                "Фильмотека\n\nНажмите кнопку или введите название фильма на английском:",
                replyMarkup: keyboard
            );

            return;
        }

        if (message.Text == "/clear")
        {
            File.WriteAllText("favorites.txt", "");

            await bot.SendMessage(
                message.Chat.Id,
                "Избранное очищено"
            );

            return;
        }

        if (message.Text == "Найти фильм")
        {
            await bot.SendMessage(
                message.Chat.Id,
                "Введите название фильма:"
            );

            return;
        }

        if (message.Text == "Добавить в избранное")
        {
            if (string.IsNullOrEmpty(lastMovieTitle))
            {
                await bot.SendMessage(
                    message.Chat.Id,
                    "Сначала найдите фильм."
                );

                return;
            }

            File.AppendAllText(
                "favorites.txt",
                lastMovieTitle + Environment.NewLine
            );

            string favorites = File.ReadAllText("favorites.txt");

            await bot.SendMessage(
                message.Chat.Id,
                $"Фильм \"{lastMovieTitle}\" добавлен в избранное.\n\n" +
                $"Избранное:\n\n{favorites}\n" +
                $"Введите название следующего фильма на английском:"
            );

            return;
        }

        string title = message.Text;

        string url =
            $"https://www.omdbapi.com/?t={title}&apikey=ea2b0910";

        HttpClient client = new HttpClient();

        string json = await client.GetStringAsync(url);

        Movie? movie = JsonSerializer.Deserialize<Movie>(json);

        if (movie == null || string.IsNullOrEmpty(movie.Title))
        {
            await bot.SendMessage(
                message.Chat.Id,
                "Фильм не найден."
            );

            return;
        }

        lastMovieTitle = movie.Title;

        string response =
            $"Название: {movie.Title}\n" +
            $"Год выхода: {movie.Year}\n" +
            $"Жанр: {movie.Genre}\n" +
            $"Оценка IMDb: {movie.imdbRating}\n\n" +
            $"Описание:\n{movie.Plot}";

        var favoriteKeyboard = new ReplyKeyboardMarkup(new[]
        {
            new KeyboardButton[]
            {
                new("Добавить в избранное")
            }
        })
        {
            ResizeKeyboard = true
        };

        await bot.SendMessage(
            message.Chat.Id,
            response,
            replyMarkup: favoriteKeyboard
        );
    }
    catch (Exception ex)
    {
        await bot.SendMessage(
            message.Chat.Id,
            $"Ошибка: {ex.Message}"
        );
    }
};

Console.ReadLine();

public class Movie
{
    public string? Title { get; set; }
    public string? Year { get; set; }
    public string? Genre { get; set; }
    public string? Plot { get; set; }
    public string? imdbRating { get; set; }
}
