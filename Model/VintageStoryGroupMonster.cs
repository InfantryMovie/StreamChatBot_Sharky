using ChatBot_Sharky.Model.CommandsFolder;
using ChatBot_Sharky.Model.VoiceFolder;
using ImageMagick;
using System;
using System.Collections.Generic;
using System.DirectoryServices.ActiveDirectory;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ChatBot_Sharky.Model
{
    public class VintageStoryGroupMonster
    {
        public int Id { get; set; }
        public string GroupName { get; set; }   
        public string[] Command { get; set; } // список команд для спавна всей банды
        public string GroupImageUrl { get; set; }
        public bool IsOn { get; set; }  // если true значит можно вызвать команду
        public double DonationCost { get; set; } 
        public string LastUse { get; set; }

        public static List<VintageStoryGroupMonster> Monsters { get; set; } = new List<VintageStoryGroupMonster>();
        static SemaphoreSlim SemaphoreSlim { get; set; } = new SemaphoreSlim(1);

        public VintageStoryGroupMonster()
        {

        }

        public async static Task CreateGroupMonsterAsync(string groupName, string[] command, string img, double donationCost)
        {
            try
            {
                var monsters = new VintageStoryGroupMonster();
                monsters.GroupName = groupName;
                monsters.Command = command;
                monsters.GroupImageUrl = img;
                monsters.IsOn = false;
                monsters.DonationCost = donationCost;
                monsters.LastUse = "01.01.1989";

                await DbSqlite.AddVintageStoryGroupMonsterAsync(monsters);
            }
            catch (Exception ex)
            {
                Service.SendMessage($"Ошибка: {ex.Message}. В методе VintageStoryGroupMonster.CreateGroupMonsterAsync");
                Service.AddCrashlog(ex, "VintageStoryGroupMonster");
            }
        }

        public async static Task<VintageStoryGroupMonster> GetReadyToSpawnGroupMonster()
        {
            await SemaphoreSlim.WaitAsync();
            VintageStoryGroupMonster monster = new VintageStoryGroupMonster();
            try
            {
                //получаем готовую для вызова группу, если такой нет будет null
                //метод нужен для проверки спавна за донат.
                monster = Monsters.FirstOrDefault(m => m.IsOn == true);

            }
            catch (Exception ex)
            {

                Service.SendMessage($"Ошибка: {ex.Message}. В методе VintageStoryGroupMonster.GetReadyToSpawnGroupMonster");
                Service.AddCrashlog(ex, "VintageStoryGroupMonster");

            }
            finally { SemaphoreSlim.Release();  }

            return monster;
        }

        public static async Task LoadAllMonstersAsync()
        {
            await SemaphoreSlim.WaitAsync();
            try
            {
                var monsters = await DbSqlite.LoadVintageStoryGroupMonsterAsync();
                if (monsters == null) return;

                foreach (var monster in monsters)
                {
                    if (DateTime.Today > DateTime.Parse(monster.LastUse))
                    {
                        Monsters.Add(monster);
                    }

                }

                
            }
            catch (Exception ex)
            {

                Service.SendMessage($"Ошибка: {ex.Message}. В методе VintageStoryGroupMonster.LoadAllMonstersAsync");
                Service.AddCrashlog(ex, "VintageStoryGroupMonster");
            }
            finally { SemaphoreSlim.Release(); }
        }

        public static async Task GroupMonsterHandlerAsync()
        {
            //общая логика групповых монстров в том что за 1 стрим можно вызвать все группы не больше 1-го раза
            //по этой причине после вызова или выхода таймера, нужно убиать из списка Monsters группу, так как на клиент будет отправляться именно список Monsters

            await Task.Run(async () => 
            {
                try
                {
                    Service.SendMessage("Запускаю обработку вызова группы монстров для VintageStory");
                    while (Monsters.Count > 0)
                    {
                        //ждем 20 минут
                        await Task.Delay(60000 * 20);
   

                        //получаем рандомную группу монстров

                        var randomGroupMonster = Monsters[Random.Shared.Next(Monsters.Count)];
                        randomGroupMonster.IsOn = true;
                        Server.SendMessageVintageStoryGroupMonster(randomGroupMonster, "vintagestory_groupmonster_select", 0);
                        Service.SendMessage($"Группа монстров: {randomGroupMonster.GroupName} готова для вызова! Стоимость {randomGroupMonster.DonationCost}руб");
                        await Voice.TextToVoice($"Группа монстров: {randomGroupMonster.GroupName} готова для вызова! Стоимость {randomGroupMonster.DonationCost}руб", "М");

                        //запускаем таймер в течении которого будт доступен вызов группы через донат
                        //дополнительно проверяем не изменилось ли поле IsOn (если придет донат для вызова, очевидно поле мы изменим на false)

                        int maxIterations = 60 * 40;
                        int index = 0;

                        while (randomGroupMonster.IsOn)
                        {
                            await Task.Delay(1000);
                            index++;
                            Server.SendMessageVintageStoryGroupMonster(randomGroupMonster, "vintagestory_groupmonster_timer", index);
                            if (index >= maxIterations) break;
                        }

                        //пришел донат или прошло установленное время для вызова группы, в любом случае тут мы убираем текущую группу из вызова

                        randomGroupMonster.IsOn = false;
                        Monsters.Remove(randomGroupMonster);
                        await randomGroupMonster.SaveAsync();
                        Server.SendMessageVintageStoryGroupMonster(randomGroupMonster, "vintagestory_groupmonster_remove", 0);
                        Service.SendMessage($"Группа монстров {randomGroupMonster.GroupName} больше не доступна сегодня");
                    }

                    Service.SendMessage("Группы монстров для VintageStory закончились");
                }
                catch (Exception ex)
                {

                    Service.SendMessage($"Ошибка: {ex.Message}. В методе VintageStoryGroupMonster.GroupMonsterHandlerAsync");
                    Service.AddCrashlog(ex, "VintageStoryGroupMonster");
                }
                
            });
        }

        public async Task SpawnAsync(string userName)
        {
            try
            {
                foreach (var item in this.Command)
                {

                    await LconIntegration.SendGroupCommandAsync(item, userName, GroupName);
                }
            }
            catch (Exception ex)
            {

                Service.SendMessage($"Ошибка: {ex.Message}. В методе VintageStoryGroupMonster.SpawnAsync");
                Service.AddCrashlog(ex, "VintageStoryGroupMonster");
            }
        }

        public async Task SaveAsync()
        {
            try
            {
                await DbSqlite.UpdateVintageStoryGroupMonsterAsync(this);
            }
            catch (Exception ex)
            {

                Service.SendMessage($"Ошибка: {ex.Message}. В методе VintageStoryGroupMonster.SaveAsync");
                Service.AddCrashlog(ex, "VintageStoryGroupMonster");
            }
        }
    }
}
