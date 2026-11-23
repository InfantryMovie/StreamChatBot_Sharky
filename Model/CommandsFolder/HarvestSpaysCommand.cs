using ChatBot_Sharky.Model.SoundFolder;
using ChatBot_Sharky.Model.StreamPlatformFolder;
using ChatBot_Sharky.Model.UserFolder;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBot_Sharky.Model.CommandsFolder
{
    public class HarvestSpaysCommand : BaseCommand
    {
        // Индивидуальный кулдаун каждого зрителя.
        private static readonly TimeSpan CooldownDuration =
            TimeSpan.FromMinutes(5);
        // Общий список для всех экземпляров HarvestSpaysCommand.
        private static readonly Dictionary<string, CooldownInfo> Cooldowns =
            new Dictionary<string, CooldownInfo>();

        // Защита от одновременного доступа из разных потоков.
        private static readonly object CooldownLock = new object();

        private sealed class CooldownInfo
        {
            public string Username { get; set; }
            public DateTime ExpiresAtUtc { get; set; }
        }
        public HarvestSpaysCommand()
        {
            Name = new string[] { "!собратьспайс", "#собратьспайс", "!собрать спайс", "#собрать спайс", "!харвест", "!harvest" };
            Delay = 0;
            IsRun = false;
            Amount = 50;
        }
        // Получить оставшееся время кулдауна.
        private static TimeSpan GetRemainingCooldown(string userId)
        {
            lock (CooldownLock)
            {
                if (Cooldowns.TryGetValue(userId, out var info))
                {
                    var remaining = info.ExpiresAtUtc - DateTime.UtcNow;

                    if (remaining > TimeSpan.Zero)
                        return remaining;

                    // Кулдаун закончился — удаляем старую запись.
                    Cooldowns.Remove(userId);
                }

                return TimeSpan.Zero;
            }
        }

        // Атомарная попытка запустить кулдаун.
        // Только один поток сможет успешно запустить его для userId.
        private static bool TryStartCooldown(
            string userId,
            string username,
            out TimeSpan remaining)
        {
            lock (CooldownLock)
            {
                DateTime now = DateTime.UtcNow;

                if (Cooldowns.TryGetValue(userId, out var info))
                {
                    remaining = info.ExpiresAtUtc - now;

                    if (remaining > TimeSpan.Zero)
                    {
                        // На случай изменения ника зрителя.
                        info.Username = username;
                        return false;
                    }
                }

                Cooldowns[userId] = new CooldownInfo
                {
                    Username = username,
                    ExpiresAtUtc = now.Add(CooldownDuration)
                };

                remaining = TimeSpan.Zero;
                return true;
            }
        }

        // Сбросить кулдаун всех пользователей с указанным ником.
        // Этот метод можно вызывать из Server.
        public static int ResetCooldownByUsername(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                return 0;

            username = username.Trim().TrimStart('@');

            lock (CooldownLock)
            {
                var userIds = Cooldowns
                    .Where(x => string.Equals(
                        x.Value.Username,
                        username,
                        StringComparison.OrdinalIgnoreCase))
                    .Select(x => x.Key)
                    .ToList();

                foreach (string userId in userIds)
                    Cooldowns.Remove(userId);

                return userIds.Count;
            }
        }

        // Необязательный метод для ручного сброса по UserId.
        public static bool ResetCooldownByUserId(string userId)
        {
            lock (CooldownLock)
            {
                return Cooldowns.Remove(userId);
            }
        }
        public override async Task Execute(StreamMessage message)
        {
            try
            {
                var user = await User.GetUserAsync(message.ChannelId);

                // UserId может быть числом или строкой.
                string userId =
                    Convert.ToString(
                        user.UserId,
                        CultureInfo.InvariantCulture);

                if (string.IsNullOrWhiteSpace(userId))
                    return;

                // 1. Проверяем существующий кулдаун.
                TimeSpan remaining = GetRemainingCooldown(userId);

                if (remaining > TimeSpan.Zero)
                {
                    await SendCooldownMessage(
                        user.Name,
                        remaining,
                        message.PlatformName);

                    return;
                }

                // 2. Проверяем баланс.
                if (user.Score < Amount)
                {
                    await StreamPlatform.SendMessageHandler(
                        $"@{user.Name} ваш баланс: {user.Score}, " +
                        $"стоимость команды: {Amount}",
                        message.PlatformName);

                    return;
                }

                // 3. Атомарно запускаем кулдаун.
                // Повторная проверка важна:
                // другой поток мог успеть запустить команду.
                if (!TryStartCooldown(
                    userId,
                    user.Name,
                    out remaining))
                {
                    await SendCooldownMessage(
                        user.Name,
                        remaining,
                        message.PlatformName);

                    return;
                }

                // 4. Списываем баллы.
                await user.SubtractUserScoreAsync(Amount);

                // 5. Отправляем команду Шай-Хулуду.
                var msg = new
                {
                    Message = user
                };

                await Server.SendMessage(
                    msg,
                    "shaihulud_harvest");
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage(
                    $"ошибка {ex.Message} в методе " +
                    "HarvestSpaysCommand.Execute");
            }
        }

        // Сообщение о кулдауне.
        private static async Task SendCooldownMessage(
            string username,
            TimeSpan remaining,
            string platformName)
        {
            int seconds = Math.Max(
                1,
                (int)Math.Ceiling(remaining.TotalSeconds));

            int minutes = seconds / 60;
            int restSeconds = seconds % 60;

            await StreamPlatform.SendMessageHandler(
                $"@{username}, Шай-Хулуд ещё помнит твою " +
                $"прошлую вылазку! 🪱 " +
                $"Следующая попытка через " +
                $"{minutes} мин. {restSeconds} сек.",
                platformName);
        }

        public async override Task AddCommandAsync()
        {
            await SemaphoreBaseCommand.WaitAsync();

            foreach (var item in Name)
            {
                Commands.Add(item, new HarvestSpaysCommand());
            }

            SemaphoreBaseCommand.Release();
        }
    }
}
