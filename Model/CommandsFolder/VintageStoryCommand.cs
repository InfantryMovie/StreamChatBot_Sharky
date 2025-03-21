using ChatBot_Sharky.Model.SoundFolder;
using ChatBot_Sharky.Model.StreamPlatformFolder;
using ChatBot_Sharky.Model.VoiceFolder;
using Google.Apis.YouTube.v3.Data;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Media.Effects;

namespace ChatBot_Sharky.Model.CommandsFolder
{
    public class VintageStoryCommand
    {
        public static bool IsTimeOutMineCommand { get; set; }
        public static int DeadCountChangeIndex { get; set; } = 0;
        public static int LostDeadCoolDawn { get; set; } = 0;
        public int Id { get; set; }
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

        static CancellationTokenSource cts { get; set; } = new CancellationTokenSource();
        public static List<VintageStoryCommand> VintageStoryCommands { get; set; } = new List<VintageStoryCommand>();

        static SemaphoreSlim Semaphore { get; set; } = new SemaphoreSlim(1, 1);

        public static async Task LoadCommands()
        {
            await Task.Factory.StartNew(async () =>
            {
                await DbSqlite.LoadAllVintageStoryCommandAsync();
                Service.SendMessage($"Все команды для пакостей VintageStory загружены.");

                /*string directoryPathVintagestroySummon = @"C:\Users\Damir\Documents\Project\в разработке\ChatBot_Sharky\bin\Debug\net6.0-windows\VintageStorySummon";

                bool isAllGood = true;
                foreach (string filePath in Directory.GetFiles(directoryPathVintagestroySummon, "*.png"))
                {
                    string summonName;
                    Uri summonUri;
                    using (FileStream fs = new FileStream(filePath, FileMode.Open))
                    using (Bitmap bmp = new Bitmap(fs))
                    {
                        summonName = "#" + System.IO.Path.GetFileNameWithoutExtension(filePath);
                        
                        if(!VintageStoryCommands.Any(c => c.Name == summonName))
                        {
                            isAllGood = false;
                            Service.SendMessage($"Команда {summonName} для рулетки не найдена");
                        }

                    }
                    
                }

                if(isAllGood) Service.SendMessage($"Все команды для рулетки есть в списке!");*/

                await Server.SendMessageVintageStoryCommandList(VintageStoryCommands, "vintagestory_command", DeathCoolDown);

                ChekValidCommand(cts.Token);
            }, cts.Token);
        }

        public static async Task RouletteVintageStoryCommandRunAsync(string commandName, string userName, int rateLevel, double bonusRate, int spinCount)
        {
            // rateLevel Это иксы в рулетке, если rateLevel = 2 это значит х2 от базовой команды
            // если при базовой команде должно было получится 5 зомби, при х2 будет 10, х4 20, х8 40 соответственно
            // spinCount это сколько осталось спинов, актуально если рулетку крутят 5 раз или больше
            try
            {
                await Task.Run(async () =>
                {
                    if (VintageStoryCommands.Count == 0)
                    {
                        return;
                    }

                    if(!commandName.StartsWith("#"))
                    {
                        commandName = "#" + commandName;
                    }

                    if(userName.Contains("Sestra)"))
                    {
                        userName = "ms_yada_kristo";
                    }


                    var selectedCommand = VintageStoryCommands.FirstOrDefault(c => c.Name == commandName);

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
                    var command = selectedCommand.Command;
                    int randomChest = 0;


                    VintageStoryCommand newTitleUpdateCommand = null;

                    if (bonusRate > 1 && command.Contains("/entity spawn"))
                    {
                        //в рулетке выпал монстр
                        //рулетку крутит зритель с титулом, позволяющий увеличить кол-во монстров в текущем спавне!
                        //нужно получить текущую команду и увеличить там число спавна монстров!
                        newTitleUpdateCommand = new VintageStoryCommand();
                        string[] cmd = command.Split(" ");
                        int newSpawnIndex = (int)Math.Floor(Convert.ToInt32(cmd[cmd.Length -1]) * bonusRate);
                        newSpawnIndex = newSpawnIndex == 1 ? 2 : newSpawnIndex;
                        cmd[cmd.Length -1] = newSpawnIndex.ToString();
                        command = string.Join(" ", cmd);
                        newTitleUpdateCommand.Name = selectedCommand.Name;
                        newTitleUpdateCommand.Command = command;
                        newTitleUpdateCommand.CommandCount = selectedCommand.CommandCount;
                        newTitleUpdateCommand.Type = selectedCommand.Type;
                        Service.SendMessage($"{userName} выкрутил из рулетки {commandName}, но за счет титула получает дополнительный модификатор x{bonusRate} к спавну! Новое кол-во ставна {newSpawnIndex}");
                    }

                    VintageStoryCommand newTpxCommand = null;
                    if (selectedCommand.Name.Contains("tpx"))
                    {
                        //команда на тп, если есть рейты изменяем тп с учетом рейтов
                        // [server]/tpx 5000 5000 5000
                        if (rateLevel > 1)
                        {
                            newTpxCommand = new VintageStoryCommand();
                            newTpxCommand.Name = selectedCommand.Name;
                            newTpxCommand.Command = selectedCommand.Command;
                            newTpxCommand.CommandCount = selectedCommand.CommandCount;
                            newTpxCommand.Type = selectedCommand.Type;
                            string[]comands = selectedCommand.Command.Split(" ");
                            int newTpxCount = Convert.ToInt32(comands[1]) * rateLevel;
                            newTpxCommand.Name = $"#tpx {newTpxCount}";
                            newTpxCommand.Command = $"[server]/tpx {newTpxCount} {newTpxCount} {newTpxCount}";
                            Service.SendMessage($"Новая команда тп для винтажки: {newTpxCommand.Command}");
                        }

                    }

                    VintageStoryCommand newDrifterCommand = null;
                    if (selectedCommand.Name == "#drifternormal")
                    {
                        //выпал самый слабый враг, и чтобы человеку было не грустно делаем рандомный вызов от 1 до 9 дрифтеров!

                        int newRateForDrifterNormal = Random.Shared.Next(1, 41);

                        newDrifterCommand = new VintageStoryCommand();
                        newDrifterCommand.Name = selectedCommand.Name;
                        newDrifterCommand.Command = selectedCommand.Command;
                        newDrifterCommand.CommandCount = selectedCommand.CommandCount;
                        newDrifterCommand.Type = selectedCommand.Type;
                        newDrifterCommand.Command = $"[server]/entity spawn drifter-normal {newRateForDrifterNormal}";

                        string sendMsg = "";
                        if(userName.ToLower().Contains("zigthehedge"))
                        {
                            sendMsg = $"Зиги опять выбил в рулетке самый плохой вариант, ха-ха-ха, я бы сказал даже бугагашеньки, так уж и быть, давайте ему поможем!" +
                            $" Бросаю кубик для рейтов команды..... выпало {newRateForDrifterNormal}";
                        }
                        else
                        {
                            sendMsg = $"{userName} выбил самый слабый объект в рулетке, давайте ему поможем!" +
                            $" Бросаю кубик для рейтов команды..... выпало {newRateForDrifterNormal}";
                        }
                        Service.SendMessage(sendMsg);
                        await Voice.VoiceRunAsync(sendMsg);
                        await Task.Delay(9000);
                    }

                    VintageStoryCommand newWolfCommand = null;
                    if (selectedCommand.Name.Contains("wolf"))
                    {
                        //[server]/entity spawn wolf-male 1
                        //[server]/entity spawn feverstonewilds:direwolf-male 1

                        if(Random.Shared.Next(1, 3) == 2)
                        {
                            //меняем волков на больших
                            if(newTitleUpdateCommand != null)
                            {
                                string[] cmd = newTitleUpdateCommand.Command.Split(" ");
                                cmd[2] = "feverstonewilds:direwolf-male";
                                newWolfCommand = new VintageStoryCommand();
                                newWolfCommand.Name = newTitleUpdateCommand.Name;
                                newWolfCommand.CommandCount = newTitleUpdateCommand.CommandCount;
                                newWolfCommand.Command = string.Join(" ", cmd);
                                newWolfCommand.Type = newTitleUpdateCommand.Type;

                            }
                            else
                            {
                                string[] cmd = selectedCommand.Command.Split(" ");
                                cmd[2] = "feverstonewilds:direwolf-male";
                                newWolfCommand = new VintageStoryCommand();
                                newWolfCommand.Name = selectedCommand.Name;
                                newWolfCommand.CommandCount = selectedCommand.CommandCount;
                                newWolfCommand.Command = string.Join(" ", cmd);
                                newWolfCommand.Type = selectedCommand.Type;
                            }
                        }
                        

                    }


                    if (newTpxCommand != null)
                    {
                        await LconIntegration.SendVintageStoryCommandAsync(newTpxCommand, userName, "roulette", rateLevel, spinCount);
                        TrevogaSound trevogaSound = new TrevogaSound();
                        trevogaSound.RunSound();
                    }
                    else if(newDrifterCommand != null)
                    {
                        for (int i = 0; i < rateLevel; i++)
                        {

                            await LconIntegration.SendVintageStoryCommandAsync(newDrifterCommand, userName, "roulette", rateLevel, spinCount);
                            TrevogaSound trevogaSound = new TrevogaSound();
                            trevogaSound.RunSound();
                        }

                       
                    }
                    else if(newWolfCommand != null)
                    {
                        for (int i = 0; i < rateLevel; i++)
                        {

                            await LconIntegration.SendVintageStoryCommandAsync(newWolfCommand, userName, "roulette", rateLevel, spinCount);
                            TrevogaSound trevogaSound = new TrevogaSound();
                            trevogaSound.RunSound();
                        }
                    }
                    else if (newTitleUpdateCommand != null)
                    {
                        for (int i = 0; i < rateLevel; i++)
                        {

                            await LconIntegration.SendVintageStoryCommandAsync(newTitleUpdateCommand, userName, "roulette", rateLevel, spinCount);
                            TrevogaSound trevogaSound = new TrevogaSound();
                            trevogaSound.RunSound();
                        }
                    }
                    else
                    {
                        for (int i = 0; i < rateLevel; i++)
                        {
                            await LconIntegration.SendVintageStoryCommandAsync(selectedCommand, userName, "roulette", rateLevel, spinCount);


                            if (negative)
                            {
                                TrevogaSound trevogaSound = new TrevogaSound();
                                trevogaSound.RunSound();
                            }

                        }
                    }

                });



            }
            catch (Exception ex)
            {
                Service.SendMessage($"ошибка {ex.Message} в методе RouletteVintageStoryCommandRunAsync");
                Service.AddCrashlog(ex);
            }
        }

        public static async void ChekerVintageStoryCommand(string name, string userId, string platform)
        {
            try
            {
                await Task.Run(async () =>
                {
                    if (VintageStoryCommands.Count == 0)
                    {
                        return;
                    }



                    var selectedCommand = VintageStoryCommands.FirstOrDefault(c => c.Name == name);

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
                        await StreamPlatform.SendMessageHandler($"Вы уже убили стримера! все негативные команды не доступны еще {300 - DeathCoolDown} секунд ", platform);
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

                    if (selectedCommand.GroupCommand == null || selectedCommand.GroupCommand.Length < 2)
                    {
                        await LconIntegration.SendVintageStoryCommandAsync(selectedCommand, user.Name, "base", 1, 1);
                    }
                    else
                    {
                        foreach (var item in selectedCommand.GroupCommand)
                        {
                            
                            await LconIntegration.SendGroupCommandAsync(item, user.Name, selectedCommand.Name);
                            //await Task.Delay(1500);
                        }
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
                            Server.SendMessageVintageStoryCommandList(VintageStoryCommands, "vintagestory_command_deathCoolDown", DeathCoolDown);
                            await Task.Delay(1000);
                        }
                    }


                    selectedCommand.IsCoolDown = false;
                });



            }
            catch (Exception ex)
            {
                Service.SendMessage($"ошибка {ex.Message} в методе ChekerVintageStoryCommand");
                Service.AddCrashlog(ex);
            }
        }


        public static async Task ChekerVintageStoryCommandInDonation(string name, int donationAmount)
        {
            try
            {
                await Task.Run(async () =>
                {
                    if (VintageStoryCommands.Count == 0)
                    {
                        return;
                    }



                    var selectedCommand = VintageStoryCommands.FirstOrDefault(c => c.DonationCost == donationAmount);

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

                    if (selectedCommand.Type.ToLower() == "roulette") // проверка типа команды, если это не donate или all не исполнять команду!
                    {
                        Service.SendMessage($"Найдена команда по сумме схожая с донатом: {selectedCommand.Name} но тип у команды {selectedCommand.Type}");
                        return;
                    }


                    if (selectedCommand.GroupCommand == null || selectedCommand.GroupCommand.Length < 2)
                    {
                        await LconIntegration.SendVintageStoryCommandAsync(selectedCommand, name, "base", 1,1);
                    }
                    else
                    {
                        foreach (var item in selectedCommand.GroupCommand)
                        {
                            await LconIntegration.SendCommandAsync(item, name);
                            //await Task.Delay(1500);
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
                Service.SendMessage($"ошибка {ex.Message} в методе ChekerVintageStoryCommandInDonation");
                Service.AddCrashlog(ex);
            }
        }

        public static async void ChekValidCommand(CancellationToken cancellationToken)
        {
            //данный метод должен проверять убили меня в винтажке или нет, если убили то на 5 минут запретить комманды 
            //чтобы у меня была передышка
            await Task.Run(async () =>
            {
                try
                {
                    Service.SendMessage("Запуск отслеживание смертей в VintageStory.");
                    int deathCount = await ChekDeathCount();

                    while (!cancellationToken.IsCancellationRequested)
                    {
                        int dc = await ChekDeathCount();
                        if (deathCount == dc)
                        {
                            //смертей  столько же как и всегда
                        }
                        else
                        {

                            //кол-во смертей изменилось
                            LostDeadCoolDawn = 300;
                            DeadCountChangeIndex++;

                            TimeOutVintageCommand(5);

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

                    Service.SendMessage($"ошибка {ex.Message} в методе VintageStoryCommand.ChekValidCommand");
                    Service.AddCrashlog(ex);
                }
            });
        }

        public static void TimeOutVintageCommand(int minute)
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
                                Server.SendMessageVintageStoryCommandList(VintageStoryCommands, "vintagestory_command_deathCoolDown", DeadCountChangeIndex);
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
                                Type = "vintagestory_DeathCoolDown",
                                DeathLostToUp = DeadCountChangeIndex
                            };
                            await Server.SendMessage(Object, "vintagestory_command_deathCoolDown");
                        }

                    }
                    catch (Exception ex)
                    {

                        Service.SendMessage($"ошибка {ex.Message} в методе VintageStoryCommand.TimeOutMineCommand");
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
                    string dcPath = @"C:\Users\Damir\AppData\Roaming\VintagestoryData\deathcounter.txt";
                    if (File.Exists(dcPath))
                    {
                        string stringCount = File.ReadAllText(dcPath);
                        deathCount = Convert.ToInt32(stringCount);
                        return await Task.FromResult(deathCount);

                    }
                   
                }
                catch (Exception ex)
                {

                    Service.SendMessage($"ошибка {ex.Message} в методе VintageStoryCommand.ChekDeathCount");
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
                Service.SendMessage($"ошибка {ex2.Message} в методе VintageStoryCommand.ChekDeathCount, при попытке вернуть значение вне await Task.Factory.StartNew");
                Service.AddCrashlog(ex2);
                return await Task.FromResult(0);
            }
        }

        public async Task UpdateAsync()
        {
            //проверка на то, изменилось ли название команды? если да, нужно изменить и название файла
            var oldComand = VintageStoryCommands.FirstOrDefault(c => c.Id == this.Id);
            if (oldComand == null)
            {
                Service.SendMessage($"Команда {this.Name} не найдена среди списка команды, данные не обновлены!");
                return;
            }

            if (oldComand.Name != this.Name)
            {
                //изменилось название команды
                await Task.Run(() => RenameFiles(oldComand.Name.Substring(1), this.Name.Substring(1)));
            }

            // Находим индекс команды в списке
            int index = VintageStoryCommands.FindIndex(c => c.Id == this.Id);

            // Если команда найдена, обновляем её в списке
            if (index != -1)
            {
                VintageStoryCommands[index] = this;
            }

            // Обновляем команду в базе данных
            await DbSqlite.UpdateVintageStoryCommand(this);
        }

        void RenameFiles(string oldName, string newName)
        {
            string folderPath = "VintageStorySummon"; // Папка с изображениями

            if (!Directory.Exists(folderPath))
            {
                Service.SendMessage($"Папка \"{folderPath}\" не найдена.");
                return;
            }

            string oldFilePath = Path.Combine(folderPath, $"{oldName}.png");
            string newFilePath = Path.Combine(folderPath, $"{newName}.png");

            if (File.Exists(oldFilePath))
            {
                try
                {
                    File.Move(oldFilePath, newFilePath);
                    Console.WriteLine($"Файл {oldName}.png переименован в {newName}.png");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка при переименовании: {ex.Message}");
                }
            }
            else
            {
                Service.SendMessage($"Файл {oldName}.png не найден.");
            }
        }
    }
}
