using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ChatBot_Sharky.Model
{
    public static class DonationNotificationStorage
    {
        private const int CurrentVersion = 1;

        private static string FilePath =>
            Path.Combine(AppContext.BaseDirectory, "notifications.json");

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            Converters = { new JsonStringEnumConverter() }
        };

        public static void Save(IEnumerable<DonationNotification> notifications)
        {
            try
            {
                var dto = new StorageDto();
                foreach (var n in notifications)
                {
                    dto.Notifications.Add(new NotificationDto
                    {
                        Mode = n.Mode,
                        ExactAmount = n.ExactAmount,
                        MinAmount = n.MinAmount,
                        MaxAmount = n.MaxAmount,
                        MusicPath = n.MusicPath,
                        MusicName = n.MusicName
                    });
                }

                var json = JsonSerializer.Serialize(dto, JsonOptions);

                // Атомарная запись: пишем во временный файл и подменяем
                var tmp = FilePath + ".tmp";
                File.WriteAllText(tmp, json);
                File.Replace(tmp, FilePath, null);
            }
            catch (Exception ex)
            {
                Service.SendMessage($"[Storage] Ошибка сохранения: {ex.Message}");
                Service.AddCrashlog(ex);
            }
        }

        public static List<DonationNotification> Load()
        {
            if (!File.Exists(FilePath))
                return new List<DonationNotification>();

            try
            {
                var json = File.ReadAllText(FilePath);
                var dto = JsonSerializer.Deserialize<StorageDto>(json, JsonOptions)
                          ?? new StorageDto();

                var result = new List<DonationNotification>();
                foreach (var n in dto.Notifications)
                {
                    result.Add(new DonationNotification
                    {
                        Mode = n.Mode,
                        ExactAmount = n.ExactAmount,
                        MinAmount = n.MinAmount,
                        MaxAmount = n.MaxAmount,
                        MusicPath = n.MusicPath,
                        MusicName = n.MusicName
                    });
                }
                return result;
            }
            catch (Exception ex)
            {
                Service.SendMessage($"[Storage] Ошибка загрузки: {ex.Message}");
                Service.AddCrashlog(ex);
                return new List<DonationNotification>();
            }
        }

        // --- DTO для сериализации (отдельно от модели) ---
        private class StorageDto
        {
            public int Version { get; set; } = CurrentVersion;
            public List<NotificationDto> Notifications { get; set; } = new();
        }

        private class NotificationDto
        {
            public AmountMode Mode { get; set; }
            public double? ExactAmount { get; set; }
            public double? MinAmount { get; set; }
            public double? MaxAmount { get; set; }
            public string MusicPath { get; set; }
            public string MusicName { get; set; }
        }
    }
}