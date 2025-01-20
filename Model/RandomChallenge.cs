using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBot_Sharky.Model
{
    public class RandomChallenge
    {
        public static List<string> RandomChallenges { get; set; } = new List<string>(); 
        public static List<string> Warface333 { get; set; } = new List<string>();
        public static List<string> Warface555 { get; set; } = new List<string>();
        public static List<string> Warface777 { get; set; } = new List<string>();

        public string Name { get; set; }
        public static bool IsGet { get; set; }
        public static async Task LoadChallange()
        {
            //Основа
            string[] weaponName =
            {
                "АК-103 Штык + Подствол + 3х", "каждый рауд новый класс", "АС-ВАЛ", "Только Топор", "AA-12", "Макмиллан",
                "MP5", "ACR", "JackHammer", "HUD off", "Жнец", "Cobray Striker", "Usas", "Daewoo k3 Штурм",
                "FN F2000", "FN SCAR-L PDW", "UMP CUSTOM", "FN P90", "JS 9mm", "Мосина", "Наган",
                "ПКМ Зенит от бедра", "SMG-45", "Thompson", "Stealth Pistol", "Vigilance", "ППШ-41 Победа",
                "АКС-74у", "Uzi Pro", "Gilboa Snake DBR", "Золотой AM-17", "Tavor TS12 Custom", "Fostech Origin-12",
                "Remington Model 870 Special", "Winchester 1887", "Sentry 12", "Золотой Mossberg 590 Custom", "Cobray Striker Special",
                "Derya MK-10 VR 102", "Kel-Tec KS7", "SPAS-12 Special", "Калашников MP-155 Ultima", "MAG-7",
                "Chiappa", "Utas UTS-15", "Uzkon", "Enfield", "F90", "Harms CQR",
                "AK-47", "G36 Assault", "Grot", "IWI Galil ACE Gen II", "IMBEL IA2", "ОЦ-14",
                "KAC PDW", "M4A1 Custom", "AK-15 Custom", "Абакан", "Radon Киберпанк", "Золотой Sten MkIIS",
                "Ак-12", "VHS-2", "Grot", "HCAR", "M16A3 Custom", "FN FAL",
                "Золотая Beretta ARX160", "Grot", "AWP ЭЛИТА", "G28", "Kel-Tec RDB-C", "Золотой Kar98k"
            };

            foreach (var item in weaponName)
            {
                RandomChallenges.Add(item);
            }


        }

        public static void LoadMainWeapon()
        {
            //Основа
            RandomChallenges.Clear();
            string[] weaponName =
            {
                "АК-103 Штык + Подствол + 3х", "каждый рауд новый класс", "АС-ВАЛ", "Только Топор", "AA-12", "Макмиллан",
                "MP5", "ACR", "JackHammer", "HUD off", "Жнец", "Cobray Striker", "Usas", "Daewoo k3 Штурм",
                "FN F2000", "FN SCAR-L PDW", "UMP CUSTOM", "FN P90", "JS 9mm", "Мосина", "Наган",
                "ПКМ Зенит от бедра", "SMG-45", "Thompson", "Stealth Pistol", "Vigilance", "ППШ-41 Победа",
                "АКС-74у", "Uzi Pro", "Gilboa Snake DBR", "Золотой AM-17", "Tavor TS12 Custom", "Fostech Origin-12",
                "Remington Model 870 Special", "Winchester 1887", "Sentry 12", "Золотой Mossberg 590 Custom", "Cobray Striker Special",
                "Derya MK-10 VR 102", "Kel-Tec KS7", "SPAS-12 Special", "Калашников MP-155 Ultima", "MAG-7",
                "Chiappa", "Utas UTS-15", "Uzkon", "Enfield", "F90", "Harms CQR",
                "AK-47", "G36 Assault", "Grot", "IWI Galil ACE Gen II", "IMBEL IA2", "ОЦ-14",
                "KAC PDW", "M4A1 Custom", "AK-15 Custom", "Абакан", "Radon Киберпанк", "Золотой Sten MkIIS",
                "Ак-12", "VHS-2", "Grot", "HCAR", "M16A3 Custom", "FN FAL",
                "Золотая Beretta ARX160", "Grot", "AWP ЭЛИТА", "G28", "Kel-Tec RDB-C", "Золотой Kar98k"
            };

            foreach (var item in weaponName)
            {
                RandomChallenges.Add(item);
            }
            Service.SendMessage($"Список оружия для рулетки с аккаунта Инфантримен__ загружен");
        }

        public static void LoadFishWeapon()
        {
            //рыба

            RandomChallenges.Clear();
            string[] weaponName =
            {
                "F90", "AK-47", "АК АЛЬФА", "VHS-2", "SAI GRY AR-15", "AK-103",
                "Calico M995a", "G36K", "Tavor TAR-12", "Cobalt Kinetics EDGE Rifle", "IMBEL IA2",
                "РПД Custom", "АС-ВАЛ", "Galil AR", "Tavor TS12 Custom", "Typhoon F12",
                "SAP6", "Сайга H.G.C. Custom", "Sidewinder Venom", "Benelli M4 Classic", "Benelli Nova Tactical",
                "Remington 870 CB", "Сайга", "MC 255 12", "Hawk Pump", "Сайга Spike",
                "Derya MK-10 VR 102", "Stealth Pistol", "ACR CQB Custom", "Gilboa Snake DBR", "M4 SMG Custom",
                "LWRC SMG-45", "Kriss Super V Custom", "Uzi Pro", "MP5A5 Custom", "Kriss Super V",
                "Daewoo K1", "AK-9", "ПП-2000", "Twenty-Seven", "G28", "Двл"
            };

            foreach (var item in weaponName)
            {
                RandomChallenges.Add(item);
            }

            Service.SendMessage($"Список оружия для рулетки с аккаунта Рыба загружен");
        }

        public static void LoadMinecraftSummon()
        {
            //майнкрафт

            RandomChallenges.Clear();
            string[] summonName =
            {           
                "axe", "blindness", "boarx5", "boat", "bread", "brute", "brutex5", "chest", "chickenx5", "cowx5", "deerx5", "hunger", "heal", "pickaxe", "sheepx5", "skeleton", "skeletonx5", "speed", "spider",
                "spiderx5", "zombie", "zombiex5", "beex5", "drownedx5", "catx5", "camelx5", "vindicatorx5", "creeperx5", "weakness", "wither", "slowness", "poison", "miningfatigue", "levitation", "winterwolfx5",
                "goblinknightx5", "trollx5", "blockchaingoblinx5", "carminitegolemx5", "deathtomex5", "mistwolfx5", "pinchbeetlex5", "rotwalkerx5", "rotlingx5", "rotbeastx5", "hoglinx5",
            };

            foreach (var item in summonName)
            {
                RandomChallenges.Add(item);
            }

            Service.SendMessage($"Список пакостей для рулетки по майнкрафт подгружен");
        }
        public static string GetRandomChallange()
        {
            Random random = new Random();
            return RandomChallenges[random.Next(RandomChallenges.Count)];


        }

    }
}
