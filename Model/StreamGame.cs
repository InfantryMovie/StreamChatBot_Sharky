using ChatBot_Sharky.Model.CommandsFolder;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBot_Sharky.Model
{
    public static class StreamGame
    {
        public static string Name { get; set; } = string.Empty;
        const string FILE_NAME = "StreamGameName.json";

        public async static Task GetName()
        {
            if (!File.Exists(FILE_NAME))
            {
                Service.SendMessage($"Файл {FILE_NAME} не найден");
                return;
            }

            string jsonContent = File.ReadAllText(FILE_NAME);
            JObject jObject = JObject.Parse(jsonContent);

            if (jObject.TryGetValue("GameName", out JToken token))
            {
                Name = token.ToString();

                if(Name.ToLower() == "warface") RouletteRandomWeapon.Profile = "main";
                else  RouletteRandomWeapon.Profile = Name;

                switch (Name.ToLower())
                {
                    case "minecraft":
                        LconIntegration lconIntegrationMinecraft = new LconIntegration();
                        lconIntegrationMinecraft.Run();

                        await MinecraftCommand.LoadCommands();

                        //await MinecraftGroupMonster.LoadAllMonstersAsync();
                        //MinecraftGroupMonster.GroupMonsterHandlerAsync();
                        break;

                    case "vintagestory":
                        LconIntegration lconIntegrationVintageStory = new LconIntegration();
                        lconIntegrationVintageStory.Run();

                        await VintageStoryCommand.LoadCommands();

                        VintageStoryGroupMonster.GroupMonsterHandlerAsync();

                        break;

                    default:
                        break;
                }
               

               
            }
            else
            {
                Service.SendMessage("Поле 'GameName' отсутствует в файле");
                return;
            }
        }

        public static void SetName(string newGameName)
        {
            Name = newGameName;
            if (Name.ToLower() == "warface") RouletteRandomWeapon.Profile = "main";
            else RouletteRandomWeapon.Profile = Name;

            if (!File.Exists(FILE_NAME))
            {
                Service.SendMessage($"Файл {FILE_NAME} не найден");
                return;
            }

            string jsonContent = File.ReadAllText(FILE_NAME);
            JObject jObject = JObject.Parse(jsonContent);

            if (jObject["GameName"] != null)
            {
                jObject["GameName"] = newGameName;
                string updatedJson = jObject.ToString();
                File.WriteAllText(FILE_NAME, updatedJson);
                Service.SendMessage($"Значение поля 'GameName' успешно изменено на '{newGameName}'");
            }
            else
            {
                Service.SendMessage("Поле 'GameName' отсутствует в файле");
            }
        }
    }
}
