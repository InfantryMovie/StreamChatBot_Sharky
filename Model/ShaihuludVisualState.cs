using ChatBot_Sharky.Model.DonationPlatformFolder;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ChatBot_Sharky.Model
{
    public sealed class ShaihuludVisualState
    {
        [JsonProperty("phase")]
        public string Phase { get; set; } = "hidden";

        [JsonProperty("x")]
        public double X { get; set; } = 120;

        [JsonProperty("heading")]
        public int Heading { get; set; } = 1;

        [JsonProperty("surface")]
        public double Surface { get; set; } = 0;

        [JsonProperty("queueCount")]
        public int QueueCount { get; set; } = 0;

        [JsonProperty("activeFood")]
        public string ActiveFood { get; set; } = null;

        [JsonProperty("homeRestUntilUtc")]
        public DateTime? HomeRestUntilUtc { get; set; } = null;

        [JsonIgnore]
        public bool IsHome { get { return Phase == "hidden"; } }
    }

    /// <summary>Модель сохранённого состояния (для JSON на диске).</summary>
    public sealed class ShaihuludSavedState
    {
        [JsonProperty("schemaVersion")]
        public int SchemaVersion { get; set; } = 1;

        [JsonProperty("totalRub")]
        public decimal TotalRub { get; set; } = 0m;

        // Последовательный номер обновления прогресса; это НЕ дедупликация донатов.
        [JsonProperty("seq")]
        public long Seq { get; set; } = 0;

        [JsonProperty("visual")]
        public ShaihuludVisualState Visual { get; set; } = new ShaihuludVisualState();

        [JsonProperty("updatedAtUtc")]
        public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;

        [JsonProperty("visualUpdatedAtUtc")]
        public DateTime? VisualUpdatedAtUtc { get; set; } = null;
    }

    /// <summary>
    /// Снимок для HTML и будущей страницы WPF. Поля stage/прогресса вычисляются
    /// автоматически из totalRub, поэтому не могут рассинхронизироваться.
    /// </summary>
    public sealed class ShaihuludSnapshot
    {
        [JsonProperty("seq")] public long Seq { get; set; }
        [JsonProperty("totalRub")] public decimal TotalRub { get; set; }
        [JsonProperty("stage")] public int Stage { get; set; }
        [JsonProperty("stageStartRub")] public decimal StageStartRub { get; set; }
        [JsonProperty("stageCostRub")] public decimal StageCostRub { get; set; }
        [JsonProperty("stageProgressRub")] public decimal StageProgressRub { get; set; }
        [JsonProperty("toNextStageRub")] public decimal ToNextStageRub { get; set; }
        [JsonProperty("nextGoalRub")] public decimal NextGoalRub { get; set; }
        [JsonProperty("finalGoalRub")] public decimal FinalGoalRub { get; set; }
        [JsonProperty("isMaxStageComplete")] public bool IsMaxStageComplete { get; set; }
        [JsonProperty("visual")] public ShaihuludVisualState Visual { get; set; }
        [JsonProperty("updatedAtUtc")] public DateTime UpdatedAtUtc { get; set; }
        [JsonProperty("visualUpdatedAtUtc")] public DateTime? VisualUpdatedAtUtc { get; set; }
    }

    /// <summary>Пакет для HTML при новом донате.</summary>
    public sealed class ShaihuludDonationEvent
    {
        [JsonProperty("seq")] public long Seq { get; set; }
        [JsonProperty("amountRub")] public decimal AmountRub { get; set; }
        [JsonProperty("donor")] public string Donor { get; set; }
        [JsonProperty("totalRub")] public decimal TotalRub { get; set; }
        [JsonProperty("stage")] public int Stage { get; set; }
    }

    /// <summary>
    /// Единственный источник сохранённого прогресса питомца.
    /// Потокобезопасный; работает даже если OBS/HTML не запущены.
    /// </summary>
    public static class ShaihuludStateStore
    {
        private static readonly decimal[] StageStarts =
        {
        0m, 1000m, 3000m, 7000m, 15000m, 31000m,
        63000m, 127000m, 255000m, 511000m, 1023000m
    };

        private static readonly SemaphoreSlim Gate = new SemaphoreSlim(1, 1);

        public static readonly string StateFilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "ShaihuludOverlay", "shaihulud-state.json");

        private static ShaihuludSavedState State = ReadFromDisk();

        public static int StageFor(decimal totalRub)
        {
            if (totalRub < 0) throw new ArgumentOutOfRangeException(nameof(totalRub));
            int stage = 1;
            while (stage < 10 && totalRub >= StageStarts[stage]) stage++;
            return stage;
        }

        // Создаём новую копию перед изменением: если запись на диск не удалась,
        // старое состояние в памяти сохраняется и не создаёт ложного прогресса.
        private static ShaihuludSavedState CopySaved(ShaihuludSavedState value)
        {
            return new ShaihuludSavedState
            {
                SchemaVersion = value.SchemaVersion,
                TotalRub = value.TotalRub,
                Seq = value.Seq,
                Visual = CopyVisual(value.Visual ?? new ShaihuludVisualState()),
                UpdatedAtUtc = value.UpdatedAtUtc,
                VisualUpdatedAtUtc = value.VisualUpdatedAtUtc
            };
        }

        /// <summary>Для нового подключения HTML к ws://localhost:7474.</summary>
        public static async Task<ShaihuludSnapshot> GetSnapshotAsync()
        {
            await Gate.WaitAsync().ConfigureAwait(false);
            try { return MakeSnapshot(State); }
            finally { Gate.Release(); }
        }

        /// <summary>
        /// Вызвать ОДИН РАЗ для уже проверенного ботом денежного доната.
        /// amountRub должен быть уже конвертирован в рубли.
        /// </summary>
        public static async Task<ShaihuludDonationEvent> AddDonationAsync(decimal amountRub, string donor)
        {
            amountRub = decimal.Round(amountRub, 2, MidpointRounding.AwayFromZero);
            if (amountRub <= 0m) throw new ArgumentOutOfRangeException(nameof(amountRub));

            await Gate.WaitAsync().ConfigureAwait(false);
            try
            {
                var next = CopySaved(State);
                next.TotalRub = checked(next.TotalRub + amountRub);
                next.Seq++;
                next.UpdatedAtUtc = DateTime.UtcNow;
                SaveToDisk(next); // сохраняем, даже если webSockets.Count == 0
                State = next;

                return new ShaihuludDonationEvent
                {
                    Seq = next.Seq,
                    AmountRub = amountRub,
                    Donor = string.IsNullOrWhiteSpace(donor) ? "Аноним" : donor.Trim(),
                    TotalRub = next.TotalRub,
                    Stage = StageFor(next.TotalRub)
                };
            }
            finally { Gate.Release(); }
        }

        /// <summary>
        /// Удобная обёртка под ваш StreamSupport. По умолчанию только Type = donation.
        /// ВАЖНО: Amount_in_user_currency должен содержать сумму именно в RUB.
        /// Если валюта пользователя не RUB, передавайте конвертированную сумму в AddDonationAsync.
        /// </summary>
        public static Task<ShaihuludDonationEvent> AddDonationAsync(StreamSupport donation)
        {
            if (donation == null ||
                !string.Equals(donation.Type, "donation", StringComparison.OrdinalIgnoreCase))
                return Task.FromResult<ShaihuludDonationEvent>(null);

            decimal rub = Convert.ToDecimal(donation.Amount_in_user_currency);
            if (rub <= 0m && string.Equals(donation.Currency, "RUB", StringComparison.OrdinalIgnoreCase))
                rub = Convert.ToDecimal(donation.Amount);
            if (rub <= 0m) return Task.FromResult<ShaihuludDonationEvent>(null);

            return AddDonationAsync(rub, donation.Name);
        }

        /// <summary>Ручная настройка суммы (для будущей WPF-страницы).</summary>
        public static async Task<ShaihuludSnapshot> SetTotalAsync(decimal totalRub)
        {
            totalRub = decimal.Round(totalRub, 2, MidpointRounding.AwayFromZero);
            if (totalRub < 0m) throw new ArgumentOutOfRangeException(nameof(totalRub));

            await Gate.WaitAsync().ConfigureAwait(false);
            try
            {
                var next = CopySaved(State);
                next.TotalRub = totalRub;
                next.Seq++;
                next.UpdatedAtUtc = DateTime.UtcNow;
                SaveToDisk(next);
                State = next;
                return MakeSnapshot(next);
            }
            finally { Gate.Release(); }
        }

        /// <summary>Сброс накопления и визуального состояния (для будущей WPF-страницы).</summary>
        public static async Task<ShaihuludSnapshot> ResetAsync()
        {
            await Gate.WaitAsync().ConfigureAwait(false);
            try
            {
                var next = CopySaved(State);
                next.TotalRub = 0m;
                next.Seq++; // не откатываем последовательность назад
                next.Visual = new ShaihuludVisualState();
                next.VisualUpdatedAtUtc = null;
                next.UpdatedAtUtc = DateTime.UtcNow;
                SaveToDisk(next);
                State = next;
                return MakeSnapshot(next);
            }
            finally { Gate.Release(); }
        }

        /// <summary>
        /// Сохранить последнюю известную позу/поведение. Это отдельный вызов от HTML;
        /// текущий HTML его ещё не отправляет. Вызывайте при смене фазы,
        /// а не из каждого кадра (60 FPS).
        /// </summary>
        public static async Task<ShaihuludSnapshot> UpdateVisualAsync(ShaihuludVisualState visual)
        {
            if (visual == null) throw new ArgumentNullException(nameof(visual));
            if (!IsKnownPhase(visual.Phase))
                throw new ArgumentException("Unknown phase: " + visual.Phase, nameof(visual));

            await Gate.WaitAsync().ConfigureAwait(false);
            try
            {
                var next = CopySaved(State);
                next.Visual = new ShaihuludVisualState
                {
                    Phase = visual.Phase,
                    X = Clamp(visual.X, 0, 2560),
                    Heading = visual.Heading < 0 ? -1 : 1,
                    Surface = Clamp(visual.Surface, 0, 1),
                    QueueCount = Math.Max(0, visual.QueueCount),
                    ActiveFood = visual.ActiveFood,
                    HomeRestUntilUtc = visual.HomeRestUntilUtc
                };
                next.VisualUpdatedAtUtc = DateTime.UtcNow;
                next.UpdatedAtUtc = DateTime.UtcNow;
                SaveToDisk(next);
                State = next;
                return MakeSnapshot(next);
            }
            finally { Gate.Release(); }
        }

        private static bool IsKnownPhase(string phase)
        {
            switch (phase)
            {
                case "hidden":
                case "emerge":
                case "idle":
                case "move":
                case "eat":
                case "dive":
                case "burrow":
                case "rise":
                case "growth":
                    return true;
                default: return false;
            }
        }

        private static double Clamp(double value, double min, double max)
        {
            if (double.IsNaN(value) || double.IsInfinity(value)) return min;
            return Math.Max(min, Math.Min(max, value));
        }

        private static ShaihuludSnapshot MakeSnapshot(ShaihuludSavedState state)
        {
            int stage = StageFor(state.TotalRub);
            decimal start = StageStarts[stage - 1];
            decimal next = StageStarts[stage];
            decimal cost = next - start;
            decimal paid = Math.Min(cost, Math.Max(0m, state.TotalRub - start));
            decimal remaining = Math.Max(0m, next - state.TotalRub);

            return new ShaihuludSnapshot
            {
                Seq = state.Seq,
                TotalRub = state.TotalRub,
                Stage = stage,
                StageStartRub = start,
                StageCostRub = cost,
                StageProgressRub = paid,
                ToNextStageRub = remaining,
                NextGoalRub = next,
                FinalGoalRub = StageStarts[10],
                IsMaxStageComplete = state.TotalRub >= StageStarts[10],
                Visual = CopyVisual(state.Visual ?? new ShaihuludVisualState()),
                UpdatedAtUtc = state.UpdatedAtUtc,
                VisualUpdatedAtUtc = state.VisualUpdatedAtUtc
            };
        }

        private static ShaihuludVisualState CopyVisual(ShaihuludVisualState visual)
        {
            return new ShaihuludVisualState
            {
                Phase = visual.Phase,
                X = visual.X,
                Heading = visual.Heading,
                Surface = visual.Surface,
                QueueCount = visual.QueueCount,
                ActiveFood = visual.ActiveFood,
                HomeRestUntilUtc = visual.HomeRestUntilUtc
            };
        }

        private static ShaihuludSavedState ReadFromDisk()
        {
            if (!File.Exists(StateFilePath)) return new ShaihuludSavedState();
            // Не обнуляем накопленные донаты молча, если JSON повреждён.
            string json = File.ReadAllText(StateFilePath, Encoding.UTF8);
            var saved = JsonConvert.DeserializeObject<ShaihuludSavedState>(json);
            if (saved == null || saved.SchemaVersion != 1 || saved.TotalRub < 0m || saved.Seq < 0)
                throw new InvalidDataException("Invalid Shaihulud state: " + StateFilePath);
            if (saved.Visual == null) saved.Visual = new ShaihuludVisualState();
            return saved;
        }

        private static void SaveToDisk(ShaihuludSavedState saved)
        {
            string dir = Path.GetDirectoryName(StateFilePath);
            if (string.IsNullOrWhiteSpace(dir)) throw new InvalidOperationException("Missing state directory");
            Directory.CreateDirectory(dir);
            string temp = StateFilePath + ".tmp";
            File.WriteAllText(temp, JsonConvert.SerializeObject(saved, Formatting.Indented), new UTF8Encoding(false));
            if (File.Exists(StateFilePath))
                File.Replace(temp, StateFilePath, StateFilePath + ".bak");
            else
                File.Move(temp, StateFilePath);
        }
    }
}
