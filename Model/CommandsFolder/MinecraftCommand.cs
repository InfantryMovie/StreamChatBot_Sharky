using ChatBot_Sharky.Model.SoundFolder;
using ChatBot_Sharky.Model.StreamPlatformFolder;
using ChatBot_Sharky.Model.UserFolder;
using ChatBot_Sharky.Model.VoiceFolder;
using Microsoft.VisualBasic.ApplicationServices;
using Newtonsoft.Json.Linq;
using SQLitePCL;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;
using System.Net.WebSockets;
using WebSocketSharp;
using System.Windows.Media.Effects;
using System.Windows.Input;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using TwitchLib.Api.Helix.Models.Games;

namespace ChatBot_Sharky.Model.CommandsFolder
{
    public class MinecraftCommand
    {
        public static List<string> AccecedModForCommand { get; set; } = new List<string>(); //название модов, команды которых разрешены, если мода в списке нет, команда не подгрузится
        public static string BuffCommand { get; set; }
        public static string BuffCommandChat { get; set; }
        public static string BuffCommandGroup { get; set; }
        public static bool IsTimeOutMineCommand { get; set; }
        public static int DeadCountChangeIndex { get; set; } = 0;
        public static int LostDeadCoolDawn { get; set; } = 0;
        public string Name { get; set; }
        public bool Negative { get; set; }
        public int Amount { get; set; }
        public int DonationCost { get; set; }
        public int CoolDownTime { get; set; }
        public int CoolDown { get; set; }
        public bool IsCoolDown { get; set; }
        public string Type { get; set; } // roulette / chat / all
        public string Command { get; set; }
        public int CommandCount { get; set; }
        public string[]? GroupCommand { get; set; }
        public static bool IsDeath { get; set; }
        public static int DeathCoolDown { get; set; }
        public Uri ImgPath { get; set; }

        public static List<MinecraftCommand> minecraftCommands { get; set; } = new List<MinecraftCommand>();

        static SemaphoreSlim Semaphore { get; set; } = new SemaphoreSlim(1,1);


   
        public static async Task LoadCommands()
        {
            await Task.Factory.StartNew(async () =>
            {
                //await DbSqlite.UpdateAllMineCommandImgPath();
                await DbSqlite.LoadAllMinecraftCommandAsync();
                Service.SendMessage($"Все команды для пакостей Minecraft загружены.");

                await Server.SendMessageMinecraftCommandList(minecraftCommands, "minecraft_command", DeathCoolDown);

            });
        }

        public static string GetRandomChestCommand()
        {

            string[] chestCommands = 
                {
                    "{LootTable:'minecraft:chests/stronghold_library'}",
                    "{LootTable:'minecraft:chests/shipwreck_treasure'}",
                    "{LootTable:'minecraft:chests/abandoned_mineshaft'}",
                    "{LootTable:'minecraft:chests/bastion_treasure'}",
                    "{LootTable:'minecraft:chests/buried_treasure'}",
                };

            string chest = chestCommands[Random.Shared.Next(0, chestCommands.Length)];

            return $"[server]/setblock ~ ~1 ~ minecraft:chest{chest} destroy";
        }

        
        public static async Task RouletteMinecraftCommandRunAsync(string commandName, string userName, int rateLevel)
        {
            // rateLevel Это иксы в рулетке, если rateLevel = 2 это значит х2 от базовой команды
            // если при базовой команде должно было получится 5 зомби, при х2 будет 10, х4 20, х8 40 соответственно
            try
            {
                await Task.Run(async () =>
                {
                    if (minecraftCommands.Count == 0)
                    {
                        return;
                    }

                    commandName = "#" + commandName;

    

                    var selectedCommand = minecraftCommands.FirstOrDefault(c => c.Name == commandName);

                    if (selectedCommand == null) return;


                    var effects = new[]
                    {
                        new { Name = "#mining_fatigue", Command = "/effect give lnfantryMan minecraft:mining_fatigue 120 1" },
                        new { Name = "#levitation", Command = "/effect give lnfantryMan minecraft:levitation 30 3" },
                        new { Name = "#blindness", Command = "/effect give lnfantryMan minecraft:blindness 180 9" }, //
                        new { Name = "#speed", Command = "/effect give lnfantryMan minecraft:speed 120 255" },
                        new { Name = "#regeneration", Command = "/effect give lnfantryMan minecraft:regeneration 30 3" },
                        new { Name = "#hunger", Command = "/effect give lnfantryMan minecraft:hunger 180 5" },
                        new { Name = "#weakness", Command = "/effect give lnfantryMan minecraft:weakness 120 1" }, //
                        new { Name = "#wither", Command = "/effect give lnfantryMan minecraft:wither 120 1" },
                        new { Name = "#slowness", Command = "/effect give lnfantryMan minecraft:slowness 120 2" },
                        new { Name = "#poison", Command = "/effect give lnfantryMan minecraft:poison 60 2" }
                    }.ToList();

                    string armorIron = "{ArmorItems:[{id:\\\"minecraft:iron_boots\\\",Count:1b},{id:\\\"minecraft:iron_leggings\\\",Count:1b},{id:\\\"minecraft:iron_chestplate\\\",Count:1b},{id:\\\"minecraft:iron_helmet\\\",Count:1b}]}";

                    int amount = selectedCommand.Amount;
                    int donationCost = selectedCommand.DonationCost;
                    int coolDownTime = selectedCommand.CoolDownTime;
                    bool IsCoolDown = selectedCommand.IsCoolDown;
                    int comandCount = selectedCommand.CommandCount;
                    bool negative = selectedCommand.Negative;
                    int coolDown = selectedCommand.CoolDown;
                    string comandName = selectedCommand.Name;
                    int randomChest = 0;

                    

                    if (comandName == "#chest")
                    {
                        //тут нужно вызвать метод который выберет рандомный сундук и отправит команду на исполнение

                        //randomChest = Random.Shared.Next(1313, 1318);
                        //await CreateLocalFileForOMD(randomChest.ToString(), userName, "text");
                        await LconIntegration.SendCommandAsync(GetRandomChestCommand(), userName);
                    }
                    else
                    {
                        if (selectedCommand.GroupCommand == null)
                        {
                            for (int i = 0; i < rateLevel; i++)
                            {

                                if (rateLevel > 1)
                                {
                                    //рейт больше х1

                                    //проверка не эффект ли это?
                                    bool exist = effects.Any(e => e.Name == comandName);
                                    if (exist)
                                    {
                                        //это эффект
                                        var effect = effects.FirstOrDefault(e => e.Name == comandName);
                                        MinecraftCommand? boostedCommand = new MinecraftCommand();
                                        boostedCommand.Command = UpdateEffectDuration(selectedCommand.Command, rateLevel);
                                        boostedCommand.CommandCount = selectedCommand.CommandCount;
                                        await LconIntegration.SendMinecraftCommandAsync(boostedCommand, userName, "roulette", rateLevel);
                                    }
                                    else
                                    {
                                        //это не эффект
                                        await LconIntegration.SendMinecraftCommandAsync(selectedCommand, userName, "roulette", rateLevel);
                                        // await GetEffectForSummonAsync(selectedCommand.Command, selectedCommand.CommandCount);
                                    }
                                }
                                else
                                {
                                    //рейт х1
                                    await LconIntegration.SendMinecraftCommandAsync(selectedCommand, userName, "roulette", rateLevel);
                                    // await GetEffectForSummonAsync(selectedCommand.Command, selectedCommand.CommandCount);
                                }


                                if (negative)
                                {
                                    TrevogaSound trevogaSound = new TrevogaSound();
                                    trevogaSound.RunSound();
                                }

                            }
                        }
                        else
                        {
                            foreach (var item in selectedCommand.GroupCommand)
                            {
                                await LconIntegration.SendCommandAsync(item.Trim(), userName);
                                //await Task.Delay(1500);
                            }
                        }



                        

                        
                    }

                   
                    
                });



            }
            catch (Exception ex)
            {
                Service.SendMessage($"ошибка {ex.Message} в методе RouletteMinecraftCommandRun");
                Service.AddCrashlog(ex);
            }
        }

        static async Task GetEffectForSummonAsync(string command, int count)
        {
            //получаем базовую команду, проверяем на наличие вызова /xc summonnamed
            //если это команда вызова, нужно понять кого вызываем, и создаем команду которая на этих сущностей наложит эффекты

            try
            {
                if(!command.Contains("/xc summonnamed"))
                {
                    return;
                }

                string[] commandSplit = command.Split(' ');

                //ожидаемые команды:
                //[server]/xc summonnamed twilightforest:upper_goblin_knight nick
                //[server]/xc summonnamed minecraft:zombie nick

                string summonName = commandSplit[2]; // тут мы получаем название мода/ванилы и название монстра, пример "minecraft:zombie" / "twilightforest:upper_goblin_knight"

                string speed = $"[server]/effect give @e[type = {summonName},sort = nearest,limit = 40] minecraft:speed 100000 2";
                string strength = $"[server]/effect give @e[type = {summonName},sort = nearest,limit = 40] minecraft:strength 1000000 1";
                string resistance = $"[server]/effect give @e[type = {summonName},sort = nearest,limit = 40] minecraft:resistance 1000000 1";

                await LconIntegration.SendEffectCommandAsync(speed);
                await LconIntegration.SendEffectCommandAsync(strength);
                await LconIntegration.SendEffectCommandAsync(resistance);

            }
            catch (Exception ex)
            {
                Service.SendMessage($"Ошибка {ex.Message}. В методе MinecraftCommand.GetEffectForSummonAsync");
                Service.AddCrashlog(ex);
                
            }

        }

        static string UpdateEffectDuration(string command, int rateLevel)
        {
            // Разделяем команду на части
            var parts = command.Split(' ');

            // Проверяем, достаточно ли частей для изменения (минимум 5: /effect, give, playerName, effectName, duration, [level])
            ///effect give lnfantryMan minecraft:blindness 180 9
            if (parts.Length < 5)
            {
                return command; // Возвращаем оригинальную строку, если невозможно изменить
            }

            // Пробуем получить продолжительность и уровень эффекта
            if (int.TryParse(parts[4], out int duration))
            {
                parts[4] = Convert.ToString(duration * rateLevel);
                return string.Join(" ", parts); 
            }

            if (int.TryParse(parts[5], out int level))
            {

            }

            // Возвращаем оригинальную строку, если не удалось преобразовать продолжительность в число
            return command;
        }

        public static async void ChekerMinecraftCommand(string name, string userId, string platform)
        {
            try
            {
                await Task.Run(async () =>
                {
                    if (minecraftCommands.Count == 0)
                    {
                        return;
                    }



                    var selectedCommand = minecraftCommands.FirstOrDefault(c => c.Name == name);

                    if (selectedCommand == null)
                    {
                        return;
                    }

                    if (selectedCommand.Type == "donate") return;

                    int amount = selectedCommand.Amount;
                    int donationCost = selectedCommand.DonationCost;
                    int coolDownTime = selectedCommand.CoolDownTime;
                    bool IsCoolDown = selectedCommand.IsCoolDown;
                    bool negative = selectedCommand.Negative;
                    int coolDown = selectedCommand.CoolDown;
                    string comandName = selectedCommand.Name;
                    int randomChest = 0;

                    if (IsDeath && negative)
                    {
                        await StreamPlatform.SendMessageHandler($"Вы уже убили стримера! все негативные команды для minecraft не доступны еще {300 - DeathCoolDown} секунд ", platform);
                        return;
                    }
                    if (IsCoolDown)
                    {
                        await StreamPlatform.SendMessageHandler($"команда {name} в откате, осталось {selectedCommand.CoolDown} секунд", platform);
                        return;
                    }

                    var user = await UserFolder.User.GetUserAsync(userId);

                    if (user == null) return;
                    

                    if (user.Score < amount)
                    {
                        await StreamPlatform.SendMessageHandler($"{user.Name} у тебя не достаточно баллов, стоимость команды {name} {amount}, твой баланс {user.Score}", platform);
                        return;
                    }

                    selectedCommand.IsCoolDown = true;
                    if (comandName == "#chest")
                    {
                        await LconIntegration.SendCommandAsync(GetRandomChestCommand(), user.Name);
                    }
                    else
                    {
                        
                        await LconIntegration.SendMinecraftCommandAsync(selectedCommand, user.Name, "base", 1);
                        //await CreateLocalFileForOMD(donationCost.ToString(), user.Name, "text");
                    }

                    if (negative == true)
                    {
                        TrevogaSound trevogaSound = new TrevogaSound();
                        trevogaSound.RunSound();
                    }
                    else
                    {
                       await Voice.VoiceRunAsync($"{user.Name} отправил нам {comandName.Replace('#', ' ')}");
                    }

                    await user.SubtractUserScoreAsync(amount);
               

                    selectedCommand.CoolDown = coolDownTime;
                    int i = 0;

                    while (true)
                    {
                        if (i >= coolDownTime)
                        {
                            break;
                        }
                        else
                        {
                            selectedCommand.CoolDown--;
                            i++;
                            Server.SendMessageMinecraftCommandList(minecraftCommands, "minecraft_command_deathCoolDown", DeathCoolDown);
                            await Task.Delay(1000);
                        }
                    }

                    selectedCommand.IsCoolDown = false;
                });



            }
            catch (Exception ex)
            {
                Service.SendMessage($"ошибка {ex.Message} в методе ChekerMinecraftCommand");
                Service.AddCrashlog(ex);
            }
        }

        public static async Task ChekerMinecraftCommandInDonation(string name, int donationAmount)
        {
            try
            {
                await Task.Run(async () =>
                {
                    if (minecraftCommands.Count == 0)
                    {
                        return;
                    }



                    //var selectedCommand = minecraftCommands.FirstOrDefault(c => c.DonationCost == donationAmount);
                    var selectedCommand = minecraftCommands.FirstOrDefault(c => c.DonationCost == donationAmount && c.Type == "donate");

                    if (selectedCommand == null) return;
             

                    if (selectedCommand.Type != "donate")
                    {
                        Service.SendMessage($"Пришел донат на сумму: {donationAmount}, selectedCommand.Type: {selectedCommand.Type}, дальше не проверяю в ChekerMinecraftCommandInDonation");
                        return;
                    }

                    int amount = selectedCommand.Amount;
                    int donationCost = selectedCommand.DonationCost;
                    int coolDownTime = selectedCommand.CoolDownTime;
                    bool IsCoolDown = selectedCommand.IsCoolDown;
                    bool negative = selectedCommand.Negative;
                    int coolDown = selectedCommand.CoolDown;
                    string comandName = selectedCommand.Name;
                    int randomChest = 0;


                    if (comandName == "#chest")
                    {
                        await LconIntegration.SendCommandAsync(GetRandomChestCommand(), name);
                    }
                    else
                    {
                        if (selectedCommand.GroupCommand == null)
                        {
                            await LconIntegration.SendMinecraftCommandAsync(selectedCommand, name, "chat", 1);
                        }
                        else
                        {
                            foreach (var item in selectedCommand.GroupCommand)
                            {
                                await LconIntegration.SendCommandAsync(item, name);
                                //await Task.Delay(1500);
                            }
                        }
                        
                    }

                    if (negative == true)
                    {
                        TrevogaSound trevogaSound = new TrevogaSound();
                        trevogaSound.RunSound();
                    }
                    else
                    {
                        await Voice.VoiceRunAsync($"{name} отправил нам {comandName.Replace('#', ' ')}");
                    }
                });



            }
            catch (Exception ex)
            {
                Service.SendMessage($"ошибка {ex.Message} в методе ChekerMinecraftCommandInDonation");
                Service.AddCrashlog(ex);
            }
        }

        public static async void ChekMyDeathAndValidCommand(CancellationToken cancellationToken)
        {
            //данный метод должен проверять убили меня в майнкрафте или нет, если убили то на 5 минут запретить комманды для майна
            //чтобы у меня была передышка
            await Task.Run(async () =>
            {
                try
                {
                    Service.SendMessage("Запуск отслеживание смертей в майнкрафт.");
                    int deathCount = await ChekDeathCount();

                    while (!cancellationToken.IsCancellationRequested)
                    {
                        int dc = await ChekDeathCount();
                        if (deathCount == dc)
                        {
                            //смертей в майне столько же как и всегда
                        }
                        else
                        {

                            //кол-во смертей изменилось
                            LostDeadCoolDawn = 300;
                            DeadCountChangeIndex++;



                            //WebSocketServerStreamChat.SendMessageMinecraftCommandList(minecraftCommands, "minecraft_command");
                            TimeOutMineCommand(5);

                            deathCount = dc;

                        }
                        await Task.Delay(1000, cancellationToken).ConfigureAwait(false);
                    }
                }
                catch (OperationCanceledException)
                {
                    // Обработка случая отмены задачи
                    
                }
                catch (Exception ex)
                {

                    Service.SendMessage($"ошибка {ex.Message} в методе ChekValidCommand");
                    Service.AddCrashlog(ex);
                }
            });
        }

        public static void TimeOutMineCommand(int minute)
        {
            if (!IsTimeOutMineCommand)
            {
                IsTimeOutMineCommand = true;
                Thread thread = new Thread(async () =>
                {
                    try
                    {
                        IsDeath = true;
                        int delay = minute * 60;
                        while (true)
                        {
                            DeathCoolDown++;
                            LostDeadCoolDawn--;
                            if (LostDeadCoolDawn <= 0)
                            {
                                IsDeath = false;
                                DeathCoolDown = 0;
                                LostDeadCoolDawn = 0;
                                Server.SendMessageMinecraftCommandList(minecraftCommands, "minecraft_command_deathCoolDown", DeadCountChangeIndex);
                                IsTimeOutMineCommand = false;
                                break;
                            }
                            else
                            {
                                await Task.Delay(1000);

                            }


                            var Object = new
                            {
                                DeathCoolDown = LostDeadCoolDawn,
                                Type = "minecraft_DeathCoolDown",
                                DeathLostToUp = DeadCountChangeIndex
                            };
                            await Server.SendMessage(Object, "minecraft_command_deathCoolDown");
                        }

                    }
                    catch (Exception ex)
                    {

                        Service.SendMessage($"ошибка {ex.Message} в методе TimeOutMineCommand");
                        Service.AddCrashlog(ex);
                    }
                });
                thread.Start();

            }
        }

        public static async Task<int> ChekDeathCount()
        {
            int deathCount = 0;
            await Task.Factory.StartNew(async Task<int> () =>
            {
                try
                {
                    bool fileExist = File.Exists(@"C:\Users\Damir\curseforge\minecraft\Instances\TerraFirmaGreg-Modern\95.84.209.227_5565_deathcounter.txt");
                    if (fileExist == false)
                    {

                    }
                    else
                    {
                        string filepath = @"C:\Users\Damir\curseforge\minecraft\Instances\TerraFirmaGreg-Modern\95.84.209.227_5565_deathcounter.txt";
                        string stringCount = File.ReadAllText(filepath);
                        deathCount = Convert.ToInt32(stringCount);
                        return await Task.FromResult(deathCount);

                    }
                }
                catch (Exception ex)
                {

                    Service.SendMessage($"ошибка {ex.Message} в методе ChekDeathCount");
                    Service.AddCrashlog(ex);
                    return await Task.FromResult(0);
                }

                return await Task.FromResult(deathCount);
            });

            try
            {

                return await Task.FromResult(deathCount);
            }
            catch (Exception ex2)
            {
                Service.SendMessage($"ошибка {ex2.Message} в методе ChekDeathCount, при попытке вернуть значение вне await Task.Factory.StartNew");
                Service.AddCrashlog(ex2);
                return await Task.FromResult(0);
            }
        }

       

        public static async Task CreateLocalFileForOMD(string count, string name, string msg)
        {
            await Task.Factory.StartNew(async () =>
            {
                await Semaphore.WaitAsync();
                try
                {
                    
                        bool fileExist = File.Exists(@"CC:\CurseForge\Instances\Treehouse In a Concrete Jungle\otomd");
                        while (fileExist)
                        {
                            fileExist = File.Exists(@"C:\CurseForge\Instances\Treehouse In a Concrete Jungle\otomd");
                        }
                        if (!fileExist)
                        {
                            File.WriteAllText(@"C:\CurseForge\Instances\Treehouse In a Concrete Jungle\otomd", $"{count}\n{name}\n{msg}");
                        }
                    
                }
                catch (Exception ex)
                {
                    Service.SendMessage($"ошибка {ex.Message} в методе CreateLocalFileForOMD");
                    Service.AddCrashlog(ex);
                }
                finally { Semaphore.Release(); }
            });
        }

        public async Task UpdateAsync()
        {
            var command = minecraftCommands.FirstOrDefault(c => c.Name == this.Name);
            if (command == null)
            {
                return;
            }

            command = this;
            await DbSqlite.UpdateMinecraftCommand(command);
        }
    }
}
