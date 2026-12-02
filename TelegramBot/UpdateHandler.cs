using DGHomeWork.Core.Entities;
using DGHomeWork.Core.Services;
using Otus.ToDoList.ConsoleBot;
using Otus.ToDoList.ConsoleBot.Types;
using System.Text;

namespace DGHomeWork.TelegramBot
{
    public class UpdateHandler(IUserService userService, IToDoService toDoService, IToDoReportService toDoReportService) : IUpdateHandler
    {
        private readonly IUserService _userService = userService;
        private readonly IToDoService _toDoService = toDoService;
        private readonly IToDoReportService _toDoReportService = toDoReportService;

        private readonly BotCommand[] _commands =
        [
                new("/start", "Запуск бота", true),
                new("/help", "Список команд", true),
                new("/info", "Информация о боте", true),
                new("/find", "Найти все задачи, содержащие <предикат>", false),
                new("/addtask", "Добавить задачу в список", false),
                new("/showtasks", "Показать только активные задачи из списка", false),
                new("/showalltasks", "Показать все задачи из списка", false),
                new("/report", "Показать общую статистику по задачам", false),
                new("/completetask", "Отметить задачу из списка выполненной", false),
                new("/removetask", "Удалить задачу из списка", false),
                new("/exit", "Завершение работы", true)
        ];

        public async Task HandleUpdateAsync(ITelegramBotClient botClient, Update update, CancellationToken ct)
        {
            (var currCommand, var currParameter) = SeparateInput(update.Message.Text);

            switch (currCommand)
            {
                case "/start":
                    await StartCommandAsync(botClient, update, ct);
                    break;
                case "/help":
                    await HelpCommandAsync(botClient, update, ct);
                    break;
                case "/info":
                    await InfoCommandAsync(botClient, update, ct);
                    break;
                case "/find":
                    await FindCommandAsync(botClient, update, currParameter, ct);
                    break;
                case "/addtask":
                    await AddTaskCommandAsync(botClient, update, currParameter, ct);
                    break;
                case "/showtasks":
                    await ShowTasksCommandAsync(botClient, update, ct);
                    break;
                case "/showalltasks":
                    await ShowAllTasksCommandAsync(botClient, update, ct);
                    break;
                case "/report":
                    await ReportCommandAsync(botClient, update, ct);
                    break;
                case "/completetask":
                    await CompleteTaskCommandAsync(botClient, update, currParameter, ct);
                    break;
                case "/removetask":
                    await RemoveTaskCommandAsync(botClient, update, currParameter, ct);
                    break;
                case "/exit":
                    ExitCommand();
                    break;
                default:
                    await UnknownCommandAsync(botClient, update, ct);
                    break;
            }
        }

        public Task HandleErrorAsync(ITelegramBotClient botClient, Exception exception, CancellationToken ct)
        {
            Console.WriteLine($"HandleError: {exception})");
            return Task.CompletedTask;
        }

        private static (string, string) SeparateInput(string? input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return (string.Empty, string.Empty);
            }

            string[] parts = input.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
            string command = parts[0].ToLower();
            string parameter = parts.Length > 1 ? parts[1] : string.Empty;

            return (command, parameter);
        }

        private string GenerateCommandsTxt(bool isSigned)
        {
            StringBuilder stringBuilder = new();

            for (int i = 0; i < _commands.Length - 1; i++)
            {
                if (isSigned || _commands[i].IsAvailableToGuests)
                {
                    stringBuilder.Append($"{_commands[i].Name} - {_commands[i].Description}\n");
                }
            }
            stringBuilder.Append($"{_commands[^1].Name} - {_commands[^1].Description}");

            return stringBuilder.ToString();
        }

        private async Task StartCommandAsync(ITelegramBotClient botClient, Update update, CancellationToken ct)
        {
            var telegramUserId = update.Message.From.Id;
            var user = await _userService.GetUserAsync(telegramUserId, ct);
            var userName = update.Message.From.Username ?? "Незнакомец";

            if (user == null)
            {
                await _userService.RegisterUserAsync(telegramUserId, userName, ct);
                await botClient.SendMessage(update.Message.Chat, $"Зарегистрировал пользователя'{userName}'.", ct);
            }
            else
            {
                await botClient.SendMessage(update.Message.Chat, $"{userName} уже зарегистрирован.", ct);
            }
            
            await HelpCommandAsync(botClient, update, ct);
        }

        private async Task HelpCommandAsync(ITelegramBotClient botClient, Update update, CancellationToken ct)
        {
            var telegramUserId = update.Message.From.Id;
            var user = await _userService.GetUserAsync(telegramUserId, ct);
            var userName = update.Message.From.Username ?? "Незнакомец";

            await botClient.SendMessage(update.Message.Chat, $"{userName}, вот перечень доступных команд:\n{GenerateCommandsTxt(user != null)}", ct);
        }

        private static async Task InfoCommandAsync(ITelegramBotClient botClient, Update update, CancellationToken ct)
        {
            var userName = update.Message.From.Username ?? "Незнакомец";

            await botClient.SendMessage(update.Message.Chat, $"{userName}, я бот v.01.{DateTime.Today:yyyy} создан {DateTime.Today:dd.MM.yyyy}.", ct);
        }

        private async Task FindCommandAsync(ITelegramBotClient botClient, Update update, string namePrefix, CancellationToken ct)
        {
            var telegramUserId = update.Message.From.Id;
            var user = await _userService.GetUserAsync(telegramUserId, ct);
            var userName = update.Message.From.Username ?? "Незнакомец";

            if (user != null)
            {
                StringBuilder stringBuilder = new();

                if (!string.IsNullOrWhiteSpace(namePrefix))
                {
                    var tasks = await _toDoService.FindAsync(user, namePrefix, ct);

                    if (tasks.Count > 0)
                    {
                        for (int i = 0; i < tasks.Count; i++)
                        {
                            stringBuilder.Append($"\n{i + 1}. {tasks[i].ItemName} - {tasks[i].CreatedAt} - {tasks[i].ItemId}");
                        }

                        await botClient.SendMessage(update.Message.Chat, $"{userName}, вот перечень найденных задач{stringBuilder}", ct);
                    }
                    else
                    {
                        await botClient.SendMessage(update.Message.Chat, $"{userName}, задач, удовлетворяющих условия поиска не найдено.", ct);
                    }
                }
                else
                {
                    await botClient.SendMessage(update.Message.Chat, $"{userName}, при использовании команды бот ожидает на вход /find <префикс>", ct);
                }
            }
            else
            {
                await UnknownCommandAsync(botClient, update, ct);
            }
        }

        private async Task UnknownCommandAsync(ITelegramBotClient botClient, Update update, CancellationToken ct)
        {
            var telegramUserId = update.Message.From.Id;
            var user = await _userService.GetUserAsync(telegramUserId, ct);
            var userName = update.Message.From.Username ?? "Незнакомец";

            await botClient.SendMessage(update.Message.Chat, $"{userName}, прошу прощения. Эту команду я еще не выучил.\nВот перечень доступных команд:\n{GenerateCommandsTxt(user != null)}", ct);
        }

        private async Task AddTaskCommandAsync(ITelegramBotClient botClient, Update update, string currTask, CancellationToken ct)
        {
            var telegramUserId = update.Message.From.Id;
            var user = await _userService.GetUserAsync(telegramUserId, ct);
            var userName = update.Message.From.Username ?? "Незнакомец";

            if (user != null)
            {
                if (!string.IsNullOrWhiteSpace(currTask))
                {
                    await _toDoService.AddAsync(user, currTask, ct);
                    await botClient.SendMessage(update.Message.Chat, $"{userName}, я добавил задачу '{currTask}'", ct);
                }
                else
                {
                    await botClient.SendMessage(update.Message.Chat, $"{userName}, я не могу добавить задачу без описания", ct);
                }
            }
            else
            {
                await UnknownCommandAsync(botClient, update, ct);
            }
        }

        private async Task ShowTasksCommandAsync(ITelegramBotClient botClient, Update update, CancellationToken ct)
        {
            var telegramUserId = update.Message.From.Id;
            var user = await _userService.GetUserAsync(telegramUserId, ct);
            var userName = user?.TelegramUserName ?? "Незнакомец";

            if (user != null)
            {
                StringBuilder stringBuilder = new();
                var tasks = await _toDoService.GetActiveByUserIdAsync(user.Id, ct);

                if (tasks.Count > 0)
                {
                    for (int i = 0; i < tasks.Count; i++)
                    {
                        stringBuilder.Append($"\n{i + 1}. {tasks[i].ItemName} - {tasks[i].CreatedAt} - {tasks[i].ItemId}");
                    }
                    
                    await botClient.SendMessage(update.Message.Chat, $"{userName}, вот перечень ваших активных задач{stringBuilder}", ct);
                }
                else
                {
                    await botClient.SendMessage(update.Message.Chat, $"{userName}, у вас в списке нет актуальных задач.", ct);
                }
            }
            else
            {
                await UnknownCommandAsync(botClient, update, ct);
            }
        }

        private async Task ShowAllTasksCommandAsync(ITelegramBotClient botClient, Update update, CancellationToken ct)
        {
            var telegramUserId = update.Message.From.Id;
            var user = await _userService.GetUserAsync(telegramUserId, ct);
            var userName = user?.TelegramUserName ?? "Незнакомец";

            if (user != null)
            {
                StringBuilder stringBuilder = new();
                var tasks = await _toDoService.GetAllByUserIdAsync(user.Id, ct);

                if (tasks.Count > 0)
                {
                    for (int i = 0; i < tasks.Count; i++)
                    {
                        stringBuilder.Append($"\n{i + 1}. ({tasks[i].State}) {tasks[i].ItemName} - {tasks[i].CreatedAt} - {tasks[i].ItemId}");
                    }

                    await botClient.SendMessage(update.Message.Chat, $"{userName}, вот перечень всех ваших задач{stringBuilder}", ct);
                }
                else
                {
                    await botClient.SendMessage(update.Message.Chat, $"{userName}, у вас в списке нет никаких задач.", ct);
                }
            }
            else
            {
                await UnknownCommandAsync(botClient, update, ct);
            }
        }

        private async Task ReportCommandAsync(ITelegramBotClient botClient, Update update, CancellationToken ct)
        {
            var telegramUserId = update.Message.From.Id;
            var user = await _userService.GetUserAsync(telegramUserId, ct);
            var userName = user?.TelegramUserName ?? "Незнакомец";

            if (user != null)
            {
                var (total, completed, active, generatedAt) = await _toDoReportService.GetUserStatsAsync(user.Id, ct);

                var reportText = $"Статистика по задачам на {generatedAt:dd.MM.yyyy HH:mm:ss}.\n" +
                           $"Всего: {total}; Завершенных: {completed}; Активных: {active};";

                await botClient.SendMessage(update.Message.Chat, $"{userName}, {reportText}", ct);
            }
            else
            {
                await UnknownCommandAsync(botClient, update, ct);
            }
        }

        private async Task CompleteTaskCommandAsync(ITelegramBotClient botClient, Update update, string taskID, CancellationToken ct)
        {
            var userId = update.Message.From.Id;
            var user = await _userService.GetUserAsync(userId, ct);
            var userName = update.Message.From.Username ?? "Незнакомец";

            if (user != null)
            {
                if (Guid.TryParse(taskID, out Guid itemIdToComplete))
                {
                    await _toDoService.MarkCompletedAsync(itemIdToComplete, ct);
                    await botClient.SendMessage(update.Message.Chat, $"{userName}, я пометил задачу '{taskID}' как выполненную", ct);
                }
                else
                {
                    await botClient.SendMessage(update.Message.Chat, $"{userName}, задача с таким ID не существует или ID указан некорректно", ct);
                }
            }
            else
            {
                await UnknownCommandAsync(botClient, update, ct);
            }
        }

        private async Task RemoveTaskCommandAsync(ITelegramBotClient botClient, Update update, string taskID, CancellationToken ct)
        {
            var userId = update.Message.From.Id;
            var user = await _userService.GetUserAsync(userId, ct);
            var userName = update.Message.From.Username ?? "Незнакомец";

            if (user != null)
            {
                if (Guid.TryParse(taskID, out Guid itemIdToComplete))
                {
                    await _toDoService.DeleteAsync(itemIdToComplete, ct);
                    await botClient.SendMessage(update.Message.Chat, $"{userName}, я удалил задачу '{taskID}'", ct);
                }
                else
                {
                    await botClient.SendMessage(update.Message.Chat, $"{userName}, задача с таким ID не существует или ID указан некорректно", ct);
                }
            }
            else
            {
                await UnknownCommandAsync(botClient, update, ct);
            }
        }

        private static void ExitCommand()
        {
            Environment.Exit(0);
        }
    }
}