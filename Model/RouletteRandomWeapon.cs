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

        public static List<WarFaceWeapon> _warface333 = new List<WarFaceWeapon>();
        public static List<WarFaceWeapon> _warface555 = new List<WarFaceWeapon>();
        public static List<WarFaceWeapon> _warface777 = new List<WarFaceWeapon>();
        public static List<WarFaceWeapon> _warface888 = new List<WarFaceWeapon>();
        public static List<WarFaceWeapon> _warface1111 = new List<WarFaceWeapon>();
        public static string Profile { get; set; } = "main"; // main / fish /minecraft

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
                    /*string directoryPathFish = @"C:\Users\Дамир\Documents\Project\в разработке\ChatBot_Sharky\bin\Debug\net6.0-windows\WarFaceWeaponImg\Fish";

                    foreach (string filePath in Directory.GetFiles(directoryPathFish, "*.png"))
                    {
                        string weaponName;
                        Uri weaponUri;
                        using (FileStream fs = new FileStream(filePath, FileMode.Open))
                        using (Bitmap bmp = new Bitmap(fs))
                        {
                            weaponName = System.IO.Path.GetFileNameWithoutExtension(filePath);
                            weaponUri = new Uri(filePath);
                        }
                        _fishWeapon.Add(new WarFaceWeapon() { WeaponName = weaponName, WeaponUri = weaponUri });
                    }*/


                    //------------------ warface

                    await LoadWarFaceWeaponInLinst("333", _warface333);
                    await LoadWarFaceWeaponInLinst("555", _warface555);
                    await LoadWarFaceWeaponInLinst("777", _warface777);
                    await LoadWarFaceWeaponInLinst("888", _warface888);
                    await LoadWarFaceWeaponInLinst("1111", _warface1111);

                    /*string directoryPathMain333 = @"C:\Users\Дамир\Documents\Project\в разработке\ChatBot_Sharky\bin\Debug\net6.0-windows\WarFaceWeaponImg\InfantryMovie\333";

                    foreach (string filePath in Directory.GetFiles(directoryPathMain333, "*.png"))
                    {
                        string weaponName;
                        Uri weaponUri;
                        using (FileStream fs = new FileStream(filePath, FileMode.Open))
                        using (Bitmap bmp = new Bitmap(fs))
                        {
                            weaponName = System.IO.Path.GetFileNameWithoutExtension(filePath);
                            weaponUri = new Uri(filePath);
                        }
                        _warface333.Add(new WarFaceWeapon() { WeaponName = weaponName, WeaponUri = weaponUri });
                    }


                    string directoryPathMain555 = @"C:\Users\Дамир\Documents\Project\в разработке\ChatBot_Sharky\bin\Debug\net6.0-windows\WarFaceWeaponImg\InfantryMovie\555";

                    foreach (string filePath in Directory.GetFiles(directoryPathMain555, "*.png"))
                    {
                        string weaponName;
                        Uri weaponUri;
                        using (FileStream fs = new FileStream(filePath, FileMode.Open))
                        using (Bitmap bmp = new Bitmap(fs))
                        {
                            weaponName = System.IO.Path.GetFileNameWithoutExtension(filePath);
                            weaponUri = new Uri(filePath);
                        }
                        _warface555.Add(new WarFaceWeapon() { WeaponName = weaponName, WeaponUri = weaponUri });
                    }

                    string directoryPathMain777 = @"C:\Users\Дамир\Documents\Project\в разработке\ChatBot_Sharky\bin\Debug\net6.0-windows\WarFaceWeaponImg\InfantryMovie\777";

                    foreach (string filePath in Directory.GetFiles(directoryPathMain777, "*.png"))
                    {
                        string weaponName;
                        Uri weaponUri;
                        using (FileStream fs = new FileStream(filePath, FileMode.Open))
                        using (Bitmap bmp = new Bitmap(fs))
                        {
                            weaponName = System.IO.Path.GetFileNameWithoutExtension(filePath);
                            weaponUri = new Uri(filePath);
                        }
                        _warface777.Add(new WarFaceWeapon() { WeaponName = weaponName, WeaponUri = weaponUri });
                    }

                    string directoryPathMain888 = @"C:\Users\Дамир\Documents\Project\в разработке\ChatBot_Sharky\bin\Debug\net6.0-windows\WarFaceWeaponImg\InfantryMovie\888";

                    foreach (string filePath in Directory.GetFiles(directoryPathMain888, "*.png"))
                    {
                        string weaponName;
                        Uri weaponUri;
                        using (FileStream fs = new FileStream(filePath, FileMode.Open))
                        using (Bitmap bmp = new Bitmap(fs))
                        {
                            weaponName = System.IO.Path.GetFileNameWithoutExtension(filePath);
                            weaponUri = new Uri(filePath);
                        }
                        _warface888.Add(new WarFaceWeapon() { WeaponName = weaponName, WeaponUri = weaponUri });
                    }
                    */

                    //------------------ warface

                    //------------------ minecraft

                    string directoryPathMinecraftSummon = @"C:\Users\Дамир\Documents\Project\в разработке\ChatBot_Sharky\bin\Debug\net6.0-windows\MinecraftSummon";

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
            string directoryPathMain = $@"C:\Users\Дамир\Documents\Project\в разработке\ChatBot_Sharky\bin\Debug\net6.0-windows\WarFaceWeaponImg\InfantryMovie\{sum}";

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

        public  static List<WarFaceWeapon> GetRandomListWeapon(string selectedWeapon, int donationAmount)
        {
            List<WarFaceWeapon> shuffledWeapons = new List<WarFaceWeapon>();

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

                    case 555:

                        bool exist555 = _warface555.Any(w => w.WeaponName == selectedWeapon);
                        if (exist555)
                        {
                            var weapon = _warface555.FirstOrDefault(w => w.WeaponName == selectedWeapon);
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



               

                /*if(selectedWeaponObject != null)
                {
                    shuffledWeapons.Add(selectedWeaponObject); // в списке в итоге только 1 пушка на которой должна остановится рулетка
                }*/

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

            return shuffledWeapons;
        }

        public static void CreateRouletteAsync(Canvas rouletteCanvas, double currentPosition)
        {

            


        }

        public static WarFaceWeapon GetRandomChallange(int donationAmount)
        {
            WarFaceWeapon weapon = null;

            if (Profile == "main")
            {
                switch (donationAmount)
                {
                    case 333:

                        weapon = _warface333[Random.Shared.Next(_warface333.Count)];
                        break;

                    case 555:

                        weapon = _warface555[Random.Shared.Next(_warface555.Count)];
                        break;

                    case 777:

                        weapon = _warface777[Random.Shared.Next(_warface777.Count)];
                        break;

                    case 888:

                        weapon = _warface888[Random.Shared.Next(_warface888.Count)];
                        break;

                    case 1111:

                        weapon = _warface1111[Random.Shared.Next(_warface888.Count)];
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

            return weapon;


        }
    }

    public class WarFaceWeapon
    {
        public string WeaponName { get; set; }
        public Uri WeaponUri { get; set; }
    }

}
