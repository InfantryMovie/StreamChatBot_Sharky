using ChatBot_Sharky.Model.SoundFolder;
using ChatBot_Sharky.Model.StreamPlatformFolder;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Input;
using static System.Net.Mime.MediaTypeNames;

namespace ChatBot_Sharky.Model.CommandsFolder
{
    public abstract class BaseCommand
    {
        protected static Dictionary<string, BaseCommand> Commands = new Dictionary<string, BaseCommand>();
        static SemaphoreSlim Semaphore = new SemaphoreSlim(1, 1);
        protected static SemaphoreSlim SemaphoreBaseCommand = new SemaphoreSlim(1, 1);

        public string[] Name { get; set; }
        public int Amount { get; set; }
        public int Delay { get ;  set ; }
        public bool IsRun { get; set ; }

        public abstract Task Execute(StreamMessage message);
        public abstract Task AddCommandAsync();
        
        public static async Task HandleMEssage(StreamMessage message)
        {
            await Semaphore.WaitAsync();
            try
            {
                message.MessageText = message.MessageText.Trim();
                string[] messages = message.MessageText.ToLower().Split(" ");
                string key = messages[0].Trim();
                if (Commands.ContainsKey(key.ToLower().Trim())) // проверка команд
                {
                    if (key == "!команды" || key == "!command")
                    {
                        if (message.MessageText != key) return;
                        
                    }
                        
                    BaseCommand command = Commands[key];
                    await command.Execute(message);
                }
                if(BaseSound.Commands.ContainsKey(key.ToLower().Trim())) // проверка команд на звуки
                {
                    BaseSound command = BaseSound.Commands[key];
                    command.Execute(message);
                }
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message}. В методе BaseCommand.HandleMEssage");
            }
            finally
            {
                Semaphore.Release();
            }
           
        }
        public async static void LoadMinecraftCommand()
        {
            Commands.Clear();
            CommandListCommand commandListCommand = new CommandListCommand();
            await commandListCommand.AddCommandAsync();

            HelpCommand helpCommand = new HelpCommand();
            await helpCommand.AddCommandAsync();

            MyScoreCommand scoreCommand = new MyScoreCommand();
            await scoreCommand.AddCommandAsync();

            GetSubscribeYouTubeDateCommand getSubscribeYouTubeDateCommand = new GetSubscribeYouTubeDateCommand();
            await getSubscribeYouTubeDateCommand.AddCommandAsync();

            DonateCommand donateCommand = new DonateCommand();
            await donateCommand.AddCommandAsync();

            MusicCommand musicCommand = new MusicCommand();
            await musicCommand.AddCommandAsync();

            WhatIsPlayCommand whatIsPlayCommand = new WhatIsPlayCommand();
            await whatIsPlayCommand.AddCommandAsync();

            LastPlayedSongCommand lastPlayedSong = new LastPlayedSongCommand();
            await lastPlayedSong.AddCommandAsync();

            TelegramCommand telegramCommand = new TelegramCommand();
            await telegramCommand.AddCommandAsync();

            VkCommand vkCommand = new VkCommand();
            await vkCommand.AddCommandAsync();

            BoostyCommand boostyCommand = new BoostyCommand();
            await boostyCommand.AddCommandAsync();

            BoostyStatCommand boostyStatCommand = new BoostyStatCommand();
            await boostyStatCommand.AddCommandAsync();

            VkPlayLiveCommand vkPlayLiveCommand = new VkPlayLiveCommand();
            await vkPlayLiveCommand.AddCommandAsync();

            TrovoCommand trovoCommand = new TrovoCommand();
            await trovoCommand.AddCommandAsync();

            RandomScreamerCommand randomScreamerCommand = new RandomScreamerCommand();
            await randomScreamerCommand.AddCommandAsync();

            MailCommand mailCommand = new MailCommand();
            await mailCommand.AddCommandAsync();

            SborkaCommand sborkaCommand = new SborkaCommand();
            await sborkaCommand.AddCommandAsync();

            TwitchCommand twitchCommand = new TwitchCommand();
            await twitchCommand.AddCommandAsync();

            ServerCommand serverCommand = new ServerCommand();
            await serverCommand.AddCommandAsync();

            GoodGameCommand gg = new GoodGameCommand();
            await gg.AddCommandAsync();

            VintageStoryTitleCommand vintageStoryTitleCommand = new VintageStoryTitleCommand();
            await vintageStoryTitleCommand.AddCommandAsync();

            VintageStoryMonsterNameForTitleCommand vintageStoryMonsterNameForTitleCommand = new VintageStoryMonsterNameForTitleCommand();
            await vintageStoryMonsterNameForTitleCommand.AddCommandAsync();

            RouletteRandonWeaponCommand rouletteRandonWeaponCommand = new RouletteRandonWeaponCommand();
            await rouletteRandonWeaponCommand.AddCommandAsync();

            GenderCommand genderCommand = new GenderCommand();
            await genderCommand.AddCommandAsync();

            DiscordCommand discordCommand = new DiscordCommand();
            await discordCommand.AddCommandAsync();

            RandomObvalSoundCommand randomObvalSoundCommand = new RandomObvalSoundCommand();
            await randomObvalSoundCommand.AddCommandAsync();

            TodoCommand todoCommand = new TodoCommand();
            await todoCommand.AddCommandAsync();

            TeknolodzhiCommand teknolodzhiCommand = new TeknolodzhiCommand();
            await teknolodzhiCommand.AddCommandAsync();

            AhShitCommand ahShitCommand = new AhShitCommand();
            await ahShitCommand.AddCommandAsync();

            SleepCommand sleepCommand = new SleepCommand();
            await sleepCommand.AddCommandAsync();

            GracCommand graracCommand = new GracCommand();
            await graracCommand.AddCommandAsync();

            FailCommand failCommand = new FailCommand();
            await failCommand.AddCommandAsync();

            LinkedUserAccauntCommand userLinkedCmd = new LinkedUserAccauntCommand();
            await userLinkedCmd.AddCommandAsync();

            MyLinkedAccauntCommand myLinkedAccauntCommand = new MyLinkedAccauntCommand();
            await myLinkedAccauntCommand.AddCommandAsync();

            StopLinkAccountCommand stopLinkAccountCommand = new StopLinkAccountCommand();
            await stopLinkAccountCommand.AddCommandAsync();

            HarvestSpaysCommand harvestSpaysCommand = new HarvestSpaysCommand();
            await harvestSpaysCommand.AddCommandAsync();

            Service.SendMessage("Команды для игры Minecraft загружены.");
        }
        public static async void LoadWarFaceCommand()
        {
            Commands.Clear();
            CommandListCommand commandListCommand = new CommandListCommand();
            await commandListCommand.AddCommandAsync();

            HelpCommand helpCommand = new HelpCommand();
            await helpCommand.AddCommandAsync();

            MyScoreCommand scoreCommand = new MyScoreCommand();
            await scoreCommand.AddCommandAsync();

            GetSubscribeYouTubeDateCommand getSubscribeYouTubeDateCommand = new GetSubscribeYouTubeDateCommand();
            await getSubscribeYouTubeDateCommand.AddCommandAsync();

            DonateCommand donateCommand = new DonateCommand();
            await donateCommand.AddCommandAsync();

            MusicCommand musicCommand = new MusicCommand();
            await musicCommand.AddCommandAsync();

            WhatIsPlayCommand whatIsPlayCommand = new WhatIsPlayCommand();
            await whatIsPlayCommand.AddCommandAsync();

            LastPlayedSongCommand lastPlayedSong = new LastPlayedSongCommand();
            await lastPlayedSong.AddCommandAsync();

            TelegramCommand telegramCommand = new TelegramCommand();
            await telegramCommand.AddCommandAsync();

            VkCommand vkCommand = new VkCommand();
            await vkCommand.AddCommandAsync();

            BoostyCommand boostyCommand = new BoostyCommand();
            await boostyCommand.AddCommandAsync();

            BoostyStatCommand boostyStatCommand = new BoostyStatCommand();
            await boostyStatCommand.AddCommandAsync();

            VkPlayLiveCommand vkPlayLiveCommand = new VkPlayLiveCommand();
            await vkPlayLiveCommand.AddCommandAsync();

            TrovoCommand trovoCommand = new TrovoCommand();
            await trovoCommand.AddCommandAsync();

            RouletteRandonWeaponCommand rouletteRandonWeaponCommand = new RouletteRandonWeaponCommand();
            await rouletteRandonWeaponCommand.AddCommandAsync();

            GameRequestCommand gameRequestCommand = new GameRequestCommand();
            await gameRequestCommand.AddCommandAsync();

            RandomScreamerCommand randomScreamerCommand = new RandomScreamerCommand();
            await randomScreamerCommand.AddCommandAsync();

            WarFaceTeammateAddCommand warFaceTeammateAddCommand = new WarFaceTeammateAddCommand();
            await warFaceTeammateAddCommand.AddCommandAsync();

            MailCommand mailCommand = new MailCommand();
            await mailCommand.AddCommandAsync();

            TwitchCommand twitchCommand = new TwitchCommand();
            await twitchCommand.AddCommandAsync();

            ServerCommand serverCommand = new ServerCommand();
            await serverCommand.AddCommandAsync();


            GoodGameCommand gg = new GoodGameCommand();
            await gg.AddCommandAsync();

            GenderCommand genderCommand = new GenderCommand();
            await genderCommand.AddCommandAsync();

            DiscordCommand discordCommand = new DiscordCommand();
            await discordCommand.AddCommandAsync();

            RandomObvalSoundCommand randomObvalSoundCommand = new RandomObvalSoundCommand();
            await randomObvalSoundCommand.AddCommandAsync();

            TodoCommand todoCommand = new TodoCommand();
            await todoCommand.AddCommandAsync();

            TeknolodzhiCommand teknolodzhiCommand = new TeknolodzhiCommand();
            await teknolodzhiCommand.AddCommandAsync();

            AhShitCommand ahShitCommand = new AhShitCommand();
            await ahShitCommand.AddCommandAsync();

            SleepCommand sleepCommand = new SleepCommand();
            await sleepCommand.AddCommandAsync();

            GracCommand graracCommand = new GracCommand();
            await graracCommand.AddCommandAsync();

            FailCommand failCommand = new FailCommand();
            await failCommand.AddCommandAsync();

            LinkedUserAccauntCommand userLinkedCmd = new LinkedUserAccauntCommand();
            await userLinkedCmd.AddCommandAsync();

            MyLinkedAccauntCommand myLinkedAccauntCommand = new MyLinkedAccauntCommand();
            await myLinkedAccauntCommand.AddCommandAsync();

            StopLinkAccountCommand stopLinkAccountCommand = new StopLinkAccountCommand();
            await stopLinkAccountCommand.AddCommandAsync();

            HarvestSpaysCommand harvestSpaysCommand = new HarvestSpaysCommand();
            await harvestSpaysCommand.AddCommandAsync();

            Service.SendMessage("Команды для игры WarFace загружены.");
        }

        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType())
            {
                return false;
            }
            BaseCommand other = (BaseCommand)obj;
            return this.Amount == other.Amount; 
        }

        public override int GetHashCode()
        {
            return this.Name.GetHashCode(); 
        }

    }
}
