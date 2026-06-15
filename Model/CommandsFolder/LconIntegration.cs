using Newtonsoft.Json.Linq;
using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net.Sockets;
using System.Net.WebSockets;
using System.Numerics;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Xml.Linq;

namespace ChatBot_Sharky.Model.CommandsFolder
{
    public class LconIntegration : IDisposable
    {
        ClientWebSocket? Socket;
        CancellationTokenSource? _cts;
        static LconIntegration? _LconIntegration = null;
        bool Disposed { get; set; }
        bool IsConnect { get; set; }


        public LconIntegration() 
        {
            Socket = null;
            IsConnect = false;
            _cts = new CancellationTokenSource();
            Disposed = false;
            _LconIntegration = this;
        }

        public void Run()
        {
            if(!IsConnect)
            {
                Thread thread = new Thread(async () => 
                {
                    try
                    {
                        MinecraftCommand.ChekMyDeathAndValidCommand(_cts.Token);
                        await WssConnectAsync(_cts.Token);

                    }
                    catch (Exception ex)
                    {

                        Service.SendMessage($"Ошибка {ex.Message}. В методе LconIntegration.Run");
                        Service.AddCrashlog(ex);
                    }

                });
                thread.Start();

            }
        }

        public async Task ReConnect()
        {
            while (!IsConnect)
            {
                try
                {
                    //Service.SendMessage("попытка переподключения к lcon...");
                    await Task.Delay(5000);
                    await WssConnectAsync(_cts.Token);

                }
                catch (Exception ex)
                {
                    Service.SendMessage($"Ошибка {ex.Message}. В методе LconIntegration.ReConnect");
                    Service.AddCrashlog(ex);

                }
            }
        }
        public async Task WssConnectAsync(CancellationToken cancellationToken)
        {
            try
            {
                if (IsConnect) return;

                using (var ws = new ClientWebSocket())
                {
                    Socket = ws;
                    await ws.ConnectAsync(new Uri("ws://localhost:8115"), cancellationToken);
                    Service.SendMessage("Соединение c lcon установлено");

                    var buffer = new byte[1024 * 16];
                    while (ws.State == WebSocketState.Open)
                    {
                        var result = await ws.ReceiveAsync(new ArraySegment<byte>(buffer), cancellationToken);
                        if (result.MessageType == WebSocketMessageType.Close)
                        {
                            IsConnect = false;
                            await ws.CloseAsync(WebSocketCloseStatus.NormalClosure, string.Empty, cancellationToken);
                            Service.SendMessage("Lcon: Соединение закрыто");
                            Socket = null;
                            Service.SendMessage("попытка переподключения к lcon...");
                            await ReConnect();
                        }
                        else
                        {
                            IsConnect = true;
                            var message = Encoding.UTF8.GetString(buffer, 0, result.Count);
                            var msgJson = "{" + message + "}";
                            Console.WriteLine("Получено сообщение: " + message);
                            JToken jToken = null;
                            try
                            {
                                jToken = JToken.Parse(msgJson);

                            }
                            catch (Exception ex)
                            {
                                //Service.SendMessage($"Ошибка при парсинге строки {message}");
                                await Service.AddStringLog(message, "LconIntegrationVintageStory");
                                
                            }

                            if(jToken != null)
                            {
                                await Service.AddJsonLog(jToken, "LconIntegrationVintageStory", "");
                            }

                            /*
                            200:Welcome to LCon! Have fun!Don't forget to use prefixes with every message you send to me.
                            200:Valid prefixes:
                            200:[chat] -send message to Minecraft chat.
                            200:[message] -display message for player only.
                            200:[client] - execute client - side command.
                            200:[server] - execute server - side command.
                            201:ready.
                            */

                            // Проверка на статус 201:ready
                            if (message.Contains("201:ready"))
                            {
                                var sendBuffer = Encoding.UTF8.GetBytes("[system]Sharky Подключился к Lcon!");
                                await ws.SendAsync(new ArraySegment<byte>(sendBuffer), WebSocketMessageType.Text, true, cancellationToken);

                                sendBuffer = Encoding.UTF8.GetBytes("[message]Sharky Подключился к Lcon!");
                                await ws.SendAsync(new ArraySegment<byte>(sendBuffer), WebSocketMessageType.Text, true, cancellationToken);

                            }

                           // Service.SendMessage(message);
                        }
                    }
                }
            }
            catch (Exception ex) when (!(ex is OperationCanceledException))
            {
                IsConnect = false;
                if(ex.Message != "Unable to connect to the remote server")
                {
                    Service.SendMessage($"Ошибка {ex.Message}. В методе LconIntegration.WssConnect");
                    Service.AddCrashlog(ex);
                }

                await ReConnect();
            }
        }


        public static async Task SendVintageStoryCommandAsync(VintageStoryCommand? command, string name, string type, int rateLevel, int spinCount)
        {
            try
            {
                if (_LconIntegration == null) return;

                string _name = string.Empty;
                if (string.IsNullOrEmpty(name))
                {
                    _name = "Анноним";
                }
                else
                {
                    _name = name.Trim();
                }

                string comand = command.Command.Replace("nick", Regex.Replace(name, @"[/;’""~\[\]]", "_")).Replace($"{name}", $"\"{name}\"");
                await _LconIntegration.SendCommandAsync(comand, command.CommandCount, name, command.Name, command.Type, spinCount);
            }
            catch (Exception ex)
            {

                Service.SendMessage($"Ошибка {ex.Message}. В методе LconIntegration.SendVintageStoryCommandAsync");
                Service.AddCrashlog(ex);
            }
        }
            

        

        public static async Task SendMinecraftCommandAsync(MinecraftCommand? command, string name, string type, int rateLevel)
        {
            if (_LconIntegration == null) return;

            string _name = string.Empty;
            if (string.IsNullOrEmpty(name))
            {
                _name = "Анноним";
            }
            else
            {
                _name = name.Trim();
            }

            bool isGrimoireofgaia = false;

            string resultCommand = "";
            if (command.Command.Contains("[server]/xc summonnamed"))
            {
                string noDespawnAtribute = " {PersistenceRequired:1b}";
                resultCommand = command.Command + noDespawnAtribute;

                resultCommand = resultCommand.Replace("nick", Regex.Replace(_name, @"[/;’""~\[\]]", "_")).Replace($"{_name}", $"\"{_name}\"");

                if(command.Command.Contains("grimoireofgaia")) isGrimoireofgaia = true;
                
                if (rateLevel > 1)
                {
                    if (type == "roulette")
                    {
                        /* 60 - здоровье,
                           60 - максимум здоровья,
                           8 - скорость атаки,
                           20 - броня,
                           8 - сила атаки,
                           0.5 - модификатор скорости */

                        //у зи 40 40 6 10 5 0.2 на тфг
                        //цветной ник /summon minecraft:zombie ~ ~1 ~ {CustomName:'[{"text":"Моб","color":"red"}]',CustomNameVisible:1}

                        int hp = Random.Shared.Next(35,50);
                        int attackSpeed = Random.Shared.Next(1, 7);
                        int armor = Random.Shared.Next(3, 15);
                        if (isGrimoireofgaia) armor = Random.Shared.Next(10, 25);
                        int attackPower = Random.Shared.Next(2, 5);
                       
                        string buffAtribute = $" \"tough2\" \"{hp},{hp},{attackSpeed},{armor},{attackPower},0.2\"";
                        //string buffAtribute = $" \"speedy\" \"0.1\"";
                        resultCommand += buffAtribute;
                        //resultCommand += MinecraftCommand.BuffCommand;

                    }

                    if (type == "base")
                    {
                        /* 60 - здоровье,
                           60 - максимум здоровья,
                           8 - скорость атаки,
                           20 - броня,
                           8 - сила атаки,
                           0.5 - модификатор скорости */

                        /*string buffAtribute = " \"tough2\" \"80,80,8,5,8,0.1\"";
                        //resultCommand += buffAtribute;*/
                        //resultCommand += MinecraftCommand.BuffCommandChat;
                    }
                }
                else
                {
                    if (type == "roulette")
                    {
                        /* 60 - здоровье,
                           60 - максимум здоровья,
                           8 - скорость атаки,
                           20 - броня,
                           8 - сила атаки,
                           0.5 - модификатор скорости */

                        int hp = Random.Shared.Next(35, 50);
                        int attackSpeed = Random.Shared.Next(1, 7);
                        int armor = Random.Shared.Next(3, 15);
                        if (isGrimoireofgaia) armor = Random.Shared.Next(10, 25);
                        int attackPower = Random.Shared.Next(2, 5);
                        //string buffAtribute = $" \"speedy\" \"0.1\"";
                        string buffAtribute = $" \"tough2\" \"{hp},{hp},{attackSpeed},{armor},{attackPower},0.2\"";
                        //resultCommand += MinecraftCommand.BuffCommand;
                        resultCommand += buffAtribute;

                    }

                    if (type == "base")
                    {
                        /* 60 - здоровье,
                           60 - максимум здоровья,
                           8 - скорость атаки,
                           20 - броня,
                           8 - сила атаки,
                           0.5 - модификатор скорости */

                       /* string buffAtribute = " \"tough2\" \"80,80,8,5,8,0.1\"";
                        //resultCommand += buffAtribute;*/
                        //resultCommand += MinecraftCommand.BuffCommandChat;
                    }
                }
            }
            else
            {


                string comand = command.Command.Replace("nick", Regex.Replace(name, @"[/;’""~\[\]]", "_")).Replace($"{name}", $"\"{name}\"");

                resultCommand = comand;
            }
            await _LconIntegration.SendCommandAsync(resultCommand, command.CommandCount, name, command.Name, command.Type,1);

        }


        /// <summary>
        /// для генерации сундука с лутом в майне
        /// </summary>
        /// <param name="commandChest"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        public static async Task SendCommandAsync(string commandChest, string name)
        {
            try
            {
                if (_LconIntegration != null)
                {
                    await _LconIntegration.SendCommandAsync(commandChest, 1, name, "#chest", "chest",1);
                }

            }
            catch (Exception ex)
            {

                Service.SendMessage($"Ошибка {ex.Message}. В методе LconIntegration.SendCommandAsync");
                Service.AddCrashlog(ex);
            }
        }


        public static async Task SendGroupCommandAsync(string command, string name, string commandName)
        {
            try
            {
                if (_LconIntegration != null)
                {
                    await _LconIntegration.SendCommandAsync(command, 1, name, commandName, "chat",1);
                }

            }
            catch (Exception ex)
            {

                Service.SendMessage($"Ошибка {ex.Message}. В методе LconIntegration.SendCommandAsync");
                Service.AddCrashlog(ex);
            }
        }

        /// <summary>
        /// для эффектов в майне
        /// </summary>
        /// <param name="effectCommand"></param>
        /// <returns></returns>
        public static async Task SendEffectCommandAsync(string effectCommand)
        {
            if (_LconIntegration != null)
            {
                await _LconIntegration.SendCommandForEffectAsync(effectCommand);
            }
        }


        public static async Task SendSystemMessageForRouletteAsync(string msg, string name,  string type, int spinCount)
        {
            try
            {
                //[message] -display message for player only.
                if (_LconIntegration == null) return;
                //string msg = $"[message]{name} Крутит Рулетку!";
                //msg += spinCount > 1 ? $"(Осталось спинов: {spinCount - 1})" : "";
                await _LconIntegration.SendCommandAsync(msg, 1, name, null, "roulette", spinCount);


            }
            catch (Exception ex)
            {

                Service.SendMessage($"Ошибка {ex.Message}. В методе LconIntegration.SendSystemMessageForRouletteAsync");
                Service.AddCrashlog(ex);

            }
        }

        public async Task SendCommandAsync(string command, int count, string name, string? commandName, string type, int spinCount)
        {
            //пример ожидаемой команды "[server]/summon minecraft:zombie"
            //в count должна быть цифра больше 0, это нужное кол-во вызовов текущей команды

            try
            {
                if(string.IsNullOrEmpty(command))
                {
                    Service.SendMessage($"не могу выполнить пустую команду \"{command}\" для wss lcon");
                    return;
                }

                if(Socket == null || Socket.State != WebSocketState.Open)
                {
                    Service.SendMessage($"wss соединение в lcon отсутствует, не могу отрпавить команду");
                    return;
                }

                if(count <= 0) 
                {
                    Service.SendMessage($"число вызовов команды в переменной count не может быть меньше 1, установлено значение \"{count}\"");
                    return;
                }

                

                for (int i = 0; i < count; i++)
                {
                    var sendBuffer = Encoding.UTF8.GetBytes(command);
                    await Socket.SendAsync(new ArraySegment<byte>(sendBuffer), WebSocketMessageType.Text, true, _cts.Token);

                    //await Task.Delay(100);
                    if(commandName != null)
                    {
                        string msgSystem = "";
                        if (command.Contains("tp"))
                        {
                             msgSystem = $"[system]{name} использует TP ";
                            sendBuffer = Encoding.UTF8.GetBytes(msgSystem);
                            await Socket.SendAsync(new ArraySegment<byte>(sendBuffer), WebSocketMessageType.Text, true, _cts.Token);

                            string msgMessage = $"[message]{name} использует {commandName} ";
                            sendBuffer = Encoding.UTF8.GetBytes(msgMessage);

                        }
                        else if (command.Contains("chest"))
                        {
                            msgSystem = $"[system]{name} использует #chest";
                            sendBuffer = Encoding.UTF8.GetBytes(msgSystem);
                            await Socket.SendAsync(new ArraySegment<byte>(sendBuffer), WebSocketMessageType.Text, true, _cts.Token);

                            string msgMessage = $"[message]{name} использует {commandName} ";
                            sendBuffer = Encoding.UTF8.GetBytes(msgMessage);
                        }
                        else
                        {
                             
                        }

                        

                        //await Task.Delay(100);

                        if (type.ToLower() == "base")
                        {
                            
                            await Socket.SendAsync(new ArraySegment<byte>(sendBuffer), WebSocketMessageType.Text, true, _cts.Token);

                        }
                    }

                }
                


            }
            catch (Exception ex)
            {
                Service.SendMessage($"Ошибка {ex.Message}. В методе LconIntegration.SendCommandAsync");
                Service.AddCrashlog(ex);

            }
        }

        public async Task SendCommandForEffectAsync(string command)
        {
            //метод который после основного вызова, накидывает эффекты на вызванных существ из рулетки или отрядов

            try
            {
                if (string.IsNullOrEmpty(command))
                {
                    Service.SendMessage($"не могу выполнить пустую команду \"{command}\" для wss lcon");
                    return;
                }

                if (Socket == null || Socket.State != WebSocketState.Open)
                {
                    Service.SendMessage($"wss соединение в lcon отсутствует, не могу отрпавить команду");
                    return;
                }

                var sendBuffer = Encoding.UTF8.GetBytes(command);
                await Socket.SendAsync(new ArraySegment<byte>(sendBuffer), WebSocketMessageType.Text, true, _cts.Token);


            }
            catch (Exception ex)
            {
                Service.SendMessage($"Ошибка {ex.Message}. В методе LconIntegration.SendCommandForEffectAsync");
                Service.AddCrashlog(ex);

            }
        }

        public void Disconnect()
        {
            try
            {
                if (_cts != null)
                {
                    _cts.Cancel();
                    IsConnect = false;
                    Service.SendMessage("Соединение с lcon было разорвано вручную.");
                    Dispose();

                }

            }
            catch (Exception ex)
            {

                Service.SendMessage($"Ошибка {ex.Message}. В методе LconIntegration.Disconnect");
                Service.AddCrashlog(ex);
            }
        }

        protected virtual void Dispose(bool disposing)
        {
            if (Disposed || !disposing)
            {
                return;
            }

            _cts?.Dispose();
            Socket?.Dispose();

            Disposed = true;

        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
            _LconIntegration = null;
        }

        ~LconIntegration()
        {
            Dispose(false);
        }
    }
}
