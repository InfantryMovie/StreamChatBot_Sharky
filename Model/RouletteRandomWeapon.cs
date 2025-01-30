using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.Windows.Media;
using Brushes = System.Windows.Media.Brushes;
using Image = System.Windows.Controls.Image;
using ChatBot_Sharky.ViewModel;

namespace ChatBot_Sharky.Model
{
    public class RouletteRandomWeapon
    {
        public string SelectedWepon { get; set; }

        public static List<string> _selectedWeapons = new List<string>();
        public static List<WarFaceWeapon> _mainWeapon = new List<WarFaceWeapon>();
        public static List<WarFaceWeapon> _fishWeapon = new List<WarFaceWeapon>();
        public static List<WarFaceWeapon> _minecraftSummons = new List<WarFaceWeapon>();
        public static List<WarFaceWeapon> _vintageStorySummons = new List<WarFaceWeapon>();

        public static List<WarFaceWeapon> _warface333 = new List<WarFaceWeapon>();
        public static List<WarFaceWeapon> _warface555 = new List<WarFaceWeapon>();
        public static List<WarFaceWeapon> _warface777 = new List<WarFaceWeapon>();
        public static List<WarFaceWeapon> _warface888 = new List<WarFaceWeapon>();
        public static List<WarFaceWeapon> _warface1111 = new List<WarFaceWeapon>();
        public static string Profile { get; set; } = "main"; // main / fish / minecraft / vintagestory  

        public bool IsStart { get; set; }

        public bool IsEnd { get; set; }



        public RouletteRandomWeapon(string selectedWeapon) 
        {
            SelectedWepon = selectedWeapon;
            IsStart = false;
            IsEnd = false;
        }

        public static async Task LoadAllWeapon()
        {
            await Task.Run(async () => 
            {
                try
                {
                    //------------------ warface

                    await LoadWarFaceWeaponInLinst("333", _warface333);
                    await LoadWarFaceWeaponInLinst("555", _warface555);
                    await LoadWarFaceWeaponInLinst("777", _warface777);
                    await LoadWarFaceWeaponInLinst("888", _warface888);
                    await LoadWarFaceWeaponInLinst("1111", _warface1111);

                    //------------------ minecraft

                    string directoryPathMinecraftSummon = @"C:\Users\Damir\Documents\Project\в разработке\ChatBot_Sharky\bin\Debug\net6.0-windows\MinecraftSummon";

                    foreach (string filePath in Directory.GetFiles(directoryPathMinecraftSummon, "*.png"))
                    {
                        string summonName;
                        Uri summonUri;
                        using (FileStream fs = new FileStream(filePath, FileMode.Open))
                        using (Bitmap bmp = new Bitmap(fs))
                        {
                            summonName = System.IO.Path.GetFileNameWithoutExtension(filePath);
                            summonUri = new Uri(filePath);
                        }
                        _minecraftSummons.Add(new WarFaceWeapon() { WeaponName = summonName, WeaponUri = summonUri });
                    }

                    //------------------ vintagestroy

                    string directoryPathVintagestroySummon = @"C:\Users\Damir\Documents\Project\в разработке\ChatBot_Sharky\bin\Debug\net6.0-windows\VintageStorySummon";

                    foreach (string filePath in Directory.GetFiles(directoryPathVintagestroySummon, "*.png"))
                    {
                        string summonName;
                        Uri summonUri;
                        using (FileStream fs = new FileStream(filePath, FileMode.Open))
                        using (Bitmap bmp = new Bitmap(fs))
                        {
                            summonName = System.IO.Path.GetFileNameWithoutExtension(filePath);
                            summonUri = new Uri(filePath);
                        }
                        _vintageStorySummons.Add(new WarFaceWeapon() { WeaponName = summonName, WeaponUri = summonUri });
                    }
                }
                catch (Exception ex)
                {

                    Service.SendMessage($"Ошибка {ex.Message}\nВ методе RouletteRandomWeapon.LoadAllWeapon");
                    Service.AddCrashlog(ex);
                }
                


            });
        }

        static async Task LoadWarFaceWeaponInLinst(string sum, List<WarFaceWeapon> _warfaceList)
        {
            try
            {
                string directoryPathMain = $@"C:\Users\Damir\Documents\Project\в разработке\ChatBot_Sharky\bin\Debug\net6.0-windows\WarFaceWeaponImg\InfantryMovie\{sum}";

                foreach (string filePath in Directory.GetFiles(directoryPathMain, "*.png"))
                {
                    string weaponName;
                    Uri weaponUri;
                    using (FileStream fs = new FileStream(filePath, FileMode.Open))
                    using (Bitmap bmp = new Bitmap(fs))
                    {
                        weaponName = System.IO.Path.GetFileNameWithoutExtension(filePath);
                        weaponUri = new Uri(filePath);
                    }
                    _warfaceList.Add(new WarFaceWeapon() { WeaponName = weaponName, WeaponUri = weaponUri });
                }
            }
            catch (Exception ex)
            {
                Service.SendMessage($"Ошибка {ex.Message}\nВ методе RouletteRandomWeapon.LoadWarFaceWeaponInLinst");
                Service.AddCrashlog(ex);

            }
        }

        public  static List<WarFaceWeapon> GetRandomListWeapon(string selectedWeapon, int donationAmount)
        {
            List<WarFaceWeapon> shuffledWeapons = new List<WarFaceWeapon>();

            try
            {
                if (RouletteRandomWeapon.Profile == "main")
                {
                    WarFaceWeapon selectedWeaponObject = null;


                    switch (donationAmount)
                    {
                        case 333:

                            bool exist = _warface333.Any(w => w.WeaponName == selectedWeapon);
                            if (exist)
                            {
                                var weapon = _warface333.FirstOrDefault(w => w.WeaponName == selectedWeapon);
                                selectedWeaponObject = weapon;
                                SettingMainContext.AddSelectedWeapon(selectedWeaponObject);
                                //_mainWeapon.Remove(weapon);
                            }


                            //создаем рандомно отсортированный список оружия, где ровно 40 пушек


                            while (shuffledWeapons.Count < 40)
                            {

                                if (shuffledWeapons.Count == 35)
                                {
                                    if (selectedWeaponObject != null)
                                    {
                                        shuffledWeapons.Add(selectedWeaponObject); // в списке в итоге только 1 пушка на которой должна остановится рулетка
                                        continue;
                                    }
                                }

                                int randomIndex = Random.Shared.Next(_warface333.Count);
                                WarFaceWeapon randomWeapon = _warface333[randomIndex];
                                if (randomWeapon != selectedWeaponObject)
                                {
                                    shuffledWeapons.Add(randomWeapon);
                                }
                            }

                            break;

                        case 1499:

                            bool exist1499 = _warface333.Any(w => w.WeaponName == selectedWeapon);
                            if (exist1499)
                            {
                                var weapon = _warface333.FirstOrDefault(w => w.WeaponName == selectedWeapon);
                                selectedWeaponObject = weapon;
                                SettingMainContext.AddSelectedWeapon(selectedWeaponObject);
                                //_mainWeapon.Remove(weapon);
                            }


                            //создаем рандомно отсортированный список оружия, где ровно 40 пушек


                            while (shuffledWeapons.Count < 40)
                            {

                                if (shuffledWeapons.Count == 35)
                                {
                                    if (selectedWeaponObject != null)
                                    {
                                        shuffledWeapons.Add(selectedWeaponObject); // в списке в итоге только 1 пушка на которой должна остановится рулетка
                                        continue;
                                    }
                                }

                                int randomIndex = Random.Shared.Next(_warface333.Count);
                                WarFaceWeapon randomWeapon = _warface333[randomIndex];
                                if (randomWeapon != selectedWeaponObject)
                                {
                                    shuffledWeapons.Add(randomWeapon);
                                }
                            }

                            break;

                        case 555:

                            bool exist555 = _warface555.Any(w => w.WeaponName == selectedWeapon);
                            if (exist555)
                            {
                                var weapon = _warface555.FirstOrDefault(w => w.WeaponName == selectedWeapon);
                                selectedWeaponObject = weapon;
                                SettingMainContext.AddSelectedWeapon(selectedWeaponObject);
                            }


                            //создаем рандомно отсортированный список оружия, где ровно 40 пушек


                            while (shuffledWeapons.Count < 40)
                            {

                                if (shuffledWeapons.Count == 35)
                                {
                                    if (selectedWeaponObject != null)
                                    {
                                        shuffledWeapons.Add(selectedWeaponObject); // в списке в итоге только 1 пушка на которой должна остановится рулетка
                                        continue;
                                    }
                                }

                                int randomIndex = Random.Shared.Next(_warface555.Count);
                                WarFaceWeapon randomWeapon = _warface555[randomIndex];
                                if (randomWeapon != selectedWeaponObject)
                                {
                                    shuffledWeapons.Add(randomWeapon);
                                }
                            }

                            break;

                        case 2555:

                            bool exist2555 = _warface555.Any(w => w.WeaponName == selectedWeapon);
                            if (exist2555)
                            {
                                var weapon = _warface555.FirstOrDefault(w => w.WeaponName == selectedWeapon);
                                selectedWeaponObject = weapon;
                                SettingMainContext.AddSelectedWeapon(selectedWeaponObject);
                            }


                            //создаем рандомно отсортированный список оружия, где ровно 40 пушек


                            while (shuffledWeapons.Count < 40)
                            {

                                if (shuffledWeapons.Count == 35)
                                {
                                    if (selectedWeaponObject != null)
                                    {
                                        shuffledWeapons.Add(selectedWeaponObject); // в списке в итоге только 1 пушка на которой должна остановится рулетка
                                        continue;
                                    }
                                }

                                int randomIndex = Random.Shared.Next(_warface555.Count);
                                WarFaceWeapon randomWeapon = _warface555[randomIndex];
                                if (randomWeapon != selectedWeaponObject)
                                {
                                    shuffledWeapons.Add(randomWeapon);
                                }
                            }

                            break;

                        case 777:

                            bool exist777 = _warface777.Any(w => w.WeaponName == selectedWeapon);
                            if (exist777)
                            {
                                var weapon = _warface777.FirstOrDefault(w => w.WeaponName == selectedWeapon);
                                selectedWeaponObject = weapon;
                                SettingMainContext.AddSelectedWeapon(selectedWeaponObject);
                            }


                            //создаем рандомно отсортированный список оружия, где ровно 40 пушек


                            while (shuffledWeapons.Count < 40)
                            {

                                if (shuffledWeapons.Count == 35)
                                {
                                    if (selectedWeaponObject != null)
                                    {
                                        shuffledWeapons.Add(selectedWeaponObject); // в списке в итоге только 1 пушка на которой должна остановится рулетка
                                        continue;
                                    }
                                }

                                int randomIndex = Random.Shared.Next(_warface777.Count);
                                WarFaceWeapon randomWeapon = _warface777[randomIndex];
                                if (randomWeapon != selectedWeaponObject)
                                {
                                    shuffledWeapons.Add(randomWeapon);
                                }
                            }

                            break;

                        case 3555:

                            bool exist3555 = _warface777.Any(w => w.WeaponName == selectedWeapon);
                            if (exist3555)
                            {
                                var weapon = _warface777.FirstOrDefault(w => w.WeaponName == selectedWeapon);
                                selectedWeaponObject = weapon;
                                SettingMainContext.AddSelectedWeapon(selectedWeaponObject);
                            }


                            //создаем рандомно отсортированный список оружия, где ровно 40 пушек


                            while (shuffledWeapons.Count < 40)
                            {

                                if (shuffledWeapons.Count == 35)
                                {
                                    if (selectedWeaponObject != null)
                                    {
                                        shuffledWeapons.Add(selectedWeaponObject); // в списке в итоге только 1 пушка на которой должна остановится рулетка
                                        continue;
                                    }
                                }

                                int randomIndex = Random.Shared.Next(_warface777.Count);
                                WarFaceWeapon randomWeapon = _warface777[randomIndex];
                                if (randomWeapon != selectedWeaponObject)
                                {
                                    shuffledWeapons.Add(randomWeapon);
                                }
                            }

                            break;

                        case 888:

                            bool exist888 = _warface888.Any(w => w.WeaponName == selectedWeapon);
                            if (exist888)
                            {
                                var weapon = _warface888.FirstOrDefault(w => w.WeaponName == selectedWeapon);
                                selectedWeaponObject = weapon;
                                SettingMainContext.AddSelectedWeapon(selectedWeaponObject);
                            }


                            //создаем рандомно отсортированный список оружия, где ровно 40 пушек


                            while (shuffledWeapons.Count < 40)
                            {

                                if (shuffledWeapons.Count == 35)
                                {
                                    if (selectedWeaponObject != null)
                                    {
                                        shuffledWeapons.Add(selectedWeaponObject); // в списке в итоге только 1 пушка на которой должна остановится рулетка
                                        continue;
                                    }
                                }

                                int randomIndex = Random.Shared.Next(_warface888.Count);
                                WarFaceWeapon randomWeapon = _warface888[randomIndex];
                                if (randomWeapon != selectedWeaponObject)
                                {
                                    shuffledWeapons.Add(randomWeapon);
                                }
                            }

                            break;

                        case 1111:

                            bool exist1111 = _warface1111.Any(w => w.WeaponName == selectedWeapon);
                            if (exist1111)
                            {
                                var weapon = _warface1111.FirstOrDefault(w => w.WeaponName == selectedWeapon);
                                selectedWeaponObject = weapon;
                                SettingMainContext.AddSelectedWeapon(selectedWeaponObject);
                            }


                            //создаем рандомно отсортированный список оружия, где ровно 40 пушек


                            while (shuffledWeapons.Count < 40)
                            {

                                if (shuffledWeapons.Count == 35)
                                {
                                    if (selectedWeaponObject != null)
                                    {
                                        shuffledWeapons.Add(selectedWeaponObject); // в списке в итоге только 1 пушка на которой должна остановится рулетка
                                        continue;
                                    }
                                }

                                int randomIndex = Random.Shared.Next(_warface1111.Count);
                                WarFaceWeapon randomWeapon = _warface1111[randomIndex];
                                if (randomWeapon != selectedWeaponObject)
                                {
                                    shuffledWeapons.Add(randomWeapon);
                                }
                            }

                            break;


                        default:
                            break;
                    }

                }
                if (RouletteRandomWeapon.Profile == "fish")
                {
                    WarFaceWeapon selectedWeaponObject = null;

                    bool exist = _fishWeapon.Any(w => w.WeaponName == selectedWeapon);
                    if (exist)
                    {
                        var weapon = _fishWeapon.FirstOrDefault(w => w.WeaponName == selectedWeapon);
                        selectedWeaponObject = weapon;
                        SettingMainContext.AddSelectedWeapon(selectedWeaponObject);
                        //_fishWeapon.Remove(weapon);
                    }


                    //создаем рандомно отсортированный список оружия, где ровно 40 пушек


                    while (shuffledWeapons.Count < _fishWeapon.Count)
                    {
                        if (shuffledWeapons.Count == 35)
                        {
                            if (selectedWeaponObject != null)
                            {
                                shuffledWeapons.Add(selectedWeaponObject); // в списке в итоге только 1 пушка на которой должна остановится рулетка
                                continue;
                            }
                        }

                        int randomIndex = Random.Shared.Next(_fishWeapon.Count);
                        WarFaceWeapon randomWeapon = _fishWeapon[randomIndex];
                        if (randomWeapon != selectedWeaponObject)
                        {
                            shuffledWeapons.Add(randomWeapon);
                        }
                    }

                    /*if (selectedWeaponObject != null)
                    {
                        shuffledWeapons.Add(selectedWeaponObject); // в списке в итоге только 1 пушка на которой должна остановится рулетка
                    }*/
                }
                if (RouletteRandomWeapon.Profile == "minecraft")
                {
                    WarFaceWeapon selectedSummonObject = null;

                    bool exist = _minecraftSummons.Any(w => w.WeaponName == selectedWeapon);
                    if (exist)
                    {
                        var summon = _minecraftSummons.FirstOrDefault(w => w.WeaponName == selectedWeapon);
                        selectedSummonObject = summon;
                        SettingMainContext.AddSelectedWeapon(selectedSummonObject);
                        //_fishWeapon.Remove(weapon);
                    }


                    //создаем рандомно отсортированный список оружия, где ровно 40 пушек


                    while (shuffledWeapons.Count < 40)
                    {
                        if (shuffledWeapons.Count == 35)
                        {
                            if (selectedSummonObject != null)
                            {
                                shuffledWeapons.Add(selectedSummonObject); // в списке в итоге только 1 Объект на которой должна остановится рулетка
                                continue;
                            }
                        }

                        int randomIndex = Random.Shared.Next(_minecraftSummons.Count);
                        var randomSummon = _minecraftSummons[randomIndex];
                        if (randomSummon != selectedSummonObject)
                        {
                            shuffledWeapons.Add(randomSummon);
                        }
                    }

                    /*if (selectedWeaponObject != null)
                    {
                        shuffledWeapons.Add(selectedWeaponObject); // в списке в итоге только 1 пушка на которой должна остановится рулетка
                    }*/
                }
                if (RouletteRandomWeapon.Profile == "vintagestory")
                {
                    WarFaceWeapon selectedSummonObject = null;

                    bool exist = _vintageStorySummons.Any(w => w.WeaponName == selectedWeapon);
                    if (exist)
                    {
                        var summon = _vintageStorySummons.FirstOrDefault(w => w.WeaponName == selectedWeapon);
                        selectedSummonObject = summon;
                        SettingMainContext.AddSelectedWeapon(selectedSummonObject);
                    }


                    //создаем рандомно отсортированный список оружия, где ровно 40 пушек


                    while (shuffledWeapons.Count < 40)
                    {
                        if (shuffledWeapons.Count == 35)
                        {
                            if (selectedSummonObject != null)
                            {
                                shuffledWeapons.Add(selectedSummonObject); // в списке в итоге только 1 Объект на которой должна остановится рулетка
                                continue;
                            }
                        }

                        int randomIndex = Random.Shared.Next(_vintageStorySummons.Count);
                        var randomSummon = _vintageStorySummons[randomIndex];
                        if (randomSummon != selectedSummonObject)
                        {
                            shuffledWeapons.Add(randomSummon);
                        }
                    }


                }
            }
            catch (Exception ex)
            {
                Service.SendMessage($"Ошибка {ex.Message}\nВ методе RouletteRandomWeapon.GetRandomListWeapon");
                Service.AddCrashlog(ex);
                throw;
            }

            

            return shuffledWeapons;
        }

        public static void CreateRouletteAsync(Canvas rouletteCanvas, double currentPosition)
        {

            


        }

        public static WarFaceWeapon GetRandomChallange(int donationAmount)
        {
            WarFaceWeapon weapon = null;

            try
            {
                if (Profile == "main")
                {
                    switch (donationAmount)
                    {
                        case 333:

                            weapon = _warface333[Random.Shared.Next(_warface333.Count)];
                            break;

                        case 1499:

                            weapon = _warface333[Random.Shared.Next(_warface333.Count)];
                            break;

                        case 2555:

                            weapon = _warface555[Random.Shared.Next(_warface333.Count)];
                            break;

                        case 555:

                            weapon = _warface555[Random.Shared.Next(_warface555.Count)];
                            break;

                        case 777:

                            weapon = _warface777[Random.Shared.Next(_warface777.Count)];
                            break;

                        case 3555:

                            weapon = _warface777[Random.Shared.Next(_warface777.Count)];
                            break;

                        case 888:

                            weapon = _warface888[Random.Shared.Next(_warface888.Count)];
                            break;

                        case 1111:

                            weapon = _warface1111[Random.Shared.Next(_warface1111.Count)];
                            break;


                        default:
                            break;
                    }

                }
                if (Profile == "fish")
                {
                    weapon = _fishWeapon[Random.Shared.Next(_fishWeapon.Count)];
                }
                if (Profile == "minecraft")
                {
                    weapon = _minecraftSummons[Random.Shared.Next(_minecraftSummons.Count)];
                }
                if (Profile == "vintagestory")
                {
                    weapon = _vintageStorySummons[Random.Shared.Next(_vintageStorySummons.Count)];
                }
            }
            catch (Exception ex)
            {

                Service.SendMessage($"Ошибка {ex.Message} в RouletteRandomWeapon.GetRandomChallange");
                Service.AddCrashlog(ex);
            }
            

            return weapon;


        }
    }

    public class WarFaceWeapon
    {
        public string WeaponName { get; set; }
        public Uri WeaponUri { get; set; }
    }

}
