using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms.VisualStyles;
using EdgeTtsSharp;

namespace ChatBot_Sharky.Model
{
    public class EdgeTTS
    {
        // Доступные русские голоса
        public const string Dmitry = "ru-RU-DmitryNeural";
        public const string Svetlana = "ru-RU-SvetlanaNeural";

        // Голос по умолчанию
        public string Voice { get; private set; } = Dmitry;

        // Папка для сохранения аудиофайлов
        public string OutputFolder { get; }

        // Ограничиваем одновременную генерацию
        private static readonly SemaphoreSlim _semaphore =
            new SemaphoreSlim(1, 1);

        // Минимальная пауза между генерациями
        private static DateTime _lastRequest = DateTime.MinValue;

        public int RequestDelayMs { get; set; } = 1000;

        // Конструктор
        public EdgeTTS(string voice = Dmitry)
        {
            SetVoice(voice);

            OutputFolder = Path.Combine(
                AppContext.BaseDirectory,
                "EdgeTTS"
            );

            Directory.CreateDirectory(OutputFolder);
        }

        // ==========================================
        // ИЗМЕНЕНИЕ ГОЛОСА
        // ==========================================

        public void SetVoice(string voice)
        {
            if (string.IsNullOrWhiteSpace(voice))
                throw new ArgumentException("Голос не указан.");

            Voice = voice;
        }

        // ==========================================
        // ГЕНЕРАЦИЯ И ПОЛУЧЕНИЕ АУДИОФАЙЛА
        // ==========================================

        public async Task<string> GenerateAudioAsync(
            string text,
            string? voice = null)
        {
            if (string.IsNullOrWhiteSpace(text))
                throw new ArgumentException("Текст пустой.");

            // Выбираем голос для текущего сообщения
            string selectedVoice = voice ?? Voice;

            await _semaphore.WaitAsync();

            string PATH = string.Empty;

            try
            {
                // Соблюдаем интервал между запросами
                double elapsed =
                    (DateTime.UtcNow - _lastRequest)
                    .TotalMilliseconds;

                if (elapsed < RequestDelayMs)
                {
                    await Task.Delay(
                        (int)(RequestDelayMs - elapsed)
                    );
                }

                Directory.CreateDirectory(OutputFolder);

                // Создаём уникальное имя файла
                string fileName =
                    $"tts_{DateTime.Now:yyyyMMdd_HHmmss_fff}_" +
                    $"{Guid.NewGuid():N}.mp3";

                // ПОЛНЫЙ ПУТЬ К АУДИОФАЙЛУ
                PATH = Path.Combine(OutputFolder, fileName);

                // Получаем выбранный голос
                var ttsVoice = await EdgeTts.GetVoice(
                    selectedVoice
                );

                _lastRequest = DateTime.UtcNow;

                // Отправляем текст и сохраняем MP3
                await ttsVoice.SaveAudioToFile(text, PATH);

                // Проверяем, что файл действительно создан
                if (!File.Exists(PATH))
                    throw new IOException(
                        "Аудиофайл не был создан."
                    );

                if (new FileInfo(PATH).Length == 0)
                    throw new IOException(
                        "Аудиофайл оказался пустым."
                    );

                // ======================================
                // АУДИОФАЙЛ ГОТОВ!
                // PATH содержит полный путь к файлу.
                //
                // ЗДЕСЬ МОЖНО ВЫЗВАТЬ ТВОЙ МЕТОД:
                //
                // PlayAudio(PATH);
                //
                // ======================================

                return PATH;
            }
            catch (Exception ex)
            {
                // Удаляем повреждённый или неполный файл
                if (!string.IsNullOrEmpty(PATH))
                {
                    try
                    {
                        if (File.Exists(PATH))
                            File.Delete(PATH);
                    }
                    catch
                    {
                        // Не скрываем исходную ошибку
                    }
                }

                throw new InvalidOperationException(
                    $"Ошибка Edge TTS: {ex.Message}", ex
                );
            }
            finally
            {
                _semaphore.Release();
            }
        }

        // ==========================================
        // УДАЛЕНИЕ АУДИОФАЙЛА
        // ==========================================

        public void DeleteAudio(string path)
        {
            if (File.Exists(path))
                File.Delete(path);
        }
    }
}
