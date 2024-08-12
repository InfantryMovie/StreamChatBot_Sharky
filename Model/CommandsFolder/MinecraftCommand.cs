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
        public string Type { get; set; } // roulette / chat / all
        public string Command { get; set; }
        public int CommandCount { get; set; }
        public string[]? GroupCommand { get; set; }
        public static bool IsDeath { get; set; }
        public static int DeathCoolDown { get; set; }

        public static List<MinecraftCommand> minecraftCommands { get; set; } = new List<MinecraftCommand>();

        static SemaphoreSlim Semaphore { get; set; } = new SemaphoreSlim(1,1);

        public static async Task LoadCommands()
        {
            await Task.Factory.StartNew(async () =>
            {
                /*minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#spider",
                    Amount = 270,
                    DonationCost = 90,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true,
                    Type = "all",
                    CommandCount = 1,
                    Command = "[server]/xc summonnamed minecraft:spider nick"
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#zombie",
                    Amount = 300,
                    DonationCost = 100,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true,
                    Type = "all",
                    CommandCount = 1,
                    Command = "[server]/xc summonnamed minecraft:zombie nick"
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#skeleton",
                    Amount = 330,
                    DonationCost = 110,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true,
                    Type = "all",
                    CommandCount = 1,
                    Command = "[server]/xc summonnamed minecraft:skeleton nick"
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#brute",
                    Amount = 600,
                    DonationCost = 200,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true,
                    Type = "all",
                    CommandCount = 1,
                    Command = "[server]/xc summonnamed minecraft:piglin_brute nick"
                });


                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#regen",
                    Amount = 1008,
                    DonationCost = 336,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = false,
                    Type = "all",
                    CommandCount = 1,
                    Command = "[server]/effect give lnfantryMan minecraft:regeneration 30 3"
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#hunger",
                    Amount = 1011,
                    DonationCost = 337,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true,
                    Type = "all",
                    CommandCount = 1,
                    Command = "[server]/effect give lnfantryMan minecraft:hunger 180 5"
                });

               

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#axe",
                    Amount = 1017,
                    DonationCost = 339,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = false,
                    Type = "all",
                    CommandCount = 1,
                    Command = "[server]/give lnfantryMan minecraft:diamond_axe 1"
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#pickaxe",
                    Amount = 1020,
                    DonationCost = 340,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = false,
                    Type = "all",
                    CommandCount = 1,
                    Command = "[server]/give lnfantryMan minecraft:diamond_pickaxe 1"
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#bread",
                    Amount = 1023,
                    DonationCost = 341,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = false,
                    Type = "all",
                    CommandCount = 1,
                    Command = "[server]/give lnfantryMan minecraft:bread 16"
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#boat",
                    Amount = 1029,
                    DonationCost = 343,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = false,
                    Type = "all",
                    CommandCount = 1,
                    Command = "[server]/give lnfantryMan minecraft:spruce_boat"
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#sheepx5",
                    Amount = 1032,
                    DonationCost = 344,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = false,
                    Type = "all",
                    CommandCount = 5,
                    Command = "[server]/xc summonnamed minecraft:sheep nick"
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#chickenx5",
                    Amount = 1038,
                    DonationCost = 346,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = false,
                    Type = "all",
                    CommandCount = 5,
                    Command = "[server]/xc summonnamed minecraft:chicken nick"
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#deerx5",
                    Amount = 1041,
                    DonationCost = 347,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = false,
                    Type = "all",
                    CommandCount = 5,
                    Command = "[server]/xc summonnamed twilightforest:deer nick"
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#boarx5",
                    Amount = 1044,
                    DonationCost = 348,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = false,
                    Type = "all",
                    CommandCount = 5,
                    Command = "[server]/xc summonnamed twilightforest:boar nick"
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#beex5",
                    Amount = 1047 ,
                    DonationCost = 349,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = false,
                    Type = "all",
                    CommandCount = 5,
                    Command = "[server]/xc summonnamed minecraft:bee nick"
                });


                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#weakness",
                    Amount = 1050,
                    DonationCost = 350,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true,
                    Type = "all",
                    CommandCount = 1,
                    Command = "[server]/effect give lnfantryMan minecraft:weakness 120 1 false"
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#wither",
                    Amount = 1053,
                    DonationCost = 351,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true,
                    Type = "roulette",
                    CommandCount = 1,
                    Command = "[server]/effect give lnfantryMan minecraft:wither 600 1 false"
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#slowness",
                    Amount = 1056,
                    DonationCost = 352,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true,
                    Type = "all",
                    CommandCount = 1,
                    Command = "[server]/effect give lnfantryMan minecraft:slowness 120 2 false"
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#poison",
                    Amount = 1059,
                    DonationCost = 353,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true,
                    Type = "all",
                    CommandCount = 1,
                    Command = "[server]/effect give lnfantryMan minecraft:poison 60 2"
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#miningfatigue",
                    Amount = 1062,
                    DonationCost = 354,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true,
                    Type = "all",
                    CommandCount = 1,
                    Command = "[server]/effect give lnfantryMan minecraft:mining_fatigue 120 1"
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#levitation",
                    Amount = 3065,
                    DonationCost = 1101,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true,
                    Type = "all",
                    CommandCount = 1,
                    Command = "[server]/effect give lnfantryMan minecraft:levitation 30 3"
                });






                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#spiderx5",
                    Amount = 1290,
                    DonationCost = 430,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true,
                    Type = "all",
                    CommandCount = 5,
                    Command = "[server]/xc summonnamed minecraft:spider nick"
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#zombiex5",
                    Amount = 1470,
                    DonationCost = 490,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true,
                    Type = "all",
                    CommandCount = 5,
                    Command = "[server]/xc summonnamed minecraft:zombie nick"
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#drownedx5",
                    Amount = 1473,
                    DonationCost = 491,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true,
                    Type = "all",
                    CommandCount = 5,
                    Command = "[server]/xc summonnamed minecraft:drowned nick"
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#winterwolfx5",
                    Amount = 2653,
                    DonationCost = 551,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true,
                    Type = "all",
                    CommandCount = 5, 
                    Command = "[server]/xc summonnamed twilightforest:winter_wolf nick"
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#goblinknightx5",
                    Amount = 1656,
                    DonationCost = 552,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true,
                    Type = "all",
                    CommandCount = 5,
                    Command = "[server]/xc summonnamed twilightforest:upper_goblin_knight nick"
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#trollx5",
                    Amount = 1659,
                    DonationCost = 553,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true,
                    Type = "all",
                    CommandCount = 5,
                    Command = "[server]/xc summonnamed twilightforest:troll nick {DeathLootTable:\"minecraft:empty\"}"
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#blockchaingoblinx5",
                    Amount = 1662,
                    DonationCost = 554,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true,
                    Type = "all",
                    CommandCount = 5,
                    Command = "[server]/xc summonnamed twilightforest:blockchain_goblin nick"
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#carminitegolemx5",
                    Amount = 2668,
                    DonationCost = 556,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true,
                    Type = "all",
                    CommandCount = 5,
                    Command = "[server]/xc summonnamed twilightforest:carminite_golem nick"
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#deathtomex5",
                    Amount = 1672,
                    DonationCost = 557,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true,
                    Type = "all",
                    CommandCount = 5,
                    Command = "[server]/xc summonnamed twilightforest:death_tome nick"
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#mistwolfx5",
                    Amount = 1675,
                    DonationCost = 558,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true,
                    Type = "all",
                    CommandCount = 5,
                    Command = "[server]/xc summonnamed twilightforest:mist_wolf nick"
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#pinchbeetlex5",
                    Amount = 1678,
                    DonationCost = 559,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true,
                    Type = "all",
                    CommandCount = 5,
                    Command = "[server]/xc summonnamed twilightforest:pinch_beetle nick"
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#rotwalkerx5",
                    Amount = 1682,
                    DonationCost = 560,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true,
                    Type = "all",
                    CommandCount = 5,
                    Command = "[server]/xc summonnamed undergarden:rotwalker nnickame"
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#rotlingx5",
                    Amount = 1685,
                    DonationCost = 561,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true,
                    Type = "all",
                    CommandCount = 5,
                    Command = "[server]/xc summonnamed undergarden:rotling nick"
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#rotbeastx5",
                    Amount = 2688,
                    DonationCost = 562,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true,
                    Type = "all",
                    CommandCount = 5,
                    Command = "[server]/xc summonnamed undergarden:rotbeast nick"
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#hoglinx5",
                    Amount = 1692,
                    DonationCost = 563,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true,
                    Type = "all",
                    CommandCount = 5,
                    Command = "[server]/xc summonnamed minecraft:hoglin nick"
                });


                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#skeletonx5",
                    Amount = 1600,
                    DonationCost = 540,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true,
                    Type = "all",
                    CommandCount = 5,
                    Command = "[server]/xc summonnamed minecraft:skeleton nick"
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#cowx5",
                    Amount = 1635,
                    DonationCost = 545,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = false,
                    Type = "all",
                    CommandCount = 5,
                    Command = "[server]/xc summonnamed minecraft:cow nick"
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#catx5",
                    Amount = 1638,
                    DonationCost = 546,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = false,
                    Type = "all",
                    CommandCount = 5,
                    Command = "[server]/xc summonnamed minecraft:cat nick"
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#camelx5",
                    Amount = 1638,
                    DonationCost = 547,
                    CoolDownTime = 30,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = false,
                    Type = "all",
                    CommandCount = 5,
                    Command = "[server]/xc summonnamed minecraft:camel nick"
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#brutex5",
                    Amount = 2800,
                    DonationCost = 600,
                    CoolDownTime = 60,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true,
                    Type = "all",
                    CommandCount = 5,
                    Command = "[server]/xc summonnamed minecraft:piglin_brute nick"
                });


                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#blindness",
                    Amount = 1830,
                    DonationCost = 610,
                    CoolDownTime = 60,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true,
                    Type = "all",
                    CommandCount = 1,
                    Command = "[server]/effect give lnfantryMan minecraft:blindness 180 9 true"
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#vindicatorx5",
                    Amount = 2160,
                    DonationCost = 720,
                    CoolDownTime = 60,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true,
                    Type = "all",
                    CommandCount = 5,
                    Command = "[server]/xc summonnamed minecraft:vindicator nick"
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#creeperx5",
                    Amount = 2340,
                    DonationCost = 780,
                    CoolDownTime = 60,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true,
                    Type = "all",
                    CommandCount = 5, 
                    Command = "[server]/xc summonnamed minecraft:creeper nick"
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#speed",
                    Amount = 2424,
                    DonationCost = 808,
                    CoolDownTime = 60,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true,
                    Type = "all",
                    CommandCount = 1,
                    Command = "[server]/effect give lnfantryMan minecraft:speed 120 255"
                });


 
                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#tp5000",
                    Amount = 100000,
                    DonationCost = 2500,
                    CoolDownTime = 60,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true,
                    Type = "donate",
                    CommandCount = 1,
                    GroupCommand = new string[] { "[server]/xc rtp 9000 10000",
                        "[server]/setblock ~ ~-1 ~ minecraft:stone replace",
                        "[server]/setblock ~ ~-1 ~1 minecraft:stone replace",
                        "[server]/setblock ~1 ~-1 ~1 minecraft:stone replace",
                        "[server]/setblock ~-1 ~-1 ~1 minecraft:stone replace",
                        "[server]/setblock ~1 ~-1 ~ minecraft:stone replace",
                        "[server]/setblock ~-1 ~-1 ~ minecraft:stone replace",
                        "[server]/setblock ~1 ~-1 ~-1 minecraft:stone replace",
                        "[server]/setblock ~-1 ~-1 ~-1 minecraft:stone replace",
                        "[server]/setblock ~0 ~-1 ~-1 minecraft:stone replace",
                        "[server]/spawnpoint @s ~ ~3 ~" },
                    Command = ""
                });


                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#tp100000",
                    Amount = 10000000,
                    DonationCost = 50000,
                    CoolDownTime = 60,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true,
                    Type = "donate",
                    CommandCount = 1,
                    GroupCommand = new string[] { "[server]/xc rtp 190000 200000",
                        "[server]/setblock ~ ~-1 ~ minecraft:stone replace",
                        "[server]/setblock ~ ~-1 ~1 minecraft:stone replace",
                        "[server]/setblock ~1 ~-1 ~1 minecraft:stone replace",
                        "[server]/setblock ~-1 ~-1 ~1 minecraft:stone replace",
                        "[server]/setblock ~1 ~-1 ~ minecraft:stone replace",
                        "[server]/setblock ~-1 ~-1 ~ minecraft:stone replace",
                        "[server]/setblock ~1 ~-1 ~-1 minecraft:stone replace",
                        "[server]/setblock ~-1 ~-1 ~-1 minecraft:stone replace",
                        "[server]/setblock ~0 ~-1 ~-1 minecraft:stone replace", 
                        "[server]/spawnpoint @s ~ ~3 ~",
                        "[server]/clear",
                        "[server]/curios clear @s" },
                    Command = ""
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#tp1100",
                    Amount = 3939,
                    DonationCost = 1100,
                    CoolDownTime = 60,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true,
                    Type = "donate",
                    CommandCount = 1,
                    Command = "[server]/tp lnfantryMan ~ 250 ~" 
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#pit",
                    Amount = 3939,
                    DonationCost = 1112,
                    CoolDownTime = 60,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true,
                    Type = "donate",
                    CommandCount = 1,
                    Command = "[server]/xc pit"
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#clear",
                    Amount = 3939,
                    DonationCost = 15000,
                    CoolDownTime = 60,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true,
                    Type = "donate",
                    CommandCount = 1,
                    Command = "",
                    GroupCommand = new string[] { "[server]/clear", "[server]/curios clear @s" }
                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#reverse",
                    Amount = 4998,
                    DonationCost = 1666,
                    CoolDownTime = 120,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true,
                    Type = "all",
                    CommandCount = 1,
                    Command = "[server]/effect give @s xtracommands:reverse 120"

                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#roll",
                    Amount = 5034,
                    DonationCost = 1678,
                    CoolDownTime = 120,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true,
                    Type = "all",
                    CommandCount = 1,
                    Command = "[server]/effect give @s xtracommands:roll 120"

                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#quake",
                    Amount = 6060,
                    DonationCost = 2020,
                    CoolDownTime = 60,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true,
                    Type = "all",
                    CommandCount = 1,
                    Command = "[server]/xc quake"

                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#drophelditems",
                    Amount = 6669,
                    DonationCost = 2223,
                    CoolDownTime = 60,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true,
                    Type = "all",
                    CommandCount = 1,
                    Command = "[server]/xc drophelditems"

                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#pitwater",
                    Amount = 6900,
                    DonationCost = 2300,
                    CoolDownTime = 60,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true,
                    Type = "all",
                    CommandCount = 1,
                    Command = "[server]/xc pit water"

                });


                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#unequiparmor",
                    Amount = 9000,
                    DonationCost = 3000,
                    CoolDownTime = 60,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true,
                    Type = "all",
                    CommandCount = 1,
                    Command = "[server]/xc unequiparmor"

                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#blazex5",
                    Amount = 9999,
                    DonationCost = 3999,
                    CoolDownTime = 60,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true,
                    Type = "donate",
                    CommandCount = 5,
                    Command = "[server]/xc summonnamed minecraft:blaze"

                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#fillwater",
                    Amount = 22500,
                    DonationCost = 7500,
                    CoolDownTime = 60,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true,
                    Type = "donate",
                    CommandCount = 1,
                    Command = "",
                    GroupCommand = new string[] { "[server]/fill ~-1 ~2 ~-1 ~1 ~ ~1 minecraft:lava", "[server]/effect give lnfantryMan minecraft:slowness 120 4" }

                });

                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#fillava",
                    Amount = 15000,
                    DonationCost = 5000,
                    CoolDownTime = 60,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = true,
                    Type = "donate",
                    CommandCount = 1,
                    Command = "",
                    GroupCommand = new string[] { "[server]/fill ~-1 ~2 ~-1 ~1 ~ ~1 minecraft:water", "[server]/effect give lnfantryMan minecraft:slowness 120 4" }

                });


                minecraftCommands.Add(new MinecraftCommand()
                {
                    Name = "#chest",
                    Amount = 3939,
                    DonationCost = 1313,
                    CoolDownTime = 60,
                    CoolDown = 0,
                    IsCoolDown = false,
                    Negative = false,
                    Type = "all",
                    CommandCount = 1,
                    Command = "chest" //вызвать метод который выберет рандомный сундук
                });*/


                await DbSqlite.LoadAllMinecraftCommandAsync();
                Service.SendMessage($"Все команды для пакостей загружены.");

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

                    if (selectedCommand == null)
                    {
                        return;
                    }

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

                        for (int i = 0; i < rateLevel; i++)
                        {
                            
                            if(rateLevel > 1)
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
                                    await LconIntegration.SendCommandAsync(boostedCommand, userName, "roulette", rateLevel);
                                }
                                else
                                {
                                    //это не эффект
                                    await LconIntegration.SendCommandAsync(selectedCommand, userName, "roulette", rateLevel);
                                   // await GetEffectForSummonAsync(selectedCommand.Command, selectedCommand.CommandCount);
                                }
                            }
                            else
                            {
                                //рейт х1
                                await LconIntegration.SendCommandAsync(selectedCommand, userName, "roulette", rateLevel);
                               // await GetEffectForSummonAsync(selectedCommand.Command, selectedCommand.CommandCount);
                            }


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
                        await LconIntegration.SendCommandAsync(GetRandomChestCommand(), user.Name);
                    }
                    else
                    {
                        
                        await LconIntegration.SendCommandAsync(selectedCommand, user.Name, "base", 1);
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



                    var selectedCommand = minecraftCommands.FirstOrDefault(c => c.DonationCost == donationAmount);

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
                        await LconIntegration.SendCommandAsync(GetRandomChestCommand(), name);
                    }
                    else
                    {
                        if (selectedCommand.GroupCommand == null)
                        {
                            await LconIntegration.SendCommandAsync(selectedCommand, name, "chat", 1);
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

        public static async void ChekValidCommand(CancellationToken cancellationToken)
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
                    bool fileExist = File.Exists(@"C:\CurseForge\Instances\Treehouse In a Concrete Jungle\95.84.209.227_5565_deathcounter.txt");
                    if (fileExist == false)
                    {

                    }
                    else
                    {
                        string filepath = @"C:\CurseForge\Instances\Treehouse In a Concrete Jungle\95.84.209.227_5565_deathcounter.txt";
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
