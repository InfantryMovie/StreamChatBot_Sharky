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
    public class WarFaceWeapon
    {
        public string WeaponName { get; set; }
        public Uri WeaponUri { get; set; }
    }
    public class RouletteWeapons
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Path { get; set; }
        public bool IsSelected { get; set; }
        public string Type { get; set; }
        
    }

    public class VRisingSkill
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Type { get; set; } //basic/ultima/space
        public string Path { get; set; }
        public bool IsSelected { get; set; }
    }

    public class RouletteRandomWeapon
    {
        public string SelectedWepon { get; set; }


        public static List<VRisingSkill> RandomVRisingSkills { get; set; } = new List<VRisingSkill> { }; // наш список текущего рандомного билда

        public static List<VRisingSkill> AllVRisingSkills { get; set; } = new List<VRisingSkill> { }; // все скилы
        public static List<VRisingSkill> AvalibleVRisingSkills { get; set; } = new List<VRisingSkill> { }; // доступные скилы которые еще не попадались в рулетке!
        public static bool UltimaSkillSelected { get; set; }
        public static bool SpaceSkillSelected { get; set; }

        public static List<string> _selectedWeapons = new List<string>();
        public static List<WarFaceWeapon> _mainWeapon = new List<WarFaceWeapon>();
        public static List<WarFaceWeapon> _fishWeapon = new List<WarFaceWeapon>();
        public static List<WarFaceWeapon> _minecraftSummons { get; set; } = new List<WarFaceWeapon>();
        public static List<WarFaceWeapon> _vintageStorySummons = new List<WarFaceWeapon>();
        public static List<WarFaceWeapon> _vRisingWeapons = new List<WarFaceWeapon>();
        public static List<WarFaceWeapon> _vRisingSkills { get; set; } = new List<WarFaceWeapon>();
        public static List<WarFaceWeapon> _eldenRingWeapons = new List<WarFaceWeapon>();
        public static List<WarFaceWeapon> _enshraudedWeapons { get; set; }  = new List<WarFaceWeapon>(); 

        public static List<WarFaceWeapon> _warface555 = new List<WarFaceWeapon>();
        public static List<WarFaceWeapon> _warface1110 = new List<WarFaceWeapon>();
        public static List<WarFaceWeapon> _warface1777 = new List<WarFaceWeapon>();
        public static List<WarFaceWeapon> _warface888 = new List<WarFaceWeapon>();
        public static List<WarFaceWeapon> _warface2222 = new List<WarFaceWeapon>();
        public static string Profile { get; set; } = "main"; // main / fish / minecraft / vintagestory  

        public bool IsStart { get; set; }

        public bool IsEnd { get; set; }



        public RouletteRandomWeapon(string selectedWeapon)
        {
            SelectedWepon = selectedWeapon;
            IsStart = false;
            IsEnd = false;
        }

        public static void RemoveWeaponInRouletteList(List<WarFaceWeapon> list, string weaponName)
        {
            var weapon = list.FirstOrDefault(w => w.WeaponName == weaponName);
            if (weapon != null)
            {
                list.Remove(weapon);
            }
        }

        public static void AddSelectedWeaponInRouletteList(List<WarFaceWeapon> list, string weaponName)
        {

            var weapon = SettingMainContext.VRisingWeapons.FirstOrDefault(w => w.WeaponName == weaponName);
            if (weapon != null)
            {
                list.Add(new WarFaceWeapon() { WeaponName = weapon.WeaponName, WeaponUri = weapon.WeaponUri });
            }
        }

        public static void AddSelectedEldenRingWeaponInRouletteList(List<WarFaceWeapon> list, string weaponName)
        {

            var weapon = SettingMainContext.EldenRingWeapons.FirstOrDefault(w => w.WeaponName == weaponName);
            if (weapon != null)
            {
                list.Add(new WarFaceWeapon() { WeaponName = weapon.WeaponName, WeaponUri = weapon.WeaponUri });
            }
        }

        public static void AddSelectedSkillsInRouletteList(List<WarFaceWeapon> list, string weaponName)
        {

            var weapon = SettingMainContext.VRisingSkills.FirstOrDefault(w => w.WeaponName == weaponName);
            if (weapon != null)
            {
                list.Add(new WarFaceWeapon() { WeaponName = weapon.WeaponName, WeaponUri = weapon.WeaponUri });
            }
        }

        public static async Task LoadAllWeapon()
        {
            await Task.Run(async () =>
            {
                try
                {
                    await LoadWarFaceWeaponInLinst("555", _warface555);
                    await LoadWarFaceWeaponInLinst("1110", _warface1110);
                    await LoadWarFaceWeaponInLinst("1777", _warface1777);
                    ///await LoadWarFaceWeaponInLinst("888", _warface888);
                    await LoadWarFaceWeaponInLinst("2222", _warface2222);

                    bool mineListResult = await LoadRouletteList(@"C:\Users\Damir\Documents\Project\в разработке\ChatBot_Sharky\bin\Debug\net6.0-windows\MinecraftSummon", _minecraftSummons);
                    bool enshraudedResult = await LoadRouletteList(@"C:\Users\Damir\Documents\Project\в разработке\ChatBot_Sharky\bin\Debug\net6.0-windows\EnshraudedWeapon", _enshraudedWeapons);
                    bool vintageStoryListResult = await LoadRouletteList(@"C:\Users\Damir\Documents\Project\в разработке\ChatBot_Sharky\bin\Debug\net6.0-windows\VintageStorySummon", _vintageStorySummons);
                    //bool eldenRingWeaponListResul = await LoadRouletteList(@"C:\Users\Damir\Documents\Project\в разработке\ChatBot_Sharky\bin\Debug\net6.0-windows\EldenRingImg", _eldenRingWeapons);
                    //bool vw = await LoadRouletteList(@"C:\Users\Damir\Documents\Project\в разработке\ChatBot_Sharky\bin\Debug\net6.0-windows\VRisingWeapons", _vRisingWeapons);
                    //bool vs = await LoadRouletteList(@"C:\Users\Damir\Documents\Project\в разработке\ChatBot_Sharky\bin\Debug\net6.0-windows\VRisingSkills", _vRisingSkills);
                    await LoadRouletteVrisingWeapons();
                    await LoadRouletteVrisingSkills();
                    await LoadRouletteEldenRingWeapons();
                    Service.SendMessage("Все объекты для рулетки загружены.");
                }
                catch (Exception ex)
                {

                    Service.SendMessage($"Ошибка {ex.Message}\nВ методе RouletteRandomWeapon.LoadAllWeapon");
                    Service.AddCrashlog(ex);
                }



            });
        }

        private static async Task LoadRouletteVrisingSkills()
        {
            var skills = await DbSqlite.LoadRouletteWeapons("vrisingskill");
            if (skills == null || skills.Count == 0) return;

            foreach (var skill in skills)
            {
                if (skill.IsSelected)
                {
                    _vRisingSkills.Add(new WarFaceWeapon() { WeaponName = skill.Name, WeaponUri = new Uri(skill.Path) });
                }
                string type = string.Empty;
                if (skill.Name.Contains("basic_")) type = "basic";
                if (skill.Name.Contains("space_")) type = "space";
                if (skill.Name.Contains("ultima_")) type = "ultima";
                AllVRisingSkills.Add(new VRisingSkill() { Id = skill.Id, Name = skill.Name, Type = type, Path = skill.Path, IsSelected = skill.IsSelected });
                AvalibleVRisingSkills.Add(new VRisingSkill() { Id = skill.Id, Name = skill.Name, Type = type, Path = skill.Path });

                SettingMainContext.AddVRisingSkill(skill);
            }
        }

        private static async Task LoadRouletteVrisingWeapons()
        {
            var weapons = await DbSqlite.LoadRouletteWeapons("vrisingweapon");
            if (weapons == null || weapons.Count == 0) return;

            foreach (var weapon in weapons)
            {
                if (weapon.IsSelected)
                {
                    _vRisingWeapons.Add(new WarFaceWeapon() { WeaponName = weapon.Name, WeaponUri = new Uri(weapon.Path) });
                }

                SettingMainContext.AddVRisingWeapon(weapon);
            }
        }

        

        private static async Task LoadRouletteEldenRingWeapons()
        {
            var weapons = await DbSqlite.LoadRouletteWeapons("eldenringweapon");
            if (weapons == null || weapons.Count == 0) return;

            foreach (var weapon in weapons)
            {
                if (weapon.IsSelected)
                {
                    _eldenRingWeapons.Add(new WarFaceWeapon() { WeaponName = weapon.Name, WeaponUri = new Uri(weapon.Path) });
                }

                SettingMainContext.AddEldenRingWeapon(weapon);
            }
        }

        static async Task<bool> LoadRouletteList(string imgPathFolder, List<WarFaceWeapon> list)
        {
            bool isVrisingWeapon = false;
            bool isVrsingSkill = false;
            bool isEldenRingWeapon = false;

            if (imgPathFolder.Contains("VRisingWeapons")) isVrisingWeapon = true;


            if (imgPathFolder.Contains("VRisingSkills")) isVrsingSkill = true;


            if (imgPathFolder.Contains("EldenRingImg")) isEldenRingWeapon = true;
            


            foreach (string filePath in Directory.GetFiles(imgPathFolder, "*.png"))
            {
                try
                {
                    string summonName;
                    Uri summonUri;
                    using (FileStream fs = new FileStream(filePath, FileMode.Open))
                    using (Bitmap bmp = new Bitmap(fs))
                    {

                        summonName = System.IO.Path.GetFileNameWithoutExtension(filePath);
                        summonUri = new Uri(filePath);

                        /*if (isVrisingWeapon)
                        {
                            //SettingMainContext.AddVRisingWeapon(new RouletteWeapons() { Name = summonName,  Path = summonUri.ToString(),  });
                            await DbSqlite.AddRouletteWeaponAsync(summonName, summonUri, "vrisingweapon");
                        }

                        if (isVrsingSkill)
                        {
                            //SettingMainContext.AddVRisingSkill(new RouletteWeapons() { WeaponName = summonName, WeaponUri = summonUri });
                            await DbSqlite.AddRouletteWeaponAsync(summonName, summonUri, "vrisingskill");
                        }

                        if (isEldenRingWeapon)
                        {
                            //SettingMainContext.AddVRisingSkill(new RouletteWeapons() { WeaponName = summonName, WeaponUri = summonUri });
                            await DbSqlite.AddRouletteWeaponAsync(summonName, summonUri, "eldenringweapon");
                            Service.SendMessage($"[Roulette] {summonName} добавлен.");
                        }*/

                    }
                    list.Add(new WarFaceWeapon() { WeaponName = summonName, WeaponUri = summonUri });
                }
                catch (Exception ex)
                {
                    Service.SendMessage($"Ошибка: {ex.Message} в LoadRouletteList");
                }

            }


            return true;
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
        public static List<WarFaceWeapon> GetRandomListVRisingWeaponOrSkill(string selectedWeapon, int donationAmount)
        {
            List<WarFaceWeapon> shuffledWeapons = new List<WarFaceWeapon>();
            WarFaceWeapon selectedWeaponObject = null;
            switch (donationAmount)
            {
                case 1333:

                    bool exist = _vRisingWeapons.Any(w => w.WeaponName == selectedWeapon);
                    if (exist)
                    {
                        var weapon = _vRisingWeapons.FirstOrDefault(w => w.WeaponName == selectedWeapon);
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

                        int randomIndex = Random.Shared.Next(_vRisingWeapons.Count);
                        WarFaceWeapon randomWeapon = _vRisingWeapons[randomIndex];
                        if (randomWeapon != selectedWeaponObject)
                        {
                            shuffledWeapons.Add(randomWeapon);
                        }
                    }

                    break;

                case 1024:

                    bool exist2 = _vRisingSkills.Any(w => w.WeaponName == selectedWeapon);
                    if (exist2)
                    {
                        var weapon = _vRisingSkills.FirstOrDefault(w => w.WeaponName == selectedWeapon);
                        selectedWeaponObject = weapon;
                        SettingMainContext.AddSelectedWeapon(selectedWeaponObject);
                        
                    }
                    else
                    {
                        Service.SendMessage($"При сборке рулетки {selectedWeapon} не был найден в _vRisingSkills");
                    }


                    //создаем рандомно отсортированный список оружия, где ровно 40 пушек


                    while (shuffledWeapons.Count < 40)
                    {

                        if (shuffledWeapons.Count == 35)
                        {
                            if (selectedWeaponObject != null)
                            {
                                shuffledWeapons.Add(selectedWeaponObject); // в списке в итоге только 1 пушка на которой должна остановится рулетка
                                //Service.SendMessage($"Выбранный скилл: {selectedWeaponObject}");
                                //Service.SendMessage($"Выбранный скилл содержится в списке? {shuffledWeapons.Contains(selectedWeaponObject)}");
                                continue;
                            }
                        }

                        int randomIndex = Random.Shared.Next(_vRisingSkills.Count);
                        WarFaceWeapon randomWeapon = _vRisingSkills[randomIndex];
                        if (randomWeapon != selectedWeaponObject)
                        {
                            shuffledWeapons.Add(randomWeapon);
                        }
                    }

                    break;

                default:
                    break;
            }

                    return shuffledWeapons;
        }

        public static List<WarFaceWeapon> GetRandomListEnshraudedWeapon(string selectedWeapon, int donationAmount)
        {
            List<WarFaceWeapon> shuffledWeapons = new List<WarFaceWeapon>();
            WarFaceWeapon selectedWeaponObject = null;
            switch (donationAmount)
            {
                case 1333:

                    bool exist = _enshraudedWeapons.Any(w => w.WeaponName == selectedWeapon);
                    if (exist)
                    {
                        var weapon = _enshraudedWeapons.FirstOrDefault(w => w.WeaponName == selectedWeapon);
                        selectedWeaponObject = weapon;
                        SettingMainContext.AddSelectedWeapon(selectedWeaponObject);
                    }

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

                        int randomIndex = Random.Shared.Next(_enshraudedWeapons.Count);
                        WarFaceWeapon randomWeapon = _enshraudedWeapons[randomIndex];
                        if (randomWeapon != selectedWeaponObject)
                        {
                            shuffledWeapons.Add(randomWeapon);
                        }
                    }

                    break;

                

                default:
                    break;
            }

            return shuffledWeapons;
        }

        public static List<WarFaceWeapon> GetRandomListEldenRingWeapon(string selectedWeapon, int donationAmount)
        {
            List<WarFaceWeapon> shuffledWeapons = new List<WarFaceWeapon>();
            WarFaceWeapon selectedWeaponObject = null;
            switch (donationAmount)
            {
                case 1024:

                    bool exist = _eldenRingWeapons.Any(w => w.WeaponName == selectedWeapon);
                    if (exist)
                    {
                        var weapon = _eldenRingWeapons.FirstOrDefault(w => w.WeaponName == selectedWeapon);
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

                        int randomIndex = Random.Shared.Next(_eldenRingWeapons.Count);
                        WarFaceWeapon randomWeapon = _eldenRingWeapons[randomIndex];
                        if (randomWeapon != selectedWeaponObject)
                        {
                            shuffledWeapons.Add(randomWeapon);
                        }
                    }

                    break;

                default:
                    break;
            }

            return shuffledWeapons;
        }
        public static List<WarFaceWeapon> GetRandomListWeapon(string selectedWeapon, int donationAmount)
        {
            List<WarFaceWeapon> shuffledWeapons = new List<WarFaceWeapon>();

            try
            {
                if (RouletteRandomWeapon.Profile == "main")
                {
                    WarFaceWeapon selectedWeaponObject = null;


                    switch (donationAmount)
                    {
                        case 555:

                            bool exist = _warface555.Any(w => w.WeaponName == selectedWeapon);
                            if (exist)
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

                        /*case 1499:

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

                            break;*/

                        case 1110:

                            bool exist555 = _warface1110.Any(w => w.WeaponName == selectedWeapon);
                            if (exist555)
                            {
                                var weapon = _warface1110.FirstOrDefault(w => w.WeaponName == selectedWeapon);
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

                                int randomIndex = Random.Shared.Next(_warface1110.Count);
                                WarFaceWeapon randomWeapon = _warface1110[randomIndex];
                                if (randomWeapon != selectedWeaponObject)
                                {
                                    shuffledWeapons.Add(randomWeapon);
                                }
                            }

                            break;

                        /*case 2555:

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

                            break;*/

                        case 1777:

                            bool exist777 = _warface1777.Any(w => w.WeaponName == selectedWeapon);
                            if (exist777)
                            {
                                var weapon = _warface1777.FirstOrDefault(w => w.WeaponName == selectedWeapon);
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

                                int randomIndex = Random.Shared.Next(_warface1777.Count);
                                WarFaceWeapon randomWeapon = _warface1777[randomIndex];
                                if (randomWeapon != selectedWeaponObject)
                                {
                                    shuffledWeapons.Add(randomWeapon);
                                }
                            }

                            break;

                        /*case 3555:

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

                            break;*/

                        /*case 888:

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

                            break;*/

                        case 2222:

                            bool exist1111 = _warface2222.Any(w => w.WeaponName == selectedWeapon);
                            if (exist1111)
                            {
                                var weapon = _warface2222.FirstOrDefault(w => w.WeaponName == selectedWeapon);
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

                                int randomIndex = Random.Shared.Next(_warface2222.Count);
                                WarFaceWeapon randomWeapon = _warface2222[randomIndex];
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
                if (RouletteRandomWeapon.Profile == "vrisingweapon")
                {

                    switch (donationAmount)
                    {
                        case 888:
                            WarFaceWeapon selectedSummonObject = null;

                            bool exist = _vRisingWeapons.Any(w => w.WeaponName == selectedWeapon);
                            if (exist)
                            {
                                var summon = _vRisingWeapons.FirstOrDefault(w => w.WeaponName == selectedWeapon);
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

                                int randomIndex = Random.Shared.Next(_vRisingWeapons.Count);
                                var randomSummon = _vRisingWeapons[randomIndex];
                                if (randomSummon != selectedSummonObject)
                                {
                                    shuffledWeapons.Add(randomSummon);
                                }
                            }
                            break;

                        case 1024:
                            WarFaceWeapon selectedSummonObject2 = null;

                            bool exist2 = _vRisingSkills.Any(w => w.WeaponName == selectedWeapon);
                            if (exist2)
                            {
                                var summon = _vRisingSkills.FirstOrDefault(w => w.WeaponName == selectedWeapon);
                                selectedSummonObject2 = summon;
                                SettingMainContext.AddSelectedWeapon(selectedSummonObject2);
                            }


                            //создаем рандомно отсортированный список оружия, где ровно 40 пушек


                            while (shuffledWeapons.Count < 40)
                            {
                                if (shuffledWeapons.Count == 35)
                                {
                                    if (selectedSummonObject2 != null)
                                    {
                                        shuffledWeapons.Add(selectedSummonObject2); // в списке в итоге только 1 Объект на которой должна остановится рулетка
                                        continue;
                                    }
                                }

                                int randomIndex = Random.Shared.Next(_vRisingSkills.Count);
                                var randomSummon = _vRisingSkills[randomIndex];
                                if (randomSummon != selectedSummonObject2)
                                {
                                    shuffledWeapons.Add(randomSummon);
                                }
                            }
                            break;

                        default:
                            break;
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

        public static WarFaceWeapon GetRandomVRisingSkill(int donationAmount)
        {
            WarFaceWeapon weapon = null;

            try
            {
                if (Profile == "vrisingweapon")
                {
                    //скилы не должны повторяться, ульта может быть только 1, выдаваться последней в списке
                    switch (donationAmount)
                    {
                        case 1333:

                            weapon = _vRisingWeapons[Random.Shared.Next(_vRisingWeapons.Count)];

                            break;

                        case 1024:
                            if (RandomVRisingSkills.Count == 4) RandomVRisingSkills.Clear();

                            while (RandomVRisingSkills.Count < 4)
                            {
                                var s = AllVRisingSkills[Random.Shared.Next(AllVRisingSkills.Count)];
                                if (!s.IsSelected) continue;

                                if (!RandomVRisingSkills.Any(rs => rs.Name == s.Name))
                                {
                                    //первый пробел, потом 2 обычный и 4й ульта!

                                    if(RandomVRisingSkills.Count == 0)
                                    {
                                        if (s.Type != "space") continue;

                                        if (s.Type == "space") SpaceSkillSelected = true;

                                        RandomVRisingSkills.Add(s);
                                        weapon = new WarFaceWeapon() { WeaponName = s.Name, WeaponUri = new Uri(s.Path) };

                                        var needDelSkil = AvalibleVRisingSkills.FirstOrDefault(d => d.Name == s.Name);
                                        if (needDelSkil != null) AvalibleVRisingSkills.Remove(needDelSkil);

                                        break;

                                    }

                                    if(RandomVRisingSkills.Count == 1  || RandomVRisingSkills.Count == 2)
                                    {
                                        if (s.Type != "basic") continue;

                                        RandomVRisingSkills.Add(s);
                                        weapon = new WarFaceWeapon() { WeaponName = s.Name, WeaponUri = new Uri(s.Path) };

                                        var needDelSkil = AvalibleVRisingSkills.FirstOrDefault(d => d.Name == s.Name);
                                        if (needDelSkil != null) AvalibleVRisingSkills.Remove(needDelSkil);

                                        break;
                                    }

                                    if (RandomVRisingSkills.Count == 3)
                                    {
                                        if (s.Type != "ultima") continue;
                                        if (s.Type == "ultima") UltimaSkillSelected = true;

                                        RandomVRisingSkills.Add(s);
                                        weapon = new WarFaceWeapon() { WeaponName = s.Name, WeaponUri = new Uri(s.Path) };

                                        var needDelSkil = AvalibleVRisingSkills.FirstOrDefault(d => d.Name == s.Name);
                                        if (needDelSkil != null) AvalibleVRisingSkills.Remove(needDelSkil);

                                        break;
                                    }
                                    break;
                                }


                            }
                            break;

                        default: break;
                    }
                }


            }
            catch (Exception ex)
            {

                Service.SendMessage($"Ошибка {ex.Message} в RouletteRandomWeapon.GetRandomVRisingSkill");
                Service.AddCrashlog(ex);
            }


            return weapon;


        }

        public static WarFaceWeapon GetRandomEldenRingWeapon(int donationAmount)
        {
            WarFaceWeapon weapon = null;

            try
            {
                if (Profile == "eldenring")
                {
                    switch (donationAmount)
                    {

                        case 1024:
                            weapon = _eldenRingWeapons[Random.Shared.Next(_eldenRingWeapons.Count)];
                            break;

                        default: break;
                    }
                }


            }
            catch (Exception ex)
            {

                Service.SendMessage($"Ошибка {ex.Message} в RouletteRandomWeapon.GetRandomVRisingSkill");
                Service.AddCrashlog(ex);
            }


            return weapon;


        }

        public static WarFaceWeapon GetRandomEnshraudedWeapon(int donationAmount)
        {
            WarFaceWeapon weapon = null;

            try
            {
                if (Profile == "enshrauded")
                {
                    switch (donationAmount)
                    {

                        case 1333:
                            weapon = _enshraudedWeapons[Random.Shared.Next(_enshraudedWeapons.Count)];
                            break;

                        default: break;
                    }
                }


            }
            catch (Exception ex)
            {

                Service.SendMessage($"Ошибка {ex.Message} в RouletteRandomWeapon.GetRandomEnshraudedWeapon");
                Service.AddCrashlog(ex);
            }


            return weapon;


        }

        public static WarFaceWeapon GetRandomChallange(int donationAmount, int rollRate)
        {
            WarFaceWeapon weapon = null;

            try
            {
                if (Profile == "main")
                {
                    switch (donationAmount)
                    {
                        case 555:

                            weapon = _warface555[Random.Shared.Next(_warface555.Count)];
                            break;

                        /*case 1499:

                            weapon = _warface333[Random.Shared.Next(_warface333.Count)];
                            break;*/

                        /*case 2555:

                            weapon = _warface555[Random.Shared.Next(_warface333.Count)];
                            break;*/

                        case 1110:

                            weapon = _warface1110[Random.Shared.Next(_warface1110.Count)];
                            break;

                        case 1777:

                            weapon = _warface1777[Random.Shared.Next(_warface1777.Count)];
                            break;

                        /*case 3555:

                            weapon = _warface777[Random.Shared.Next(_warface777.Count)];
                            break;*/

                        /*case 888:

                            weapon = _warface888[Random.Shared.Next(_warface888.Count)];
                            break;*/

                        case 2222:

                            weapon = _warface2222[Random.Shared.Next(_warface2222.Count)];
                            break;


                        default:
                            break;
                    }

                }
                if (Profile == "vrisingweapon")
                {
                    switch (donationAmount)
                    {
                        case 555:
                            weapon = _vRisingWeapons[Random.Shared.Next(_vRisingWeapons.Count)];
                            break;

                        case 1024:
                            weapon = _vRisingSkills[Random.Shared.Next(_vRisingSkills.Count)];
                            break;

                        default: break;
                    }
                }

                if (Profile == "fish")
                {
                    weapon = _fishWeapon[Random.Shared.Next(_fishWeapon.Count)];
                }
                if (Profile == "minecraft")
                {
                    if (rollRate == 1)
                    {
                        weapon = _minecraftSummons[Random.Shared.Next(_minecraftSummons.Count)];
                    }
                    else if (rollRate == 5) 
                    {
                        weapon = _minecraftSummons[Random.Shared.Next(_minecraftSummons.Count)];
                    }
                    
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




}
