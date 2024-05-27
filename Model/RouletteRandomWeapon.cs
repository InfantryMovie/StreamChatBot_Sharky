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
        public static string Profile { get; set; } = "fish"; // main / fish /minecraft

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
            await Task.Run(() => 
            {
                try
                {
                    string directoryPathFish = @"C:\Users\Дамир\Documents\Project\в разработке\ChatBot_Sharky\bin\Debug\net6.0-windows\WarFaceWeaponImg\Fish";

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
                    }

                    string directoryPathMain = @"C:\Users\Дамир\Documents\Project\в разработке\ChatBot_Sharky\bin\Debug\net6.0-windows\WarFaceWeaponImg\InfantryMovie";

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
                        _mainWeapon.Add(new WarFaceWeapon() { WeaponName = weaponName, WeaponUri = weaponUri });
                    }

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


        public  static List<WarFaceWeapon> GetRandomListWeapon(string selectedWeapon)
        {
            List<WarFaceWeapon> shuffledWeapons = new List<WarFaceWeapon>();

            if (RouletteRandomWeapon.Profile == "main")
            {
                WarFaceWeapon selectedWeaponObject = null;

                bool exist = _mainWeapon.Any(w => w.WeaponName == selectedWeapon);
                if (exist)
                {
                    var weapon = _mainWeapon.FirstOrDefault(w => w.WeaponName == selectedWeapon);
                    selectedWeaponObject = weapon;
                    SettingMainContext.AddSelectedWeapon(selectedWeaponObject);
                    //_mainWeapon.Remove(weapon);
                }


                //создаем рандомно отсортированный список оружия, где ровно 40 пушек

                
                while (shuffledWeapons.Count < 40)
                {

                    if(shuffledWeapons.Count == 35)
                    {
                        if (selectedWeaponObject != null)
                        {
                            shuffledWeapons.Add(selectedWeaponObject); // в списке в итоге только 1 пушка на которой должна остановится рулетка
                            continue;
                        }
                    }

                    int randomIndex = Random.Shared.Next(_mainWeapon.Count);
                    WarFaceWeapon randomWeapon = _mainWeapon[randomIndex];
                    if (!shuffledWeapons.Contains(randomWeapon))
                    {
                        shuffledWeapons.Add(randomWeapon);
                    }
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
                    if (!shuffledWeapons.Contains(randomWeapon))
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

        public static string GetRandomChallange()
        {
            string weapon = "";

            if (Profile == "main")
            {                
                weapon = _mainWeapon[Random.Shared.Next(_mainWeapon.Count)].WeaponName;
            }
            if (Profile == "fish")
            {
                weapon = _fishWeapon[Random.Shared.Next(_fishWeapon.Count)].WeaponName;
            }
            if (Profile == "minecraft")
            {
                weapon = _minecraftSummons[Random.Shared.Next(_minecraftSummons.Count)].WeaponName;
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
