using ChatBot_Sharky.Model.CommandsFolder;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Input;

namespace ChatBot_Sharky.Model.UserFolder
{
    public class VintageStoryTitle
    {
        public int Id { get; set; }
        public int TitleLevel { get; set; }      // Уровень титула (1–10)
        public string MonsterName { get; set; } // Какому монстру соответствует
        public string TitleName { get; set; }    // Название титула
        public double BonusSpawn { get; set; }   // Бонус множителя

        public readonly static Dictionary<int, string> TitlesLevelAndName = new Dictionary<int, string>
        {
            {1 , "Укротитель" },
            {2 , "Охотник на" },
            {3 , "Гроза" },
            {4 , "Владыка" },
            {5 , "Повелитель" },
            {6 , "Легенда" },
            {7 , "Господин" },
            {8 , "Разрушитель" },
            {9 , "Покоритель" },
            {10 , "Властелин" },
        };

        static Object LockMonsterDictinary = new object();
        public readonly static Dictionary<string,string> monsterDictinary = new Dictionary<string, string>
        {
            { "ampel", "Ампелей" },
            { "bear", "Медведей" },
            { "bell", "Колоколов" },
            { "bullshark", "Бычьих Акул" },
            { "drifterdeep", "Глубоких Дрифтеров" },
            { "drifterdoublehead", "Двухголовых Дрифтеров" },
            { "drifternightmare", "Кошмарных Дрифтеров" },
            { "driftertainted", "Загнивших Дрифтеров" },
            { "tick", "Тикающих" },
            { "shintorika", "Шинторик" },
            { "hyena", "Гиен" },
            { "hshark", "Акул Молот" },
            { "locust", "Бронзовой Саранчи" },
            { "locustcorrupt", "Искаженной Саранчи" },
            { "locustsaw", "Саранчи с Пилой" },
            { "wolf", "Волков" },
            { "shark", "Белых Акул" },
            { "pig", "Свиней" },
            { "chiken", "Петухов" },
            { "sheep", "Баранов" },
            { "tpx5000", "Турист" },
            { "tpx10000", "Заядлый Турист" },
            { "tpx15000", "Турист на ПМЖ" },
        };

        public static string GetTitleWhisName(string mosnterName)
        {
            lock (LockMonsterDictinary)
            {
                if(!monsterDictinary.ContainsKey(mosnterName))
                {
                    return string.Empty;
                }

                return monsterDictinary[mosnterName];
            }
        }
        public static List<VintageStoryTitle> GenerateTitles()
        {
            var monsters = new List<string> { "Ампелей", "Медведей", "Колоколов", "Бычьих Акул", "Глубоких Дрифтеров", "Двухголовых Дрифтеров", "Кошмарных Дрифтеров", "Загнивших Дрифтеров","Тикающих", "Шинторик", "Гиен", "Акул Молот", "Бронзовой Саранчи", 
            "Искаженной Саранчи", "Саранчи с Пилой", "Белых Акул", "Волков"};


            var titleTemplates = new List<string>
            {
                "Укротитель", "Охотник на", "Гроза", "Владыка", "Повелитель", "Легенда", "Господин", "Разрушитель", "Покоритель", "Властелин"
            };

            var titleTuristTemplates = new List<string>
            {
                "Турист", "Путешественник", "Странник", "Пилигрим", "Кочевник", "Исследователь", "Хоббит",  "Скиталец", "Кругосветный Путешественник", "Турист на ПМЖ"
            };


            var titles = new List<VintageStoryTitle>();

            foreach (var monster in monsterDictinary)
            {
                for (int level = 1; level <= 10; level++)
                {
                    double bonus = 1.0 + (level * 0.5);

                    if(monster.Key.Contains("tpx"))
                    {
                        titles.Add(new VintageStoryTitle
                        {
                            TitleLevel = level,
                            MonsterName = monster.Key,
                            TitleName = $"{titleTuristTemplates[level - 1]}",
                            BonusSpawn = bonus
                        });
                    }
                    else
                    {

                        titles.Add(new VintageStoryTitle
                        {
                            TitleLevel = level,
                            MonsterName = monster.Key,
                            TitleName = $"{titleTemplates[level - 1]} {monster.Value}",
                            BonusSpawn = bonus
                        });
                    }
                }
            }

            return titles;
        }

        public static string CheckUpdateTitle(double titleLevel)
        {
            string titleName = "";
            if (titleLevel != (int)titleLevel) return titleName;

            int level = (int)Math.Floor(titleLevel);
            Service.SendMessage($"TitleLevel: {level}");
            if (TitlesLevelAndName.ContainsKey(level))
            {
                titleName = TitlesLevelAndName[level];
            }

            return titleName;
        }


    }

}
