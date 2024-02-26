using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBot_Sharky
{
    public class RandomChallenge
    {
        public static List<string> RandomChallenges = new List<string>();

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
                RandomChallenge.RandomChallenges.Add(item);
            }


        }
        public static string GetRandomChallange()
        {
            Random random = new Random();
            return RandomChallenges[random.Next(RandomChallenges.Count)];


        }

    }
}
