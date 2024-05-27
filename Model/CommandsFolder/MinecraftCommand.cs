using ChatBot_Sharky.Model.SoundFolder;
using ChatBot_Sharky.Model.StreamPlatformFolder;
using ChatBot_Sharky.Model.UserFolder;
using ChatBot_Sharky.Model.VoiceFolder;
using Microsoft.VisualBasic.ApplicationServices;
using SQLitePCL;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;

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
                    Amount = 270,
                    DonationCost = 90,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#zombie",
                    Amount = 300,
                    DonationCost = 100,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#skeleton",
                    Amount = 330,
                    DonationCost = 110,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#brute",
                    Amount = 600,
                    DonationCost = 200,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true
                });


                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#regen",
                    Amount = 1008,
                    DonationCost = 336,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = false
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#hunger",
                    Amount = 1011,
                    DonationCost = 337,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true
                });

               

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#axe",
                    Amount = 1017,
                    DonationCost = 339,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = false
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#pickaxe",
                    Amount = 1020,
                    DonationCost = 340,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = false
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#bread",
                    Amount = 1023,
                    DonationCost = 341,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = false
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#boat",
                    Amount = 1029,
                    DonationCost = 343,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = false
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#sheepx5",
                    Amount = 1032,
                    DonationCost = 344,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = false
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#chickenx5",
                    Amount = 1038,
                    DonationCost = 346,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = false
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#deerx5",
                    Amount = 1041,
                    DonationCost = 347,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = false
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#boarx5",
                    Amount = 1044,
                    DonationCost = 348,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = false
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#beex5",
                    Amount = 1047 ,
                    DonationCost = 349,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = false
                });


                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#weakness",
                    Amount = 1050,
                    DonationCost = 350,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#wither",
                    Amount = 1053,
                    DonationCost = 351,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#slowness",
                    Amount = 1056,
                    DonationCost = 352,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#poison",
                    Amount = 1059,
                    DonationCost = 353,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#miningfatigue",
                    Amount = 1062,
                    DonationCost = 354,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#levitation",
                    Amount = 1065,
                    DonationCost = 355,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true
                });






                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#spiderx5",
                    Amount = 1290,
                    DonationCost = 430,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#zombiex5",
                    Amount = 1470,
                    DonationCost = 490,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#drownedx5",
                    Amount = 1473,
                    DonationCost = 491,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#winterwolfx5",
                    Amount = 1653,
                    DonationCost = 551,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#goblinknightx5",
                    Amount = 1656,
                    DonationCost = 552,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#trollx5",
                    Amount = 1659,
                    DonationCost = 553,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#blockchaingoblinx5",
                    Amount = 1662,
                    DonationCost = 554,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#carminitegolemx5",
                    Amount = 1668,
                    DonationCost = 556,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#deathtomex5",
                    Amount = 1672,
                    DonationCost = 557,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#mistwolfx5",
                    Amount = 1675,
                    DonationCost = 558,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#pinchbeetlex5",
                    Amount = 1678,
                    DonationCost = 559,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#rotwalkerx5",
                    Amount = 1682,
                    DonationCost = 560,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#rotlingx5",
                    Amount = 1685,
                    DonationCost = 561,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#rotbeastx5",
                    Amount = 1688,
                    DonationCost = 562,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#hoglinx5",
                    Amount = 1692,
                    DonationCost = 563,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true
                });


                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#skeletonx5",
                    Amount = 2700,
                    DonationCost = 540,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#cowx5",
                    Amount = 1635,
                    DonationCost = 545,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = false
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#catx5",
                    Amount = 1638,
                    DonationCost = 546,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = false
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#camelx5",
                    Amount = 1638,
                    DonationCost = 547,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = false
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#blazex5",
                    Amount = 9999,
                    DonationCost = 3333,
                    CoolDownTime = 60,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#brutex5",
                    Amount = 1800,
                    DonationCost = 600,
                    CoolDownTime = 60,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true
                });


                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#blindness",
                    Amount = 1830,
                    DonationCost = 610,
                    CoolDownTime = 60,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#vindicatorx5",
                    Amount = 2160,
                    DonationCost = 720,
                    CoolDownTime = 60,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#creeperx5",
                    Amount = 2340,
                    DonationCost = 780,
                    CoolDownTime = 60,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#speed",
                    Amount = 2424,
                    DonationCost = 808,
                    CoolDownTime = 60,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true
                });
               
                

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#chest",
                    Amount = 3939,
                    DonationCost = 1313,
                    CoolDownTime = 60,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = false
                });

                await Server.SendMessageMinecraftCommandList(minecraftCommands, "minecraft_command", DeathCoolDown);

            });
        }


        public static async void RouletteMinecraftCommandRun(string commandName, string userName)
        {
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


                    if (comandName == "#chest")
                    {

                        randomChest = Random.Shared.Next(1313, 1318);
                        await CreateLocalFileForOMD(randomChest.ToString(), "[Рулетка]", "text");
                    }
                    else
                    {
                        await CreateLocalFileForOMD(donationCost.ToString(), userName, "text");
                    }

                    if (negative)
                    {
                        TrevogaSound trevogaSound = new TrevogaSound();
                        trevogaSound.RunSound();
                    }
                    
                });



            }
            catch (Exception ex)
            {
                Service.SendMessage($"ошибка {ex.Message} в методе RouletteMinecraftCommandRun");
                Service.AddCrashlog(ex);
            }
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
                        await StreamPlatform.SendMessageHandler($"Вы уже убили стримера! все негативные команды для minecraft не доступны еще {300 - DeathCoolDown} секунд ", platform);
                        return;
                    }
                    if (IsCoolDown)
                    {
                        await StreamPlatform.SendMessageHandler($"команда {name} в откате, осталось {selectedCommand.CoolDown} секунд", platform);
                        return;
                    }

                    var user = await UserFolder.User.GetUserAsync(userId);

                    if (user == null)
                    {
                        return;
                    }

                    if (user.Score < amount)
                    {
                        await StreamPlatform.SendMessageHandler($"{user.Name} у тебя не достаточно баллов, стоимость команды {name} {amount}, твой баланс {user.Score}", platform);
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
                    bool fileExist = File.Exists(@"C:\CurseForge\Instances\Treehouse In a Concrete Jungle\94.140.246.228_25567_deathcounter.txt");
                    if (fileExist == false)
                    {

                    }
                    else
                    {
                        string filepath = @"C:\CurseForge\Instances\Treehouse In a Concrete Jungle\94.140.246.228_25567_deathcounter.txt";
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
    }
}
