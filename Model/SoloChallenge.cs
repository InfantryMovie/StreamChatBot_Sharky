using ChatBot_Sharky.Model.UserFolder;
using ChatBot_Sharky.ViewModel;
using SQLitePCL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ChatBot_Sharky.Model
{
    public class SoloChallenge
    {
        public static List<SoloChallenge> Challenges = new List<SoloChallenge>();
        private static SemaphoreSlim Semaphore = new SemaphoreSlim(1, 1);

        int idChallenge;
        string createrName;
        string description;
        bool isEnd;

        public int IdChallenge { get; set; }
        public string CreaterName { get; set; }
        public string Description { get; set; }
        public bool IsEnd { get; set; }

        public static async Task Add(int id, string name, string msg)
        {
            await Semaphore.WaitAsync();
            try
            {
                Challenges.Add(new SoloChallenge()
                {
                    IdChallenge = id,
                    CreaterName = name,
                    Description = msg,
                    IsEnd = false
                });

            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message}. В методе SoloChallenge.Add");
            }
            finally { Semaphore.Release(); }
        }
        public static async Task<int> GetChallengeCount()
        {
            await Semaphore.WaitAsync();
            int result = 0;
            try
            {
                await Task.Run(() =>
                {
                    result = Challenges.Count();

                });

                return await Task.FromResult(result);
            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message}. В методе GetChallengeCount");
                return await Task.FromResult(result);
            }
            finally { Semaphore.Release(); }

        }

        public static async Task DeleteChallenge(int id)
        {
            await Task.Run(async () =>
            {
                await Semaphore.WaitAsync();
                try
                {
                    var challenge = new SoloChallenge();
                    var exist = Challenges.Any(c => c.IdChallenge == id);
                    if (exist)
                    {
                        challenge = Challenges.FirstOrDefault(c => c.IdChallenge == id);
                        if (challenge != null)
                        {

                            Challenges.Remove(challenge);

                        }
                    }

                    if (challenge != null)
                    {
                        await SoloChallengeViewModel.DeleteChallenge(id);
                        await DbSqlite.SqlDeleteSoloChallengeAsync(id);

                    }
                }
                catch (Exception ex)
                {
                    Service.AddCrashlog(ex);
                    Service.SendMessage($"Ошибка: {ex.Message}. В методе DeleteChallenge");
                    
                }
                finally { Semaphore.Release();}
                
            });
        }
        
    }
}
