using ChatBot_Sharky.Model.StreamPlatformFolder;
using ChatBot_Sharky.Model.UserFolder;
using ChatBot_Sharky.Model.VoiceFolder;
using ChatBot_Sharky.ViewModel;
using SQLitePCL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ChatBot_Sharky.Model.ChallengeFolder
{
    public class SoloChallenge
    {
        public static List<SoloChallenge> Challenges = new List<SoloChallenge>();
        private static SemaphoreSlim Semaphore = new SemaphoreSlim(1,1);
        static Object BlockChallenge = new Object();

        public int IdChallenge { get; set; }
        public string CreaterName { get; set; }
        public string Description { get; set; }
        public bool IsEnd { get; set; }


        public static async Task<int> GetChallengeCount()
        {
            await Semaphore.WaitAsync();
            int result = 0;
            try
            {
                result = Challenges.Count();
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message}. В методе GetChallengeCount");
            }
            finally
            {
                Semaphore.Release();
            }
            return await Task.FromResult(result);

        }

        public static async Task DeleteChallenge(int id)
        {
            await Semaphore.WaitAsync();
            try
            {
                var challenge = new SoloChallenge();
                var exist = Challenges.Any(c => c.IdChallenge == id);
                if (!exist)
                {
                    return;
                }

                challenge = Challenges.FirstOrDefault(c => c.IdChallenge == id);
                if (challenge != null)
                {
                    Challenges.Remove(challenge);
                    await SoloChallengeViewModel.DeleteChallenge(id);
                    await DbSqlite.SqlDeleteSoloChallengeAsync(id);
                }
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message}. В методе DeleteChallenge");
            }
            finally { Semaphore.Release(); }
            
        }
        public static async Task AddChallenge(StreamMessage streamMessage)
        {
            await Semaphore.WaitAsync();
            try
            {
                var user = new User();
                user = await User.GetUserAsync(streamMessage.ChannelId);
                if (user == null)
                    return;

                var youtube = await YouTube.GetYouTube();
                if (youtube == null)
                    return;

                if (user.Score < 1000)
                {
                    await youtube.SendMessage($"@{user.Name} у тебя не хватает баллов для челленджа, стоимость услуги 1000 баллов, у тебя же {user.Score}");
                }
                else
                {
                    int id = await GetChallengeCount() + 1;
                    Challenges.Add(new SoloChallenge()
                    {
                        IdChallenge = id,
                        CreaterName = user.Name,
                        Description = streamMessage.MessageText.Trim(),
                        IsEnd = false
                    });

                    await user.SubtractUserScoreAsync(1000);
                    await DbSqlite.AddChallangeAsync(id, streamMessage.MessageText.Trim(), user.Name);
                    await youtube.SendMessage($"@{user.Name} твой челлендж добавлен в очередь.");
                    await SoloChallengeViewModel.AddChallenge(id, user.Name, streamMessage.MessageText.Trim());

                    string msg = streamMessage.MessageText.Substring(streamMessage.MessageText.IndexOf(' '), +1); // убираем начало строки, чтоб не было видно команды !солочеллендж
                    await Voice.VoiceRunAsync($"{user.Name} заказал соло челлендж: {msg}");
                    Service.SendMessage($"{user.Name} заказал соло челлендж: {msg}");
                }

            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message}. В методе AddChallenge");
            }
            finally { Semaphore.Release(); }
        }
    }
}
