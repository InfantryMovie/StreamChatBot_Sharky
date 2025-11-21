using ChatBot_Sharky.Model.CommandsFolder;
using ChatBot_Sharky.Model.SoundFolder;
using ChatBot_Sharky.Model.VoiceFolder;
using ChatBot_Sharky.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ChatBot_Sharky.Model
{
    public class MinecraftGroupMonster
    {

        public int Id { get; set; }
        public string GroupName { get; set; }
        public string[] Command { get; set; } // список команд для спавна всей банды
        public string GroupImageUrl { get; set; }
        public bool IsOn { get; set; }  // если true значит можно вызвать команду
        public double DonationCost { get; set; }
        public string LastUse { get; set; }

        public static List<MinecraftGroupMonster> Monsters { get; set; } = new List<MinecraftGroupMonster>();
        static SemaphoreSlim SemaphoreSlim { get; set; } = new SemaphoreSlim(1);

        public MinecraftGroupMonster()
        {

        }

        public async static Task CreateGroupMonsterAsync(string groupName, string[] command, string img, double donationCost)
        {
            try
            {
                var monsters = new MinecraftGroupMonster();
                monsters.GroupName = groupName;
                monsters.Command = command;
                monsters.GroupImageUrl = img;
                monsters.IsOn = false;
                monsters.DonationCost = donationCost;
                monsters.LastUse = "01.01.1989";

                await DbSqlite.AddMinecraftGroupMonsterAsync(monsters);
            }
            catch (Exception ex)
            {
                Service.SendMessage($"Ошибка: {ex.Message}. В методе MinecraftGroupMonster.CreateGroupMonsterAsync");
                Service.AddCrashlog(ex, "MinecraftGroupMonster");
            }
        }

        public async static Task<MinecraftGroupMonster> GetReadyToSpawnGroupMonster()
        {
            await SemaphoreSlim.WaitAsync();
            MinecraftGroupMonster monster = new MinecraftGroupMonster();
            try
            {
                //получаем готовую для вызова группу, если такой нет будет null
                //метод нужен для проверки спавна за донат.
                monster = Monsters.FirstOrDefault(m => m.IsOn == true);

            }
            catch (Exception ex)
            {

                Service.SendMessage($"Ошибка: {ex.Message}. В методе MinecraftGroupMonster.GetReadyToSpawnGroupMonster");
                Service.AddCrashlog(ex, "MinecraftGroupMonster");

            }
            finally { SemaphoreSlim.Release(); }

            return monster;
        }

        public static async Task LoadAllMonstersAsync()
        {
            await SemaphoreSlim.WaitAsync();
            try
            {
                var monsters = await DbSqlite.LoadMinecraftGroupMonsterAsync();
                if (monsters == null) return;

                foreach (var monster in monsters)
                {
                    if (DateTime.Today > DateTime.Parse(monster.LastUse))
                    {
                        Monsters.Add(monster);
                        await SettingMainContext.AddGroupMonstersViewModelAsyns(monster);
                    }

                }


            }
            catch (Exception ex)
            {

                Service.SendMessage($"Ошибка: {ex.Message}. В методе MinecraftGroupMonster.LoadAllMonstersAsync");
                Service.AddCrashlog(ex, "MinecraftGroupMonster");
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
                    Service.SendMessage("Запускаю обработку вызова группы монстров для Minecraft");
                    while (Monsters.Count > 0)
                    {
                        //ждем 20 минут
                        await Task.Delay(60000 * 20);
                        //await Task.Delay(10000);


                        //получаем рандомную группу монстров

                        var randomGroupMonster = Monsters[Random.Shared.Next(Monsters.Count)];
                        randomGroupMonster.IsOn = true;

                        Server.SendMessageMinecraftGroupMonster(randomGroupMonster, "minecraft_groupmonster_select", 0);

                        await SoundQueue.RunBasicSound(@"C:\Users\Damir\Documents\Project\в разработке\ChatBot_Sharky\marsh.wav");
                        await Task.Delay(2000);

                        Service.SendMessage($"Группа монстров: {randomGroupMonster.GroupName} готова для вызова! Стоимость {randomGroupMonster.DonationCost}руб");
                        await StreamPlatformFolder.StreamPlatform.SendMessageToAllPlatforms($"Группа монстров: {randomGroupMonster.GroupName} готова для вызова! Стоимость {randomGroupMonster.DonationCost}руб","all");
                        await Voice.TextToVoice($"Группа монстров: {randomGroupMonster.GroupName} готова для вызова! Стоимость {randomGroupMonster.DonationCost}руб", "М");

                        //запускаем таймер в течении которого будт доступен вызов группы через донат
                        //дополнительно проверяем не изменилось ли поле IsOn (если придет донат для вызова, очевидно поле мы изменим на false)

                        int maxIterations = 60 * 40;
                        int index = 0;

                        while (randomGroupMonster.IsOn)
                        {
                            await Task.Delay(1000);
                            index++;
                            Server.SendMessageMinecraftGroupMonster(randomGroupMonster, "minecraft_groupmonster_timer", index);
                            if (index >= maxIterations) break;
                        }
                        await SoundQueue.RunBasicSound(@"C:\Users\Damir\Documents\Project\в разработке\ChatBot_Sharky\marsh.wav");
                        //пришел донат или прошло установленное время для вызова группы, в любом случае тут мы убираем текущую группу из вызова

                        randomGroupMonster.IsOn = false;
                        Monsters.Remove(randomGroupMonster);
                        await randomGroupMonster.SaveAsync();
                        Server.SendMessageMinecraftGroupMonster(randomGroupMonster, "minecraft_groupmonster_remove", 0);
                        Service.SendMessage($"Группа монстров {randomGroupMonster.GroupName} больше не доступна сегодня");
                        await StreamPlatformFolder.StreamPlatform.SendMessageToAllPlatforms($"Группа монстров {randomGroupMonster.GroupName} больше не доступна сегодня", "all");
                    }

                    Service.SendMessage("Группы монстров для Minecraft закончились");
                    await StreamPlatformFolder.StreamPlatform.SendMessageToAllPlatforms($"Группы монстров для Minecraft закончились", "all");
                }
                catch (Exception ex)
                {

                    Service.SendMessage($"Ошибка: {ex.Message}. В методе MinecraftGroupMonster.GroupMonsterHandlerAsync");
                    Service.AddCrashlog(ex, "MinecraftGroupMonster");
                }

            });
        }

        public async Task SpawnAsync(string userName)
        {
            try
            {
                foreach (var item in this.Command)
                {
                    string noDespawnAtribute = " {PersistenceRequired:1b}";
                    string cmd = item;
                    cmd += noDespawnAtribute;
                    int hp = Random.Shared.Next(200, 500);
                    int attackSpeed = Random.Shared.Next(15, 40);
                    int armor = Random.Shared.Next(3, 5);
                    if (item.Contains("grimoireofgaia")) armor = Random.Shared.Next(10, 25);
                    int attackPower = Random.Shared.Next(25, 50);
                    string buffAtribute = $" \"tough2\" \"{hp},{hp},{attackSpeed},{armor},{attackPower},0.2\"";
                    cmd += buffAtribute;
                    await LconIntegration.SendGroupCommandAsync(cmd, userName, GroupName);
                }
            }
            catch (Exception ex)
            {

                Service.SendMessage($"Ошибка: {ex.Message}. В методе MinecraftGroupMonster.SpawnAsync");
                Service.AddCrashlog(ex, "MinecraftGroupMonster");
            }
        }

        public async Task SaveAsync()
        {
            try
            {
                await DbSqlite.UpdateMinecraftGroupMonsterAsync(this);
            }
            catch (Exception ex)
            {

                Service.SendMessage($"Ошибка: {ex.Message}. В методе MinecraftGroupMonster.SaveAsync");
                Service.AddCrashlog(ex, "MinecraftGroupMonster");
            }
        }
    }
}
