using ChatBot_Sharky.Model.SoundFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBot_Sharky.Model
{
    public enum AmountMode
    {
        Exact,
        Range
    }
    public class DonationNotification
    {
        public AmountMode Mode { get; set; } = AmountMode.Exact;
        public double? ExactAmount { get; set; }
        public double? MinAmount { get; set; }
        public double? MaxAmount { get; set; }

        public string MusicPath { get; set; }
        public string MusicName { get; set; }
        public static List<DonationNotification> Notifications { get; set; } = new List<DonationNotification>();

        public bool Matches(double amount) => Mode switch
        {
            AmountMode.Exact => ExactAmount.HasValue && Math.Abs(amount - ExactAmount.Value) < 0.01,
            AmountMode.Range => amount >= (MinAmount ?? 0) && amount <= (MaxAmount ?? double.MaxValue),
            _ => false
        };

        public static async Task<bool> TryPlayAsync(double amount)
        {
            var match = Notifications
                .Where(n => n.Matches(amount))
                .OrderByDescending(n => n.Mode == AmountMode.Exact)
                .FirstOrDefault();

            if (match is null) return false;

            try
            {
                await SoundQueue.RunBasicSound(match.MusicPath);
                return true;
            }
            catch (Exception ex)
            {
                Service.SendMessage($"[DonationNotification] {ex.Message}");
                Service.AddCrashlog(ex);
                return false;
            }
        }
    }

    
}
