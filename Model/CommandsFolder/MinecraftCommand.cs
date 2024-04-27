using ChatBot_Sharky.Model.SoundFolder;
using ChatBot_Sharky.Model.StreamPlatformFolder;
using ChatBot_Sharky.Model.UserFolder;
using ChatBot_Sharky.Model.VoiceFolder;
using SQLitePCL;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ChatBot_Sharky.Model.CommandsFolder
{
    public class MinecraftCommand
    {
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
        public static bool IsDeath { get; set; }
        public static int DeathCoolDown { get; set; }

        public static List<MinecraftCommand> minecraftCommands { get; set; } = new List<MinecraftCommand>();

        static SemaphoreSlim Semaphore { get; set; } = new SemaphoreSlim(1,1);

        public static async Task LoadCommands()
        {
            await Task.Factory.StartNew(async () =>
            {
                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#spider",
                    Amount = 15,
                    DonationCost = 90,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#zombie",
                    Amount = 40,
                    DonationCost = 100,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#skeleton",
                    Amount = 45,
                    DonationCost = 110,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true
                });

                

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#regen",
                    Amount = 168,
                    DonationCost = 336,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = false
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#hunger",
                    Amount = 169,
                    DonationCost = 337,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#brute",
                    Amount = 100,
                    DonationCost = 200,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#axe",
                    Amount = 1000,
                    DonationCost = 339,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = false
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#pickaxe",
                    Amount = 1000,
                    DonationCost = 340,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = false
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#bread",
                    Amount = 500,
                    DonationCost = 341,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = false
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#block",
                    Amount = 500,
                    DonationCost = 344,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = false
                });

              


                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#brutex5",
                    Amount = 450,
                    DonationCost = 600,
                    CoolDownTime = 60,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#speed",
                    Amount = 808,
                    DonationCost = 808,
                    CoolDownTime = 60,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true
                });
               

               

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#boat",
                    Amount = 1000,
                    DonationCost = 1000,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = false
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#chest",
                    Amount = 1313,
                    DonationCost = 1313,
                    CoolDownTime = 60,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = false
                });



                await Server.SendMessageMinecraftCommandList(minecraftCommands, "minecraft_command", DeathCoolDown);

            });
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

                    /*if (minecraftCommands.Any(c => c.Name != name))
                    {
                        return;
                    }*/

                    var selectedCommand = minecraftCommands.FirstOrDefault(c => c.Name == name);

                    if (selectedCommand == null)
                    {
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

                    if (IsDeath && negative)
                    {
                        await StreamPlatform.SendMessageToAllPlatforms($"Вы уже убили стримера! все негативные команды для minecraft не доступны еще {300 - DeathCoolDown} секунд ", "all");
                        return;
                    }
                    if (IsCoolDown)
                    {
                        await StreamPlatform.SendMessageToAllPlatforms($"команда {name} в откате, осталось {selectedCommand.CoolDown} секунд", "all");
                        return;
                    }

                    var user = await User.GetUserAsync(userId);

                    if (user == null)
                    {
                        return;
                    }

                    if (user.Score < amount)
                    {
                        await StreamPlatform.SendMessageToAllPlatforms($"{user.Name} у тебя не достаточно баллов, стоимость команды {name} {amount}, твой баланс {user.Score}", "all");
                        return;
                    }

                    selectedCommand.IsCoolDown = true;
                    if (comandName == "#chest")
                    {

                        randomChest = Random.Shared.Next(1313, 1318);
                        await CreateLocalFileForOMD(randomChest.ToString(), user.Name, "text");
                    }
                    else
                    {
                        await CreateLocalFileForOMD(donationCost.ToString(), user.Name, "text");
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


        public static async void ChekValidCommand()
        {
            //данный метод должен проверять убили меня в майнкрафте или нет, если убили то на 5 минут запретить комманды для майна
            //чтобы у меня была передышка
            await Task.Run(async () =>
            {
                try
                {
                    int deathCount = await ChekDeathCount();

                    while (true)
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
                        await Task.Delay(1000);
                    }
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
                    bool fileExist = File.Exists(@"C:\CurseForge\Instances\SteamPunk [LPS]\94.140.246.228_25567_deathcounter.txt");
                    if (fileExist == false)
                    {

                    }
                    else
                    {
                        string filepath = @"C:\CurseForge\Instances\SteamPunk [LPS]\94.140.246.228_25567_deathcounter.txt";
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
                    
                        bool fileExist = File.Exists(@"C:\CurseForge\Instances\SteamPunk [LPS]\otomd");
                        while (fileExist)
                        {
                            fileExist = File.Exists(@"C:\CurseForge\Instances\SteamPunk [LPS]\otomd");
                        }
                        if (!fileExist)
                        {
                            File.WriteAllText(@"C:\CurseForge\Instances\SteamPunk [LPS]\otomd", $"{count}\n{name}\n{msg}");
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
    }
}
