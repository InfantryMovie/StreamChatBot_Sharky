using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ChatBot_Sharky.Model.DonationPlatformFolder
{
    public class DonateAllOnlineSong
    {
        static SemaphoreSlim Semaphore = new SemaphoreSlim(1, 1);
        static List<DonateAllOnlineSong> SongList = new List<DonateAllOnlineSong>();
        public int id { get; set; }
        public string songName { get; set; }
        public string songUrl { get; set; }
        public string songId { get; set; }
        public decimal ammountPayed { get; set; }
        public string author { get; set; }
        public string songStatus { get; set; }
        public long date { get; set; }
        public int rating_plus { get; set; }
        public int rating_minus { get; set; }
        public bool isPromo { get; set; }
        public bool authorized { get; set; }
        public string additionalParams { get; set; }

        public static async Task AddSongToList(DonateAllOnlineSong song)
        {
            await Semaphore.WaitAsync();
            try
            {
                if (song == null)
                    return;

                SongList.Add(song);
            }
            catch (Exception ex)
            {
                Service.SendMessage($"Ошибка: {ex.Message}. В методе DonateAllOnlineSong.AddSongToList");
                Service.AddCrashlog(ex);

            }
            finally { Semaphore.Release(); }
        }

        public static async Task<bool> ChekNewSong(DonateAllOnlineSong song)
        {
            await Semaphore.WaitAsync();
            try
            {
                if (song == null)
                    return await Task.FromResult(false);

                if (SongList.Any(s => s.id == song.id))
                    return await Task.FromResult(false);

                return await Task.FromResult(true);

            }
            catch (Exception ex)
            {
                Service.SendMessage($"Ошибка: {ex.Message}. В методе DonateAllOnlineSong.ChekNewSong");
                Service.AddCrashlog(ex);
                return await Task.FromResult(false);
            }
            finally { Semaphore.Release(); }
        }
    }

    public class DonateAllOnlineAdditionalParams
    {
        public int seconds { get; set; }
        public string? userUniqueToken { get; set; }
        public bool? isPromo { get; set; }
    }
}
