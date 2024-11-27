using ChatBot_Sharky.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ChatBot_Sharky.Model
{
    public class GameRequest
    {
        static SemaphoreSlim Semaphore = new SemaphoreSlim(1, 1);
        public static List<GameRequest> GameRequests { get; set; } = new List<GameRequest>();
        public string Id { get; set; }
        public string Request { get; set; }
        public string UserId { get; set; }
        public string UserName { get; set; }
        public string UserAvatar { get; set; }
        public string Type { get; set; }
        public GameRequest(string request, string userId, string userName, string userAvatar, string type)
        {
            Request = request;
            UserId = userId;
            UserName = userName;
            Id = Guid.NewGuid().ToString();
            UserAvatar = userAvatar;
            Type = type;
        }

        public GameRequest(string id, string request, string userId, string userName, string userAvatar, string type)
        {
            Request = request;
            UserId = userId;
            UserName = userName;
            Id = id;
            UserAvatar = userAvatar;
        }

        public static async Task AddGameRequestAsync(GameRequest gameRequest)
        {
            await Semaphore.WaitAsync();
            try
            {
                GameRequests.Add(gameRequest);
                await MainContextViewModel.AddGameRequestAsync(gameRequest);
                await DbSqlite.AddGameRequestAsync(gameRequest);
            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message}. В методе GameRequest.AddGameRequestAsync");
            }
            finally { Semaphore.Release(); }
        }

        public static async Task AddGameRequestInDbAsync(GameRequest gameRequest)
        {
            await Semaphore.WaitAsync();
            try
            {
                await MainContextViewModel.AddGameRequestAsync(gameRequest);
                GameRequests.Add(gameRequest);
            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message}. В методе GameRequest.AddGameRequestAsync");
            }
            finally { Semaphore.Release(); }
        }


        public static async Task DeleteGameRequestAsync(string id)
        {
            await Semaphore.WaitAsync();
            try
            {
                var gameRequest = GameRequests.FirstOrDefault(x => x.Id == id);
                if (gameRequest == null)
                {
                    return;
                }
                GameRequests.Remove(gameRequest);
                await DbSqlite.DeleteGameRequestAsync(gameRequest);
            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message}. В методе GameRequest.AddGameRequestAsync");
            }
            finally { Semaphore.Release(); }
        }


    }
}
