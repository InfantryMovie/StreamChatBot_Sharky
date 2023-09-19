using ChatBot_Sharky.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Documents;

namespace ChatBot_Sharky.ViewModel
{
    public class SoloChallengeViewModel : INotifyPropertyChanged, IComparable<SoloChallengeViewModel>
    {
        public event PropertyChangedEventHandler PropertyChanged;
        public static ObservableCollection<SoloChallengeViewModel> SoloChallenges = new ObservableCollection<SoloChallengeViewModel>();
        static SemaphoreSlim Semaphore = new SemaphoreSlim(1,1);

        int id;
        string name;
        string description;
        bool isEnd;

        public int Id
        {
            get { return id; }
            set
            {
                id = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.Id)));
            }
        }

        public string Name
        {
            get { return name; }
            set
            {
                name = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.Name)));
            }
        }

        public string Description
        {
            get { return description; }
            set
            {
                description = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.Description)));
            }
        }

        public bool IsEnd
        {
            get { return isEnd; }
            set
            {
                isEnd = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.isEnd)));
            }
        }

        public static async Task AddChallenge(int id, string name, string description)
        {
            await Semaphore.WaitAsync();
            try
            {
                await System.Windows.Application.Current.Dispatcher.BeginInvoke(() =>
                {
                    SoloChallenges.Add(new SoloChallengeViewModel() { Id = id, Name = name, Description = description, IsEnd = false });
                });
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message}. В методе SoloChallengeViewModel.AddChallenge");

            }
            finally { Semaphore.Release(); }
        }
        public static async Task DeleteChallenge(int id)
        {
            await Semaphore.WaitAsync();
            try
            {
                await System.Windows.Application.Current.Dispatcher.BeginInvoke(() =>
                {
                    var exist = SoloChallenges.Any(c => c.Id == id);
                    if (!exist)
                    {
                        return;
                    }

                    var challenge = SoloChallenges.FirstOrDefault(c => c.Id == id);
                    if (challenge != null)
                    {
                        SoloChallenges.Remove(challenge);
                    }
                });
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message}. В методе SoloChallengeViewModel.DeleteChallenge");
                
            }
            finally { Semaphore.Release(); }
            
        }

        public int CompareTo(SoloChallengeViewModel? other)
        {
            return other.Id.CompareTo(this.Id);
        }

    }
}
