using ChatBot_Sharky.Model;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ChatBot_Sharky.ViewModel
{
    public class DonationNotificationViewModel : INotifyPropertyChanged
    {
        public DonationNotification Model { get; }

        public DonationNotificationViewModel(DonationNotification model)
        {
            Model = model ?? throw new ArgumentNullException(nameof(model));
        }

        public AmountMode Mode => Model.Mode;
        public double? ExactAmount => Model.ExactAmount;
        public double? MinAmount => Model.MinAmount;
        public double? MaxAmount => Model.MaxAmount;
        public string MusicPath => Model.MusicPath;
        public string MusicName => Model.MusicName;

        public string DisplayAmount => Mode switch
        {
            AmountMode.Exact => $"{ExactAmount?.ToString("0.##") ?? "—"}",
            AmountMode.Range => $"{MinAmount?.ToString("0.##") ?? "0"} – {MaxAmount?.ToString("0.##") ?? "∞"}",
            _ => "—"
        };

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}