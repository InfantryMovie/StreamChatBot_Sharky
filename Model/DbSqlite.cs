using ChatBot_Sharky.Model.ChallengeFolder;
using ChatBot_Sharky.Model.CommandsFolder;
using ChatBot_Sharky.Model.DonationPlatformFolder;
using ChatBot_Sharky.Model.FundRaisingFolder;
using ChatBot_Sharky.Model.StreamPlatformFolder;
using ChatBot_Sharky.Model.UserFolder;
using ChatBot_Sharky.ViewModel;
using Microsoft.Data.Sqlite;
using Microsoft.VisualBasic.ApplicationServices;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Documents;
using System.Windows.Forms;
using System.Xml.Linq;
using WebSocketSharp;
using Xceed.Wpf.Toolkit.Chart;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace ChatBot_Sharky.Model
{
    public static class DbSqlite
    {
        private static string DbName = @"Data Source=C:\Users\Damir\Documents\Project\в разработке\Keys\MainDB.db";
        //private static SqliteConnection sqliteConnection = new SqliteConnection();
        private static SemaphoreSlim Semaphore = new SemaphoreSlim(1, 1);

        /*public static async Task OpenSqlConnectionAsync()
        {
            try
            {
                SQLitePCL.Batteries.Init();
                var connection = new SqliteConnection(DbName);
                await connection.OpenAsync();
                sqliteConnection = connection;
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе DbSqlite.CreateSqlConnectionAsync");
            }
        }*/

        public static async Task LoadAllTeammatesAsync()
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            int count = 0;
            try
            {
                SqliteCommand commandCount = new SqliteCommand();
                commandCount.Connection = sqliteConnection;
                commandCount.CommandText = $"SELECT count(*) FROM WarFaceTeammate";
                commandCount.Transaction = transaction;
                count = Convert.ToInt32(await commandCount.ExecuteScalarAsync());

                if (count == 0)
                {
                    return;
                }

                
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
            }
            transaction.Commit();

           
            using var transaction2 = sqliteConnection.BeginTransaction();
            try
            {
                SqliteCommand command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = $"SELECT * FROM WarFaceTeammate";
                command.Transaction = transaction2;
                SqliteDataReader reader = await command.ExecuteReaderAsync();
                while (reader.Read())
                {
                    try
                    {
                        var isVip = await VipUser.ChekContainsUser((string)reader.GetValue(3));
                        var user = await UserFolder.User.GetUserAsync((string)reader.GetValue(3));

                        if (user == null)
                            return;

                        string vipStatus = "Basic";
                        if (isVip)
                        {
                            vipStatus = "Vip";
                        }

                        await WarFaceUserTeammate.AddTeammateInDbAsync(user, (string)reader.GetValue(2), (string)reader.GetValue(4), (int)reader.GetInt32(5));



                    }
                    catch (Exception ex)
                    {
                        Service.SendMessage($"ошибка {ex.Message} в методе LoadAllUsers при попытке добавить пользователя из базы данных в список Users");
                        Service.AddCrashlog(ex);
                    }
                }
            }
            catch (Exception)
            {
                await transaction2.RollbackAsync();

            }
        }

        public static async Task EditUserNameAsync(string userId, string userName)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                SqliteCommand command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = $"UPDATE Users SET UserName = @UserName WHERE UserId LIKE @UserId";
                command.Parameters.AddWithValue("@UserName", userName);
                command.Parameters.AddWithValue("@UserId", userId);
                command.Transaction = transaction;
                await command.ExecuteNonQueryAsync();
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе DbSqlite.EditUserName");
            }
        }

        public static async Task EditUserScoreAndDonationCountInChatAsync(string userName, int score, int donationCount)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                SqliteCommand command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = $"UPDATE Users SET UserScore ='{score}', UserDonationCount ='{donationCount}'  WHERE UserName LIKE '{userName}'";
                command.Transaction = transaction;
                await command.ExecuteNonQueryAsync();
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе DbSqlite.EditUserScoreAndDonationCountInChatAsync");
            }
        }

        

        

        public static async Task EditUserScoreAsync(string userId, int score)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                SqliteCommand command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = $"UPDATE Users SET UserScore = @UserScore WHERE UserId = @UserId";
                command.Parameters.AddWithValue("@UserScore", score);
                command.Parameters.AddWithValue("@UserId", userId);
                command.Transaction = transaction;
                await command.ExecuteNonQueryAsync();

                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе DbSqlite.EditUserScoreAsync");
            }
        }

        public static async Task EditUserDonationsCountAsync(int amount, string userName)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                SqliteCommand command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = $"UPDATE Users SET UserDonationCount ='{amount}' WHERE UserName LIKE '{userName}'";
                command.Transaction = transaction;
                await command.ExecuteNonQueryAsync();

                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();

                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе DbSqlite.EditUserDonationsCountAsync");
            }
        }

        public static async Task EditUserStatMessageCountAndScoreAsync(string userId, int messageCount, int score)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                SqliteCommand command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = $"UPDATE Users SET MessageCount ='{messageCount}', UserScore ='{score}' WHERE UserId LIKE '{userId}'";
                command.Transaction = transaction;
                await command.ExecuteNonQueryAsync();
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе DbSqlite.EditUserStatMessageCountAndScoreAsync");
            }
        }

        public static async Task MainFundRaisingUpdateAsync(MainFundRaising fundRaising)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                SqliteCommand command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = $"UPDATE MainFundRaising SET  Name = @Name, TargetAmount = @TargetAmount, CurrentAmount = @CurrentAmount, IsClosed" +
                    $" = @IsClosed, Type = @Type, IsDonationEnabled = @IsDonationEnabled WHERE Id = @Id";
                command.Parameters.AddWithValue("@Id", fundRaising.Id);
                if (fundRaising.Name == null)
                {
                    command.Parameters.AddWithValue("@Name", DBNull.Value);
                }
                else
                {
                    command.Parameters.AddWithValue("@Name", fundRaising.Name);
                }
                command.Parameters.AddWithValue("@TargetAmount", fundRaising.TargetAmount);
                command.Parameters.AddWithValue("@CurrentAmount", fundRaising.CurrentAmount);
                command.Parameters.AddWithValue("@IsClosed", fundRaising.IsClosed.ToString());
                command.Parameters.AddWithValue("@Type", fundRaising.Type);
                command.Parameters.AddWithValue("@IsDonationEnabled", fundRaising.IsDonationEnabled.ToString());
                command.Transaction = transaction;
                await command.ExecuteNonQueryAsync();
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе DbSqlite.MainFundRaisingUpdateAsync");
            }
        }

        public static async Task LoadRepeatMessages()
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            SqliteCommand commandCount = new SqliteCommand();
            commandCount.Connection = sqliteConnection;
            commandCount.CommandText = $"SELECT count(*) FROM RepeatMessages";
            int count = Convert.ToInt32(await commandCount.ExecuteScalarAsync());

            if (count == 0)
            {
                return;
            }

            SqliteCommand command = new SqliteCommand();
            command.Connection = sqliteConnection;
            command.CommandText = $"SELECT * FROM RepeatMessages";
            SqliteDataReader reader = await command.ExecuteReaderAsync();
            while (reader.Read())
            {
                try
                {
                    RepeatMessage repeatMessage = new RepeatMessage();
                    repeatMessage.Id = reader.GetInt32(0);
                    repeatMessage.Message = reader.GetString(1);
                    repeatMessage.Delay = reader.GetInt32(2);
                    repeatMessage.MessageCount = 0;
                    bool isRun = false;
                    if (reader.GetString(3) == "False") { isRun = false; }
                    else isRun = true;

                    RepeatMessage.AddToRepeatMessagesInDb(repeatMessage);

                }
                catch (Exception ex)
                {
                    Service.SendMessage($"ошибка {ex.Message} в методе DbSqlite.LoadRepeatMessages");
                    Service.AddCrashlog(ex);
                }
            }
        }
        public static async Task EditRepeatMessage(int id, string message, int delay, bool isRun, int messageCount)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                SqliteCommand command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = $"UPDATE RepeatMessages SET Message = @Message, Delay = @Delay, IsRun = @IsRun, MessageCount = @MessageCount WHERE Id = @Id";
                command.Parameters.AddWithValue("@Id", id);
                command.Parameters.AddWithValue("@Message", message);
                command.Parameters.AddWithValue("@Delay", delay);
                command.Parameters.AddWithValue("@IsRun", isRun.ToString());
                command.Parameters.AddWithValue("@MessageCount", messageCount);
                command.Transaction = transaction;
                command.ExecuteNonQuery();
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.SendMessage($"ошибка {ex.Message} в методе DbSqlite.EditRepeatMessage");
                Service.AddCrashlog(ex);
            }
        }
        public static async Task AddRepeatMessage(int id, string message, int delay, bool isRun, int messageCount)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                SqliteCommand command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = "INSERT INTO RepeatMessages (Id, Message, Delay, IsRun, MessageCount) VALUES" +
                " (@Id, @Message, @Delay, @IsRun, @MessageCount)";
                command.Parameters.AddWithValue("@Id", id);
                command.Parameters.AddWithValue("@Message", message);
                command.Parameters.AddWithValue("@Delay", delay);
                command.Parameters.AddWithValue("@IsRun", isRun.ToString());
                command.Parameters.AddWithValue("@MessageCount", messageCount);
                command.Transaction = transaction;
                command.ExecuteNonQuery();
                await transaction.CommitAsync();

                Service.SendMessage($"Sqlite: добавлено новое повторяющиеся сообщение \"{message}\"");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.SendMessage($"ошибка {ex.Message} в методе DbSqlite.AddRepeatMessage");
                Service.AddCrashlog(ex);
            }

        }

        public static async Task FundRaisingToRandomChallengeUpdateAsync(FundRaisingToRandomChallenge fundRaising)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                SqliteCommand command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = "UPDATE FundRaisingToRandomCHallenge SET Name = @Name, TargetAmount = @TargetAmount, CurrentAmount = @CurrentAmount, IsClosed" +
                    " = @IsClosed, Type = @Type, IsDonationEnabled = @IsDonationEnabled WHERE Id = @Id";
                command.Parameters.AddWithValue("@Id", fundRaising.Id);
                if (fundRaising.Name == null)
                {
                    command.Parameters.AddWithValue("@Name", DBNull.Value);
                }
                else
                {
                    command.Parameters.AddWithValue("@Name", fundRaising.Name);
                }
                command.Parameters.AddWithValue("@TargetAmount", fundRaising.TargetAmount);
                command.Parameters.AddWithValue("@CurrentAmount", fundRaising.CurrentAmount);
                command.Parameters.AddWithValue("@IsClosed", fundRaising.IsClosed.ToString());
                command.Parameters.AddWithValue("@Type", fundRaising.Type);
                command.Parameters.AddWithValue("@IsDonationEnabled", fundRaising.IsDonationEnabled.ToString());
                command.Transaction = transaction;
                await command.ExecuteNonQueryAsync();
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе DbSqlite.MainFundRaisingUpdateAsync");
            }
        }

        public static async Task LoadMainFundRaisingAsync()
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                SqliteCommand commandCount = new SqliteCommand();
                commandCount.Connection = sqliteConnection;
                commandCount.CommandText = $"SELECT count(*) FROM MainFundRaising";
                commandCount.Transaction = transaction;
                int count = Convert.ToInt32(await commandCount.ExecuteScalarAsync());

                if (count == 0)
                {
                    return;
                }

                SqliteCommand command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = $"SELECT * FROM MainFundRaising WHERE IsClosed = 'False'";
                command.Transaction = transaction;
                SqliteDataReader reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    MainFundRaising fundRaising = new MainFundRaising();
                    fundRaising.Id = reader.GetInt32(0);
                    if (!reader.IsDBNull(1))
                    {
                        fundRaising.Name = reader.GetString(1);
                    }

                    fundRaising.TargetAmount = reader.GetInt32(2);
                    fundRaising.CurrentAmount = reader.GetInt32(3);
                    if(reader.GetString(4) == "False")
                    {
                        fundRaising.IsClosed = false;
                    }
                    else
                    {
                        fundRaising.IsClosed = true;
                    }
                    fundRaising.Type = reader.GetString(5);

                    if(reader.GetString(6) == "False")
                    {
                        fundRaising.IsDonationEnabled = false;
                    }
                    else
                    {
                        fundRaising.IsDonationEnabled = true;
                    }

                    await fundRaising.AddFundRaising(fundRaising);
                }
                await reader.CloseAsync();
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе DbSqlite.LoadMainFundRaisingAsync");
            }
        }

        public static async Task LoadFundRaisingToRandomChallengeAsync()
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                SqliteCommand commandCount = new SqliteCommand();
                commandCount.Connection = sqliteConnection;
                commandCount.CommandText = $"SELECT count(*) FROM FundRaisingToRandomCHallenge";
                commandCount.Transaction = transaction;
                int count = Convert.ToInt32(await commandCount.ExecuteScalarAsync());

                if (count == 0)
                {
                    return;
                }

                SqliteCommand command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = $"SELECT * FROM FundRaisingToRandomCHallenge WHERE IsClosed = 'False'";
                command.Transaction = transaction;
                SqliteDataReader reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    FundRaisingToRandomChallenge fundRaising = new FundRaisingToRandomChallenge();
                    fundRaising.Id = reader.GetInt32(0);
                    if (!reader.IsDBNull(1))
                    {
                        fundRaising.Name = reader.GetString(1);
                    }

                    fundRaising.TargetAmount = reader.GetInt32(2);
                    fundRaising.CurrentAmount = reader.GetInt32(3);
                    if (reader.GetString(4) == "False")
                    {
                        fundRaising.IsClosed = false;
                    }
                    else
                    {
                        fundRaising.IsClosed = true;
                    }
                    fundRaising.Type = reader.GetString(5);

                    if (reader.GetString(6) == "False")
                    {
                        fundRaising.IsDonationEnabled = false;
                    }
                    else
                    {
                        fundRaising.IsDonationEnabled = true;
                    }

                    await fundRaising.AddFundRaising(fundRaising);
                }
                await reader.CloseAsync();
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе DbSqlite.LoadFundRaisingToRandomChallengeAsync");
            }
        }
        public static async Task DeleteMainFundRaisingAsync(MainFundRaising mainFundRaising)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                SqliteCommand command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = "UPDATE MainFundRaising SET IsClosed = @IsClosed, IsDonationEnabled = @IsDonationEnabled  WHERE Id = @Id";
                command.Parameters.AddWithValue("@Id", mainFundRaising.Id);
                command.Parameters.AddWithValue("@IsClosed", mainFundRaising.IsClosed.ToString());
                command.Parameters.AddWithValue("@IsDonationEnabled", mainFundRaising.IsDonationEnabled.ToString());
                command.Transaction = transaction;
                await command.ExecuteNonQueryAsync();
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {

                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе DbSqlite.DeleteMainFundRaisingAsync");
            }
        }

        public static async Task DeleteFundRaisingToRandomChallengeAsync(FundRaisingToRandomChallenge fundRaising)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                SqliteCommand command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = "UPDATE FundRaisingToRandomCHallenge SET IsClosed = @IsClosed, IsDonationEnabled = @IsDonationEnabled WHERE Id = @Id";
                command.Parameters.AddWithValue("@Id", fundRaising.Id);
                command.Parameters.AddWithValue("@IsClosed", fundRaising.IsClosed.ToString());
                command.Parameters.AddWithValue("@IsDonationEnabled", fundRaising.IsDonationEnabled.ToString());
                command.Transaction = transaction;
                await command.ExecuteNonQueryAsync();
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {

                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе DbSqlite.DeleteMainFundRaisingAsync");
            }
        }
        public static async Task MainFundRaisingAddAsync(MainFundRaising fundRaising)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                SqliteCommand command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = "INSERT INTO MainFundRaising (Id, Name, TargetAmount, CurrentAmount, IsClosed, Type, IsDonationEnabled) VALUES" +
                " (@Id, @Name, @TargetAmount, @CurrentAmount, @IsClosed, @Type, @IsDonationEnabled)";
                command.Parameters.AddWithValue("@Id", fundRaising.Id);
                if (fundRaising.Name == null)
                {
                    command.Parameters.AddWithValue("@Name", DBNull.Value);
                }
                else
                {
                    command.Parameters.AddWithValue("@Name", fundRaising.Name);
                }
                command.Parameters.AddWithValue("@TargetAmount", fundRaising.TargetAmount);
                command.Parameters.AddWithValue("@CurrentAmount", fundRaising.CurrentAmount);
                command.Parameters.AddWithValue("@IsClosed", fundRaising.IsClosed.ToString());
                command.Parameters.AddWithValue("@Type", fundRaising.Type);
                command.Parameters.AddWithValue("@IsDonationEnabled", fundRaising.IsDonationEnabled.ToString());
                command.Transaction = transaction;
                await command.ExecuteNonQueryAsync();
                await transaction.CommitAsync();

                string name = fundRaising.Name == null ? "Сбор без названия" : fundRaising.Name;
                Service.SendMessage($"Sqlite: Сбор {name} добавлен");
            }
            catch (Exception ex)
            {

                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе DbSqlite.MainFundRaisingAdd");
            }
        }

        public static async Task FundRaisingToRandomChallengeAddAsync(FundRaisingToRandomChallenge fundRaising)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                SqliteCommand command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = "INSERT INTO FundRaisingToRandomCHallenge (Id, Name, TargetAmount, CurrentAmount, IsClosed, Type, IsDonationEnabled) VALUES" +
                " (@Id, @Name, @TargetAmount, @CurrentAmount, @IsClosed, @Type, @IsDonationEnabled)";
                command.Parameters.AddWithValue("@Id", fundRaising.Id);
                if (fundRaising.Name == null)
                {
                    command.Parameters.AddWithValue("@Name", DBNull.Value);
                }
                else
                {
                    command.Parameters.AddWithValue("@Name", fundRaising.Name);
                }
                command.Parameters.AddWithValue("@TargetAmount", fundRaising.TargetAmount);
                command.Parameters.AddWithValue("@CurrentAmount", fundRaising.CurrentAmount);
                command.Parameters.AddWithValue("@IsClosed", fundRaising.IsClosed.ToString());
                command.Parameters.AddWithValue("@Type", fundRaising.Type);
                command.Parameters.AddWithValue("@IsDonationEnabled", fundRaising.IsDonationEnabled.ToString());
                command.Transaction = transaction;
                await command.ExecuteNonQueryAsync();
                await transaction.CommitAsync();

                string name = fundRaising.Name == null ? "Сбор без названия" : fundRaising.Name;
                Service.SendMessage($"Sqlite: Сбор {name} добавлен");
            }
            catch (Exception ex)
            {

                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе DbSqlite.FundRaisingToRandomChallengeAddAsync");
            }
        }

        public static async Task SqlAddTeammateAsync(string userId, string userName, string userNick, string userAvatar, int countOfRecords)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                SqliteCommand command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = "INSERT INTO WarFaceTeammate (UserName, UserId, UserNick, UserAvatar, CountOfRecords) VALUES" +
                " (@UserName, @UserId, @UserNick, @UserAvatar, @CountOfRecords)";
                command.Parameters.AddWithValue("@UserName", userName);
                command.Parameters.AddWithValue("@UserId", userId);
                command.Parameters.AddWithValue("@UserNick", userNick);
                command.Parameters.AddWithValue("@UserAvatar", userAvatar);
                command.Parameters.AddWithValue("@CountOfRecords", countOfRecords);
                command.Transaction = transaction;
                await command.ExecuteNonQueryAsync();
                await transaction.CommitAsync();

                Service.SendMessage($"Sqlite: Добавлен новый Teammate {userName}");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе DbSqlite.SqlAddTeammateAsync");
            }
        }

        public static async Task AddChallangeAsync(int id, string message, string name)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                SqliteCommand command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = "INSERT INTO SoloChallenge (IdChallenge, CreaterName, Description, IsEnd) VALUES" +
                " (@IdChallenge, @CreaterName, @Description, @IsEnd)";
                command.Parameters.AddWithValue("@IdChallenge", id);
                command.Parameters.AddWithValue("@CreaterName", name);
                command.Parameters.AddWithValue("@Description", message);
                command.Parameters.AddWithValue("@IsEnd", "false");
                command.Transaction = transaction;
                await command.ExecuteNonQueryAsync();
                await transaction.CommitAsync();
                Service.SendMessage($"Sqlite: Добавлен новый Челлендж {message}");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе DbSqlite.AddChallangeAsync");
            }
        }

        public static async Task SqlDeleteSoloChallengeAsync(int id)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                SqliteCommand command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = "DELETE FROM SoloChallenge WHERE IdChallenge = @IdChallenge";
                command.Parameters.AddWithValue("@IdChallenge", id);
                command.Transaction = transaction;
                await command.ExecuteNonQueryAsync();
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе DbSqlite.SqlDeleteSoloChallengeAsync");
            }
        }

        public static async Task SqlDeleteTeammateAsync(string userId, string userName)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                SqliteCommand command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = "DELETE FROM WarFaceTeammate WHERE UserId = @UserId";
                command.Parameters.AddWithValue("@UserId", userId);
                command.Transaction = transaction;
                await command.ExecuteNonQueryAsync();
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе DbSqlite.SqlDeleteTeammateAsync");
            }
        }

        public static async Task SqlAddVipUserAsync(string vipId, string vipName)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                SqliteCommand command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = "INSERT INTO Vips (VipId, VipName) VALUES" +
                " (@VipId, @VipName)";
                command.Parameters.AddWithValue("@VipId", vipId);
                command.Parameters.AddWithValue("@VipName", vipName);
                command.Transaction = transaction;
                await command.ExecuteNonQueryAsync();
                await transaction.CommitAsync();

                Service.SendMessage($"Sqlite: Добавлен новый Vip {vipName}");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе DbSqlite.SqlAddVipUserAsync");
            }
        }

        public static async Task<bool> SqlCheckVipUserAsync(string vipId)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            bool exists = false;
            try
            {
                SqliteCommand command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = "SELECT COUNT(*) FROM Vips WHERE VipId = @VipId";
                command.Parameters.AddWithValue("@VipId", vipId);
                command.Transaction = transaction;
                int count = Convert.ToInt32(await command.ExecuteScalarAsync());
                await transaction.CommitAsync();

                if (count > 0)
                {
                    exists = true;
                }

                return await Task.FromResult(exists);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе DbSqlite.SqlCheckVipUserAsync");
                return await Task.FromResult(exists);
            }
        }

        public static async Task SqlDeleteVipUserAsync(string vipId, string vipName)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                SqliteCommand command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = "DELETE FROM Vips WHERE VipId = @VipId";
                command.Parameters.AddWithValue("@VipId", vipId);
                command.Transaction = transaction;
                await command.ExecuteNonQueryAsync();
                await transaction.CommitAsync();
                Service.SendMessage($"Пользователь {vipName} лишен статуса VIP");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе DbSqlite.SqlDeleteVipUserAsync");
            }
        }

        public static async Task AddUserMessagesAsync(string userId, string msg, string name)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                SqliteCommand command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = "INSERT INTO UsersMessages (UserId, Messages, UserName) VALUES (@UserId, @Messages, @UserName)";
                command.Parameters.AddWithValue("@UserId", userId);
                command.Parameters.AddWithValue("@Messages", msg);
                command.Parameters.AddWithValue("@UserName", name);
                command.Transaction = transaction;
                await command.ExecuteNonQueryAsync();
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе DbSqlite.AddUserMessagesAsync");
            }
        }



        public static async Task AddUserAsync(UserFolder.User user, string platform)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                SqliteCommand command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = "INSERT INTO Users (UserId, UserName, UserScore, UserKarma, UserBoostySubStatus, UserBoostySubLvl, UserBanStatus, StreamPlatform, MessageCount, UserDonationCount," +
                    "TotalDonateThisStream, LastLogin, PlatformName, PlatformUrl, TotalDonateAllTime, MusicDonateCount, ElexirAllTime, ElexirThisStream, ManaAllTime, ManaThisStream, AlternativeName, DateSub, UserAvatar ) VALUES" +
                    " (@UserId, @UserName, @UserScore, @UserKarma, @UserBoostySubStatus, @UserBoostySubLvl, @UserBanStatus, @StreamPlatform, @MessageCount, @UserDonationCount," +
                  " @TotalDonateThisStream, @LastLogin, @PlatformName, @PlatformUrl, @TotalDonateAllTime, @MusicDonateCount, @ElexirAllTime, @ElexirThisStream, @ManaAllTime, @ManaThisStream, @AlternativeName, @DateSub, @UserAvatar)";
                command.Parameters.AddWithValue("@UserId", user.UserId);
                command.Parameters.AddWithValue("@UserName", user.Name);
                command.Parameters.AddWithValue("@UserScore", user.Score);
                command.Parameters.AddWithValue("@UserKarma", user.Karma);
                command.Parameters.AddWithValue("@UserBoostySubStatus", user.IsSub.ToString());
                command.Parameters.AddWithValue("@UserBoostySubLvl", "0");
                command.Parameters.AddWithValue("@UserBanStatus", user.IsBan.ToString());
                command.Parameters.AddWithValue("@StreamPlatform", platform);
                command.Parameters.AddWithValue("@MessageCount", 1);
                command.Parameters.AddWithValue("@UserDonationCount", 0);
                command.Parameters.AddWithValue("@TotalDonateThisStream", user.TotalDonateThisStream);
                command.Parameters.AddWithValue("@LastLogin", user.LastLogin);
                command.Parameters.AddWithValue("@PlatformName", user.PlatformName);
                command.Parameters.AddWithValue("@PlatformUrl", user.PlatformUrl);
                command.Parameters.AddWithValue("@TotalDonateAllTime", user.TotalDonateAllTime);
                command.Parameters.AddWithValue("@MusicDonateCount", user.MusicDonateCount);
                command.Parameters.AddWithValue("@ElexirAllTime", user.ElexirAllTime);
                command.Parameters.AddWithValue("@ElexirThisStream", user.ElexirThisStream);
                command.Parameters.AddWithValue("@ManaAllTime", user.ManaAllTime);
                command.Parameters.AddWithValue("@ManaThisStream", user.ManaThisStream);
                command.Parameters.AddWithValue("@AlternativeName", "");
                if(user.Avatar == null)
                {
                    command.Parameters.AddWithValue("@UserAvatar", string.Empty);
                }
                else
                {
                    command.Parameters.AddWithValue("@UserAvatar", user.Avatar);
                }
                if (user.DateSub != null)
                {
                    command.Parameters.AddWithValue("@DateSub", user.DateSub);
                }
                else
                {
                    command.Parameters.AddWithValue("@DateSub", "");
                }
                command.Transaction = transaction;
                await command.ExecuteNonQueryAsync();
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе DbSqlite.AddUserAsync");
            }
        }

        public static async Task<int> GetUserScoreAsync(string userId)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            int result = 0;
            try
            {
                SqliteCommand command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = $"SELECT UserScore FROM Users WHERE UserId LIKE '{userId}'";
                command.Transaction = transaction;
                result = Convert.ToInt32(await command.ExecuteScalarAsync());
                await transaction.CommitAsync();
                return await Task.FromResult(result);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе DbSqlite.GetUserScoreAsync");
                return await Task.FromResult(result);
            }
        }

        public static async Task AddPollThisDayTableAsync(string userName, string userId, string userVote)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                var thisDay = DateTime.Now.ToString("dd");
                string newTableName = $"PollThisDay{thisDay}";
                SqliteCommand command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = $"INSERT INTO {newTableName} (Name, Vote, UserId) VALUES ('{userName}', '{userVote}', '{userId}')";
                command.Transaction = transaction;
                await command.ExecuteNonQueryAsync();
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе DbSqlite.AddPollThisDayTableAsync");
            }
        }

        public static async Task ChekPollThisDayTableAsync()
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            var thisDay = DateTime.Now.ToString("dd");
            string newTableName = $"PollThisDay{thisDay}";

            try
            {
                // Проверка наличия таблицы в базе данных

                string checkTableQuery = $"SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name='{newTableName}'";
                SqliteCommand checkTableCommand = new SqliteCommand(checkTableQuery, sqliteConnection);
                checkTableCommand.Transaction = transaction;
                int count = Convert.ToInt32(await checkTableCommand.ExecuteScalarAsync());

                if (count <= 0) // если в момент загрузки приложения, в базе нет таблицы с голосами за игру с текущего дня
                {
                    // Создание таблицы в базе данных
                    string createTableQuery = $"CREATE TABLE {newTableName} (Id INTEGER PRIMARY KEY AUTOINCREMENT, Name TEXT, Vote TEXT, UserId TEXT)";
                    SqliteCommand createTableCommand = new SqliteCommand(createTableQuery, sqliteConnection);
                    createTableCommand.Transaction = transaction;
                    await createTableCommand.ExecuteNonQueryAsync();
                }
                else
                {
                    // если в течении стрима были голоса и мы перезагрузили приложение, то таблица с текущем днем будет
                    // нужно перебрать всех пользователей которые голосовали и проставить соответствующую инфу
                    SqliteCommand loadCommand = new SqliteCommand();
                    loadCommand.Connection = sqliteConnection;
                    loadCommand.CommandText = $"SELECT * FROM {newTableName}";
                    loadCommand.Transaction = transaction;
                    SqliteDataReader reader = await loadCommand.ExecuteReaderAsync();
                    if (reader.HasRows)
                    {
                        while (await reader.ReadAsync())
                        {
                            string userName = reader.GetString(1);
                            string userVote = reader.GetString(2);
                            string userId = reader.GetString(3);

                            //GameVoteCommand.VoteCommandLoaderInDB(userVote, userId, userName);
                        }
                    }
                    await reader.CloseAsync();
                }

                // Поиск и удаление похожих таблиц
                string searchQuery = $"SELECT name FROM sqlite_master WHERE type = 'table' AND name LIKE 'PollThisDay%' AND name != '{newTableName}'";
                SqliteCommand searchCommand = new SqliteCommand(searchQuery, sqliteConnection);
                searchCommand.Transaction = transaction;
                SqliteDataReader readerDelete = await searchCommand.ExecuteReaderAsync();
                if (readerDelete.HasRows)
                {
                    while (await readerDelete.ReadAsync())
                    {
                        string tableName = readerDelete.GetString(0);
                        string deleteQuery = $"DROP TABLE IF EXISTS {tableName}";
                        SqliteCommand deleteCommand = new SqliteCommand(deleteQuery, sqliteConnection);
                        deleteCommand.Transaction = transaction;
                        await deleteCommand.ExecuteNonQueryAsync();
                    }
                }
                await readerDelete.CloseAsync();
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе DbSqlite.ChekPollThisDayTableAsync");
            }
        }

        public static async Task LoadAllSoloChallengeAsync(string tableName)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                SqliteCommand commandCount = new SqliteCommand();
                commandCount.Connection = sqliteConnection;
                commandCount.CommandText = $"SELECT count(*) FROM {tableName}";
                commandCount.Transaction = transaction;
                int count = Convert.ToInt32(await commandCount.ExecuteScalarAsync());

                if (count == 0)
                {
                    return;
                }

                SqliteCommand command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = $"SELECT * FROM {tableName}";
                command.Transaction = transaction;
                SqliteDataReader reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    string isEndString = reader.GetString(3);
                    bool isEnd = false;
                    if (isEndString == "true")
                    {
                        isEnd = true;
                    }
                    if (isEndString == "false")
                    {
                        isEnd = false;
                    }

                    var streamMessage = await StreamMessage.GetStreamMessage(reader.GetString(1), reader.GetString(2));
                    if (streamMessage == null)
                        continue;

                    int id = await SoloChallenge.GetChallengeCount() + 1;
                    await SoloChallenge.Add(id, streamMessage.DisplayName, streamMessage.MessageText);
                }
                await reader.CloseAsync();
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе DbSqlite.LoadAllSoloChallengeAsync");
            }
        }

        public static async Task LoadAllVipUserAsync(string tableName)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                SqliteCommand commandCount = new SqliteCommand();
                commandCount.Connection = sqliteConnection;
                commandCount.CommandText = $"SELECT count(*) FROM {tableName}";
                commandCount.Transaction = transaction;
                int count = Convert.ToInt32(await commandCount.ExecuteScalarAsync());

                if (count > 0)
                {
                    SqliteCommand command = new SqliteCommand();
                    command.Connection = sqliteConnection;
                    command.CommandText = $"SELECT * FROM {tableName}";
                    command.Transaction = transaction;
                    SqliteDataReader reader = await command.ExecuteReaderAsync();
                    while (await reader.ReadAsync())
                    {
                        VipUser user = new VipUser((string)reader.GetValue(2), (string)reader.GetValue(1));
                        if (user != null)
                        {
                            await VipUser.AddUserInDbList(user);
                        }
                    }
                    await reader.CloseAsync();
                    await transaction.CommitAsync();
                   
                }

            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе DbSqlite.LoadAllVipuserAsync");
            }
        }

        public static async Task LoadAllTeammatesAsync(string tableName)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                SqliteCommand commandCount = new SqliteCommand();
                commandCount.Connection = sqliteConnection;
                commandCount.CommandText = $"SELECT count(*) FROM {tableName}";
                commandCount.Transaction = transaction;
                int count = Convert.ToInt32(await commandCount.ExecuteScalarAsync());

                if (count == 0)
                {
                    return;
                }

                SqliteCommand command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = $"SELECT * FROM {tableName}";
                command.Transaction = transaction;
                SqliteDataReader reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    bool isVip = await VipUser.ChekContainsUser((string)reader.GetValue(3));
                    string vipStatus = "Basic";
                    if (isVip)
                    {
                        vipStatus = "Vip";
                    }

                    var user = await UserFolder.User.GetUserAsync((string)reader.GetValue(3));
                    if (user == null)
                        return;

                    await WarFaceUserTeammate.AddTeammateInDbAsync(user, (string)reader.GetValue(2), (string)reader.GetValue(4), (int)reader.GetInt32(5));
                }
                await reader.CloseAsync();
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе DbSqlite.LoadAllTeammatesAsync");
            }
        }

        public static async Task LoadAllUsersMessagesAsync()
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                SqliteCommand commandCount = new SqliteCommand();
                commandCount.Connection = sqliteConnection;
                commandCount.CommandText = $"SELECT count(*) FROM UsersMessages";
                commandCount.Transaction = transaction;
                int count = Convert.ToInt32(await commandCount.ExecuteScalarAsync());

                if (count > 0)
                {
                    SqliteCommand command = new SqliteCommand();
                    command.Connection = sqliteConnection;
                    command.CommandText = $"SELECT * FROM UsersMessages ORDER BY Id DESC";

                    command.Transaction = transaction;
                    SqliteDataReader reader = await command.ExecuteReaderAsync();
                    while (await reader.ReadAsync())
                    {

                        await UserFolder.User.AddLoadAllMessageAsync((string)reader.GetValue(1), (string)reader.GetValue(3));
                        
                    }

                    Service.SendMessage($"Сообщения пользователей загружены.");
                }

                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе DbSqlite.LoadAllUsersMessagesAsync");
            }
        }

        public static async Task LoadAllUsersAsync(string tableName)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                SqliteCommand commandCount = new SqliteCommand();
                commandCount.Connection = sqliteConnection;
                commandCount.CommandText = $"SELECT count(*) FROM {tableName}";
                commandCount.Transaction = transaction;
                int count = Convert.ToInt32(await commandCount.ExecuteScalarAsync());

                if (count > 0)
                {
                    SqliteCommand command = new SqliteCommand();
                    command.Connection = sqliteConnection;
                    command.CommandText = $"SELECT * FROM {tableName}";
                    command.Transaction = transaction;
                    SqliteDataReader reader = await command.ExecuteReaderAsync();
                    while (await reader.ReadAsync())
                    {
                        var platformName = string.Empty;
                        string youtubeUrl = "https://i.ibb.co/mXmDXQN/youtube.png";
                        string vkUrl = "https://i.ibb.co/tYRGr8j/vklogo.png";
                        string trovoUrl = "https://i.ibb.co/QHhcPm2/trovologo.png";

                        platformName = reader.IsDBNull(10) ? string.Empty : reader.GetFieldValue<string>(10);

                        var user = new UserFolder.User()
                        {
                            Id = (int)(long)reader.GetValue(0),
                            UserId = (string)reader.GetValue(1),
                            Name = (string)reader.GetValue(2),
                            Score = (int)(long)reader.GetValue(4),
                            Karma = (int)(long)reader.GetValue(5),
                            IsOnline = false,
                            TotalDonateThisStream = 0, // временно убрал, пока не реализован StreamStat, чтобы можно было отследить что это тот самый стрим  reader.IsDBNull(11) ? default(int) : reader.GetFieldValue<int>(11),
                            LastLogin = reader.IsDBNull(12) ? string.Empty : reader.GetFieldValue<string>(12),
                            PlatformName = reader.IsDBNull(10) ? string.Empty : reader.GetFieldValue<string>(10),
                            PlatformUrl = reader.IsDBNull(14) ? string.Empty : reader.GetFieldValue<string>(14),
                            TotalDonateAllTime = reader.IsDBNull(15) ? default(int) : reader.GetFieldValue<int>(15),
                            MusicDonateCount = reader.IsDBNull(16) ? default(int) : reader.GetFieldValue<int>(16),
                            ElexirAllTime = reader.IsDBNull(17) ? default(int) : reader.GetFieldValue<int>(17),
                            ElexirThisStream = 0, // временно убрал, пока не реализован StreamStat, чтобы можно было отследить что это тот самый стримreader.IsDBNull(18) ? default(int) : reader.GetFieldValue<int>(18),
                            ManaAllTime = reader.IsDBNull(19) ? default(int) : reader.GetFieldValue<int>(19),
                            ManaThisStream = 0, // временно убрал, пока не реализован StreamStat, чтобы можно было отследить что это тот самый стримreader.IsDBNull(20) ? default(int) : reader.GetFieldValue<int>(20),
                            AlternativeName = reader.IsDBNull(21) ? string.Empty : reader.GetFieldValue<string>(21),
                            DateSub = reader.IsDBNull(22) ? string.Empty : reader.GetFieldValue<string>(22),
                            LinkedAccountsId = reader.IsDBNull(23) ? string.Empty : reader.GetFieldValue<string>(23),
                            Avatar = reader.IsDBNull(24) ? string.Empty : reader.GetFieldValue<string>(24),
                            Gender = reader.IsDBNull(25) ? string.Empty : reader.GetFieldValue<string>(25),
                            AdditionalInformation = reader.IsDBNull(26) ? string.Empty : reader.GetFieldValue<string>(26)
                        };

                        if(platformName == "VkPlayLive")
                        {
                            user.PlatformUrl = vkUrl;
                        }
                        if (platformName == "trovo")
                        {
                            user.PlatformUrl = trovoUrl;
                        }
                        if (platformName == "youtube")
                        {
                            user.PlatformUrl = youtubeUrl;
                        }


                        await user.AddUserListInDb(user, (string)reader.GetValue(10));
                    }
                    
                }

                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе DbSqlite.LoadAllUsersAsync");
            }
        }

        public static async Task LoadAllDonationThisMounthAsync()
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                SqliteCommand commandCount = new SqliteCommand();
                commandCount.Connection = sqliteConnection;
                commandCount.CommandText = $"SELECT count(*) FROM Donation";
                commandCount.Transaction = transaction;
                int count = Convert.ToInt32(await commandCount.ExecuteScalarAsync());

                if (count > 0)
                {
                    var currentMonthYear = DateTime.Now.ToString("MM.yyyy");
                    SqliteCommand command = new SqliteCommand();
                    command.Connection = sqliteConnection;
                    //command.CommandText = "SELECT * FROM Donation ORDER BY Date DESC LIMIT 20"; 
                    //command.CommandText = "SELECT * FROM Donation ORDER BY substr(Date, 7, 4) || '-' || substr(Date, 4, 2) || '-' || substr(Date, 1, 2) || ' ' || substr(Date, 12) DESC LIMIT 50;;";
                    command.CommandText = $@"
                        SELECT * FROM Donation 
                        WHERE substr(Date, 4, 2) || '.' || substr(Date, 7, 4) = '{currentMonthYear}' 
                        ORDER BY substr(Date, 7, 4) || '-' || substr(Date, 4, 2) || '-' || substr(Date, 1, 2) || ' ' || substr(Date, 12) DESC";
                    command.Transaction = transaction;
                    SqliteDataReader reader = await command.ExecuteReaderAsync();
                    List<StreamSupport> streamSupport = new List<StreamSupport>();
                    while (await reader.ReadAsync())
                    {
                        try
                        {
                            
                            var support = new StreamSupport();
                            support.Id = reader.IsDBNull(1) ? string.Empty : reader.GetFieldValue<string>(1);
                            support.Type = reader.IsDBNull(8) ? string.Empty : reader.GetFieldValue<string>(8);
                            support.Message = reader.IsDBNull(5) ? string.Empty : reader.GetFieldValue<string>(5);
                            support.Amount = (double)reader.GetDouble(2);
                            support.Currency = reader.IsDBNull(4) ? string.Empty : reader.GetFieldValue<string>(4);
                            support.Create_At = DateTime.Parse(reader.IsDBNull(7) ? string.Empty : reader.GetFieldValue<string>(7));
                            support.Name = reader.IsDBNull(6) ? string.Empty : reader.GetFieldValue<string>(6).Trim();
                            support.Amount_in_user_currency = Convert.ToDouble(reader.GetValue(3), CultureInfo.InvariantCulture);
                            support.PlatformName = reader.IsDBNull(9) ? string.Empty : reader.GetFieldValue<string>(9);
                            streamSupport.Add(support);

                        }
                        catch (Exception ex)
                        {

                            Service.AddCrashlog(ex);
                        }
                        
                    }

                    streamSupport.Reverse();
                    foreach (var support in streamSupport)
                    {
                        await StreamSupport.CheckNewSupportAsync(support, "db", support.PlatformName);
                    }

                    
                }

                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе DbSqlite.LoadAllDonationAsync");
            }
        }

        public static async Task LoadAllDonationAsync()
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                SqliteCommand commandCount = new SqliteCommand();
                commandCount.Connection = sqliteConnection;
                commandCount.CommandText = $"SELECT count(*) FROM Donation";
                commandCount.Transaction = transaction;
                int count = Convert.ToInt32(await commandCount.ExecuteScalarAsync());

                if (count > 0)
                {
                   
                    SqliteCommand command = new SqliteCommand();
                    command.Connection = sqliteConnection;
                    
                    command.CommandText = $@"
                        SELECT * FROM Donation WHERE Type = 'donation'";
                    command.Transaction = transaction;
                    SqliteDataReader reader = await command.ExecuteReaderAsync();
                    List<StreamSupport> streamSupport = new List<StreamSupport>();
                    while (await reader.ReadAsync())
                    {
                        try
                        {

                            var support = new StreamSupport();
                            support.Id = reader.IsDBNull(1) ? string.Empty : reader.GetFieldValue<string>(1);
                            support.Type = reader.IsDBNull(8) ? string.Empty : reader.GetFieldValue<string>(8);
                            support.Message = reader.IsDBNull(5) ? string.Empty : reader.GetFieldValue<string>(5);
                            support.Amount = (double)reader.GetDouble(2);
                            support.Currency = reader.IsDBNull(4) ? string.Empty : reader.GetFieldValue<string>(4);
                            support.Create_At = DateTime.Parse(reader.IsDBNull(7) ? string.Empty : reader.GetFieldValue<string>(7));
                            support.Name = reader.IsDBNull(6) ? string.Empty : reader.GetFieldValue<string>(6).Trim();
                            support.Amount_in_user_currency = Convert.ToDouble(reader.GetValue(3), CultureInfo.InvariantCulture);
                            support.PlatformName = reader.IsDBNull(9) ? string.Empty : reader.GetFieldValue<string>(9);
                            streamSupport.Add(support);

                        }
                        catch (Exception ex)
                        {

                            Service.AddCrashlog(ex);
                        }

                    }

                    streamSupport.Reverse();
                    foreach (var support in streamSupport)
                    {
                        await StreamSupport.CheckNewSupportAsync(support, "db", support.PlatformName);
                    }

                    await StreamSupport.UpdateTopStreamersAsync();
                    Service.SendMessage("Донаты за все время загружены");

                }

                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе DbSqlite.LoadAllDonationAsync");
            }
        }



        public async static void DeleteTeammate(WarFaceUserTeammate teammate)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                SqliteCommand command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = "DELETE FROM WarFaceTeammate WHERE UserId = @UserId";
                command.Parameters.AddWithValue("@UserId", teammate.UserId);
                command.Transaction = transaction;
                await command.ExecuteNonQueryAsync();
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе DbSqlite.DeleteTeammate");
            }
        }

        public static async Task EditUserAlternativeNameAsync(string userId, string alternativeName)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                SqliteCommand command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = $"UPDATE Users SET AlternativeName = @AlternativeName  WHERE UserId = @UserId";
                command.Parameters.AddWithValue("@UserId", userId);
                command.Parameters.AddWithValue("@AlternativeName", alternativeName);
                command.Transaction = transaction;
                await command.ExecuteNonQueryAsync();
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе DbSqlite.EditUserAlternativeNameAsync");
            }
        }

        public static async Task EditUserScoreInDonationsAsync(string userId, int score, int totalDonateAllTime, int totalDonateThisStream, int musicDonateCount)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                SqliteCommand command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = $"UPDATE Users SET UserScore = @UserScore, TotalDonateAllTime = @TotalDonateAllTime, TotalDonateThisStream = @TotalDonateThisStream, " +
                    $"MusicDonateCount = @MusicDonateCount WHERE UserId = @UserId";
                command.Parameters.AddWithValue("@UserId", userId);
                command.Parameters.AddWithValue("@TotalDonateAllTime", totalDonateAllTime);
                command.Parameters.AddWithValue("@TotalDonateThisStream", totalDonateThisStream);
                command.Parameters.AddWithValue("@MusicDonateCount", musicDonateCount);
                command.Parameters.AddWithValue("@UserScore", score);
                command.Transaction = transaction;
                await command.ExecuteNonQueryAsync();
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе DbSqlite.EditUserScoreInDonationsAsync");
            }
        }

        
        public static async Task EditUserScoreInDonationsAsync(string userId, int score)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                SqliteCommand command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = $"UPDATE Users SET UserScore = @UserScore WHERE UserId = @UserId";
                command.Parameters.AddWithValue("@UserId", userId);
                command.Parameters.AddWithValue("@UserScore", score);
                command.Transaction = transaction;
                command.ExecuteNonQuery();
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе DbSqlite.EditUserScoreInDonationsAsync");
            }
        }

        public static async Task AddDonationAsync(StreamSupport donation)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                SqliteCommand command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = "INSERT INTO Donation (DonationId, Amount, Amount_in_user_currency, Currency, Message, UserName, Date, Type, PlatformName) VALUES" +
                " (@DonationId, @Amount, @Amount_in_user_currency, @Currency, @Message, @UserName, @Date, @Type, @PlatformName)";
                command.Parameters.AddWithValue("@DonationId", donation.Id);
                command.Parameters.AddWithValue("@Amount", donation.Amount);
                command.Parameters.AddWithValue("@Amount_in_user_currency", donation.Amount_in_user_currency);
                command.Parameters.AddWithValue("@Currency", donation.Currency);
                command.Parameters.AddWithValue("@PlatformName", donation.PlatformName == null ? "Профиль" : donation.PlatformName);
                if (donation.Message != null)
                {
                    command.Parameters.AddWithValue("@Message", donation.Message);
                }
                else
                {
                    command.Parameters.AddWithValue("@Message", "");
                }
                if (donation.Name != null)
                {
                    command.Parameters.AddWithValue("@UserName", donation.Name);
                }
                command.Parameters.AddWithValue("@Date", donation.Create_At.ToString());
                command.Parameters.AddWithValue("@Type", donation.Type);
                command.Transaction = transaction;

                await command.ExecuteNonQueryAsync();
                await transaction.CommitAsync();

            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.SendMessage($"ошибка {ex.Message} в методе DbSqlite.AddDonation");
                JToken jToken = JToken.FromObject(donation);
                Service.AddCrashlog(ex,"DonationAlerts",jToken, "AddDonation");
                Service.AddCrashlog(ex);
            }

        }
        public async static Task MainFundRaisingHistoryAddAsync(StreamSupport donation, BaseFundRaising mainFundRaising)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                SqliteCommand command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = "INSERT INTO MainFundRaisingHistory (FundRaisingId, Type, Amount, Create_At, DonationId, UserName) VALUES (@FundRaisingId, @Type, @Amount, @Create_At, @DonationId, @UserName)";
                command.Parameters.AddWithValue("@FundRaisingId", mainFundRaising.Id);
                command.Parameters.AddWithValue("@Type", donation.Type);
                command.Parameters.AddWithValue("@DonationId", donation.Id);
                command.Parameters.AddWithValue("@Amount", donation.Amount_in_user_currency);
                command.Parameters.AddWithValue("@Create_At", donation.Create_At);
                command.Parameters.AddWithValue("@UserName", donation.Name == null ? "Анноним" : donation.Name);
                command.Transaction = transaction;
                await command.ExecuteNonQueryAsync();
                await transaction.CommitAsync();

            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.SendMessage($"ошибка {ex.Message} в методе DbSqlite.MainFundRaisingHistoryAddAsync");
                Service.AddCrashlog(ex);
            }
        }

        public static async Task DeleteMainFundRaisingHistoryAsync(int fundRaisingId, string donationId)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                SqliteCommand command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = "DELETE FROM MainFundRaisingHistory WHERE FundRaisingId = @FundRaisingId AND DonationId = @DonationId";
                command.Parameters.AddWithValue("@FundRaisingId", fundRaisingId);
                command.Parameters.AddWithValue("@DonationId", donationId);
                command.Transaction = transaction;
                await command.ExecuteNonQueryAsync();
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе DbSqlite.SqlDeleteTeammateAsync");
            }
        }

        public static async Task<ObservableCollection<DonationHistoryViewModel>> GetHistoryDonationListAsync(int fundRaisingId)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            ObservableCollection<DonationHistoryViewModel> list = new ObservableCollection<DonationHistoryViewModel>();
            try
            {
                SqliteCommand commandCount = new SqliteCommand();
                commandCount.Connection = sqliteConnection;
                commandCount.CommandText = $"SELECT count(*) FROM MainFundRaisingHistory";
                commandCount.Transaction = transaction;
                int count = Convert.ToInt32(await commandCount.ExecuteScalarAsync());

                if (count < 0)
                {
                    await transaction.CommitAsync();
                    return null;
                }

                SqliteCommand command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = $"SELECT * FROM MainFundRaisingHistory WHERE FundRaisingId = @FundRaisingId";
                command.Parameters.AddWithValue("@FundRaisingId", fundRaisingId);
                command.Transaction = transaction;
                SqliteDataReader reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    var t = (string)reader.GetString(3);
                    DonationHistoryViewModel donation = new DonationHistoryViewModel();
                    donation.Id = (int)reader.GetInt32(0);
                    donation.FundRaisingId = (int)reader.GetInt32(1);
                    donation.DonationId = (string)reader.GetValue(2);
                    donation.Type = t;
                    donation.Amount = (int)reader.GetInt32(4);
                    donation.Create_At = (string)reader.GetString(5);
                    if(!reader.IsDBNull(6))
                    {
                        donation.UserName = (string)reader.GetValue(6);
                    }
                    else
                    {
                        donation.UserName = "Анноним";
                    }
                    list.Add(donation);

                }
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе DbSqlite.GetHistoryDonationListAsync");
            }

            return list;
        }

        public async static Task AddUserDateSubAsync(UserFolder.User user)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                SqliteCommand command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = $"UPDATE Users SET DateSub = @DateSub  WHERE UserId = @UserId";
                command.Parameters.AddWithValue("@UserId", user.UserId);
                command.Parameters.AddWithValue("@DateSub", user.DateSub);
                command.Transaction = transaction;
                await command.ExecuteNonQueryAsync();
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе DbSqlite.AddUserDateSubAsync");
            }
        }

        public static async Task AddGameRequestAsync(GameRequest gameRequest)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                SqliteCommand command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = "INSERT INTO GameRequest (Id, Request, UserId, UserName, UserAvatar) VALUES (@Id, @Request, @UserId, @UserName, @UserAvatar)";
                command.Parameters.AddWithValue("@Id", gameRequest.Id);
                command.Parameters.AddWithValue("@Request", gameRequest.Request);
                command.Parameters.AddWithValue("@UserId", gameRequest.UserId);
                command.Parameters.AddWithValue("@UserName", gameRequest.UserName);
                command.Parameters.AddWithValue("@UserAvatar", gameRequest.UserAvatar);
                command.Transaction = transaction;
                await command.ExecuteNonQueryAsync();
                await transaction.CommitAsync();

            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.SendMessage($"ошибка {ex.Message} в методе DbSqlite.AddGameRequestAsync");
                Service.AddCrashlog(ex);
            }
        }

        public static async Task DeleteGameRequestAsync(GameRequest gameRequest)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                SqliteCommand command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = "DELETE FROM GameRequest WHERE Id = @Id";
                command.Parameters.AddWithValue("@Id", gameRequest.Id);
                command.Transaction = transaction;
                await command.ExecuteNonQueryAsync();
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе DbSqlite.DeleteGameRequestAsync");
            }
        }

        public static async Task LoadGameRequestsAsync()
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                SqliteCommand commandCount = new SqliteCommand();
                commandCount.Connection = sqliteConnection;
                commandCount.CommandText = $"SELECT count(*) FROM GameRequest";
                commandCount.Transaction = transaction;
                int count = Convert.ToInt32(await commandCount.ExecuteScalarAsync());

                if (count < 0)
                {
                    await transaction.CommitAsync();
                    return;
                }

                SqliteCommand command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = $"SELECT * FROM GameRequest";
                command.Transaction = transaction;
                SqliteDataReader reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    var id = (string)reader.GetString(0);
                    var request = (string)reader.GetString(1);
                    var userId = (string)reader.GetString(2);
                    var userName = (string)reader.GetString(3);
                    var userAvatar = (string)reader.GetString(4);

                    var gameRequest = new GameRequest(id, request, userId, userName, userAvatar, "");

                    await GameRequest.AddGameRequestInDbAsync(gameRequest);

                }
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе DbSqlite.LoadGameRequestsAsync");
            }

        }

        public static async Task EditUserAvatarAsync(string userId, string avatar)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                using var command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = $"UPDATE Users SET UserAvatar = @UserAvatar WHERE UserId = @UserId";
                command.Parameters.AddWithValue("@UserId", userId);
                command.Parameters.AddWithValue("@UserAvatar", avatar);
                command.Transaction = transaction;
                await command.ExecuteNonQueryAsync();
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе DbSqlite.EditUserAvatarAsync");
            }
        }

        public static async Task EditUserLinkedAccountsIdAsync(string userId, string linkedAccountsId)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                using var command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = $"UPDATE Users SET LinkedAccountsId = @LinkedAccountsId WHERE UserId = @UserId";
                command.Parameters.AddWithValue("@UserId", userId);
                command.Parameters.AddWithValue("@LinkedAccountsId", linkedAccountsId);
                command.Transaction = transaction;
                await command.ExecuteNonQueryAsync();
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе DbSqlite.EditUserLinkedAccountsIdAsync");
            }
        }

        public static async Task<UserLinkedAccount?> GetUserLinkedAccountAsync(string linkedAccountsId)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            UserLinkedAccount? userLinkedAccount = null;
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                using var command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = @"SELECT LinkedAccountsId, LinkedUsersId, Score FROM UserLinkedAccounts  WHERE LinkedAccountsId = @LinkedAccountsId";
                command.Parameters.AddWithValue("@LinkedAccountsId", linkedAccountsId);
                command.Transaction = transaction;
                using (var reader = await command.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        var linkedUsersId = reader.GetString(1).Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries).ToList();
                        var score = reader.GetInt32(2);

                        userLinkedAccount = new UserLinkedAccount(linkedAccountsId, score, linkedUsersId);
                    }
                }
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка {ex.Message} в методе DbSqlite.GetUserLinkedAccountAsync");
            }
            return userLinkedAccount;
        }

        
        public static async Task UpdateUserLinkedAccountAsync(UserLinkedAccount user)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                using var command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = "UPDATE UserLinkedAccounts SET LinkedUsersId = @LinkedUsersId, Score = @Score WHERE LinkedAccountsId = @LinkedAccountsId";
                command.Parameters.AddWithValue("@LinkedAccountsId", user.LinkedAccountsId);
                command.Parameters.AddWithValue("@Score", user.Score);
                var linkedUsersId = user.LinkedUsersId == null ? string.Empty : string.Join(",", user.LinkedUsersId);
                command.Parameters.AddWithValue("@LinkedUsersId", linkedUsersId);


                command.Transaction = transaction;
                await command.ExecuteNonQueryAsync();
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка {ex.Message} в методе DbSqlite.UpdateUserLinkedAccountAsync");
            }
        }

        

        public static async Task AddUserLinkedAccountAsync(UserLinkedAccount user)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                using var command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = "INSERT INTO UserLinkedAccounts (LinkedAccountsId, LinkedUsersId, Score) VALUES " +
                    "(@LinkedAccountsId, @LinkedUsersId, @Score)";
                command.Parameters.AddWithValue("@LinkedAccountsId", user.LinkedAccountsId);
                command.Parameters.AddWithValue("@Score", user.Score);
                var linkedUsersId = user.LinkedUsersId == null ? string.Empty : string.Join(",", user.LinkedUsersId);
                command.Parameters.AddWithValue("@LinkedUsersId", linkedUsersId);
                command.Transaction = transaction;
                await command.ExecuteNonQueryAsync();
                await transaction.CommitAsync();

            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.SendMessage($"ошибка {ex.Message} в методе DbSqlite.AddUserLinkedAccountAsync");
                Service.AddCrashlog(ex);
            }
        }

        public static async Task LoadBoostyUserAsync()
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                using var command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = @"SELECT Id, Name, Email, Avatar, Price, Payments, OnTime, SubLvl, LinkedAccountsId, OffTime, NextPayTime FROM BoostyUsers";
                command.Transaction = transaction;

                SqliteDataReader reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    BoostyUser user = new BoostyUser();
                    user.Id = reader.GetInt32(0);
                    user.UserId = user.Id.ToString();
                    user.Name = reader.GetString(1);
                    user.Email = reader.IsDBNull(2) ? null : reader.GetString(2);
                    user.Avatar = reader.IsDBNull(3) ? null : reader.GetString(3);
                    user.Price = reader.GetInt32(4);
                    user.Payments = reader.GetDouble(5);
                    user.OnTime = reader.GetInt64(6);
                    user.SubLvl = BoostyUser.GetSubLevelFromPrice(Convert.ToDouble(user.Price));
                    user.LinkedAccountsId = reader.IsDBNull(8) ? null : reader.GetString(8);
                    user.OffTime = reader.IsDBNull(9) ? null : reader.GetInt64(9);
                    user.NextPayTime = reader.IsDBNull(10) ? null : reader.GetInt64(10);

                    if(user.OffTime != null)
                    {
                        user.OffSubTime = BoostyUser.ConvertUnixTimeSecondsToDateTime((long)user.OffTime);
                    }

                    if(user.NextPayTime != null)
                    {
                        user.NextSubPayTim = BoostyUser.ConvertUnixTimeSecondsToDateTime((long)user.OffTime);
                    }
                    await BoostyUser.LoadBoostyUserInDbAsync(user);

                }

              
                await transaction.CommitAsync();
                Service.SendMessage($"Пользователи Boosty загружены.");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка {ex.Message} в методе DbSqlite.LoadBoostyUserAsync");
            }

        }

        public static async Task AddBoostyUserAsync(BoostyUser user)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                using var command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = "INSERT INTO BoostyUsers (Id, Name, Email, Avatar, Price, Payments, OnTime, SubLvl, LinkedAccountsId, OffTime, NextPayTime) VALUES " +
                    "(@Id, @Name, @Email, @Avatar, @Price, @Payments, @OnTime, @SubLvl, @LinkedAccountsId, @OffTime, @NextPayTime)";
                command.Parameters.AddWithValue("@Id", user.Id);
                command.Parameters.AddWithValue("@Name", user.Name);
                command.Parameters.AddWithValue("@Email", user.Email == null ? string.Empty : user.Email);
                command.Parameters.AddWithValue("@Avatar", user.Avatar == null ? string.Empty : user.Avatar);
                command.Parameters.AddWithValue("@Price", user.Price);
                command.Parameters.AddWithValue("@Payments", user.Payments);
                command.Parameters.AddWithValue("@OnTime", user.OnTime);
                command.Parameters.AddWithValue("@SubLvl", user.SubLvl.ToString());
                command.Parameters.AddWithValue("@LinkedAccountsId", user.LinkedAccountsId == null ? string.Empty : user.LinkedAccountsId);
                command.Parameters.AddWithValue("@OffTime", user.OffTime == null ? 0 : user.OffTime);
                command.Parameters.AddWithValue("@NextPayTime", user.NextPayTime == null ? 0 : user.NextPayTime);
                command.Transaction = transaction;
                await command.ExecuteNonQueryAsync();
                await transaction.CommitAsync();

            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.SendMessage($"ошибка {ex.Message} в методе DbSqlite.AddBoostyUserAsync");
                Service.AddCrashlog(ex);
            }
        }

        public static async Task UpdateBoostyUserAsync(BoostyUser user)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                using var command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = "UPDATE BoostyUsers SET Name = @Name, Email = @Email, Avatar = @Avatar, Price = @Price, " +
                      "Payments = @Payments, OnTime = @OnTime, SubLvl = @SubLvl, LinkedAccountsId = @LinkedAccountsId, OffTime = @OffTime, NextPayTime = @NextPayTime  WHERE Id = @Id";

                command.Parameters.AddWithValue("@Id", user.Id);
                command.Parameters.AddWithValue("@Name", user.Name);
                command.Parameters.AddWithValue("@Email", user.Email == null ? string.Empty : user.Email);
                command.Parameters.AddWithValue("@Avatar", user.Avatar == null ? string.Empty : user.Avatar);
                command.Parameters.AddWithValue("@Price", user.Price);
                command.Parameters.AddWithValue("@Payments", user.Payments);
                command.Parameters.AddWithValue("@OnTime", user.OnTime);
                command.Parameters.AddWithValue("@SubLvl", user.SubLvl.ToString());
                command.Parameters.AddWithValue("@LinkedAccountsId", user.LinkedAccountsId == null ? string.Empty : user.LinkedAccountsId);
                command.Parameters.AddWithValue("@OffTime", user.OffTime == null ? 0 : user.OffTime);
                command.Parameters.AddWithValue("@NextPayTime", user.NextPayTime == null ? 0 : user.NextPayTime);
                command.Transaction = transaction;
                await command.ExecuteNonQueryAsync();
                await transaction.CommitAsync();

            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.SendMessage($"ошибка {ex.Message} в методе DbSqlite.UpdateBoostyUserAsync");
                Service.AddCrashlog(ex);
            }
        }

        public static async Task<BoostyUser> GetBoostyUserAsync(string linkedAccountsId)
        {
            BoostyUser resultUser = null;
            
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                using var command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = @"SELECT Id, Name, Email, Avatar, Price, Payments, OnTime, SubLvl, LinkedAccountsId, OffTime, NextPayTime FROM BoostyUsers WHERE LinkedAccountsId = @LinkedAccountsId";
                command.Parameters.AddWithValue("@LinkedAccountsId", linkedAccountsId);
                command.Transaction = transaction;

                using (var reader = await command.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        BoostyUser user = new BoostyUser();
                        user.Id = reader.GetInt32(0);
                        user.UserId = user.Id.ToString();
                        user.Name = reader.GetString(1);
                        user.Email = reader.IsDBNull(2) ? null : reader.GetString(2);
                        user.Avatar = reader.IsDBNull(3) ? null : reader.GetString(3);
                        user.Price = reader.GetInt32(4);
                        user.Payments = reader.GetInt32(5);
                        user.OnTime = reader.GetInt64(6);
                        user.SubLvl = BoostyUser.GetSubLevelFromPrice(Convert.ToDouble(user.Price));
                        user.LinkedAccountsId = reader.IsDBNull(8) ? null : reader.GetString(8);
                        user.OffTime = reader.IsDBNull(9) ? null : reader.GetInt64(9);
                        user.NextPayTime = reader.IsDBNull(10) ? null : reader.GetInt64(10);

                        if (user.OffTime != null)
                        {
                            user.OffSubTime = BoostyUser.ConvertUnixTimeSecondsToDateTime((long)user.OffTime);
                        }

                        if (user.NextPayTime != null)
                        {
                            user.NextSubPayTim = BoostyUser.ConvertUnixTimeSecondsToDateTime((long)user.OffTime);
                        }
                        resultUser = user;
                    }
                }

                

                await transaction.CommitAsync();
                
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка {ex.Message} в методе DbSqlite.GetBoostyUserAsync");
            }

            return resultUser;

        }


        public static async Task UpdateCheckedYouTubeProfile(string platformName) 
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                // Обновляем IsChecked для выбранного platformName
                using (var command = new SqliteCommand())
                {
                    command.Connection = sqliteConnection;
                    command.CommandText = "UPDATE YouTubeProfile SET IsCheked = 1 WHERE Name = @Name";
                    command.Parameters.AddWithValue("@Name", platformName);
                    command.Transaction = transaction;
                    await command.ExecuteNonQueryAsync();
                }

                // Обновляем IsChecked для всех остальных записей
                using (var command = new SqliteCommand())
                {
                    command.Connection = sqliteConnection;
                    command.CommandText = "UPDATE YouTubeProfile SET IsCheked = 0 WHERE Name != @Name";
                    command.Parameters.AddWithValue("@Name", platformName);
                    command.Transaction = transaction;
                    await command.ExecuteNonQueryAsync();
                }

                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.SendMessage($"Ошибка {ex.Message} в методе DbSqlite.UpdateCheckedYouTubeProfile");
                Service.AddCrashlog(ex);
            }
        }

        public static async Task<string?> GetYouTubeProfileName()
        {
            string profileName = string.Empty;
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                using (var command = new SqliteCommand())
                {
                    command.Connection = sqliteConnection;
                    command.CommandText = "SELECT Name FROM YouTubeProfile WHERE IsCheked = 1 LIMIT 1";
                    command.Transaction = transaction;

                    var result = await command.ExecuteScalarAsync();

                    await transaction.CommitAsync();

                    if (result == null) return string.Empty;

                    profileName = result.ToString();

                }
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.SendMessage($"Ошибка {ex.Message} в методе DbSqlite.GetYouTubeProfileName");
                Service.AddCrashlog(ex);
                
            }

            return profileName;
        }

        public static async Task<string> GetCheckedYouTubeProfileName()
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                using (var command = new SqliteCommand())
                {
                    command.Connection = sqliteConnection;
                    command.CommandText = "SELECT Name FROM YouTubeProfile WHERE IsCheked = 1 LIMIT 1";
                    command.Transaction = transaction;

                    var result = await command.ExecuteScalarAsync();

                    await transaction.CommitAsync(); 

                    if (result != null)
                    {
                        Service.SendMessage($"Загружен YouTube профиль канала {result.ToString()}");

                        string profileName = result.ToString();
                        YouTube.ProfileName = profileName;

                        switch (profileName)
                        {
                            case "Damir Live":
                                BaseCommand.LoadMinecraftCommand();
                                await VintageStoryGroupMonster.LoadAllMonstersAsync();
                                //VintageStoryGroupMonster.GroupMonsterHandlerAsync();

                                break;

                            case "InfantryMovie Damir":
                                BaseCommand.LoadWarFaceCommand();
                                break;

                            case "InfantryMovie Stream":
                                BaseCommand.LoadWarFaceCommand();
                                break;


                            default:
                                break;
                        }



                        return result.ToString();
                    }
                    else
                    {
                        return null; 
                    }
                }
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(); 
                Service.SendMessage($"Ошибка {ex.Message} в методе DbSqlite.GetCheckedYouTubeProfileName");
                Service.AddCrashlog(ex);
                return null; 
            }
        }

        public static async Task UpdateAllBoostyUserLinkedId()
        {
            /* я случайно затер поле LinkedAccountsId для пользователей в таблице BoostyUsers, но при этом данные есть в таблице UserLinkedAccounts
             * данный метод подгружается нужные данные и обновляет таблицу BoostyUsers
             */
            using (var connection = new SqliteConnection(DbName))
            {
                connection.Open();

                var selectCommand = new SqliteCommand("SELECT LinkedAccountsId, LinkedUsersId FROM UserLinkedAccounts", connection);
                using (var reader = selectCommand.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var linkedAccountsId = reader.GetString(0);
                        var linkedUsersId = reader.GetString(1).Split(',');

                        foreach (var userId in linkedUsersId)
                        {
                            int boostyUserId;

                            // Проверяем, является ли userId числом, и он относится к платформе Boosty
                            if (int.TryParse(userId, out boostyUserId))
                            {
                                // Проверяем, существует ли запись в BoostyUsers и нуждается ли она в обновлении
                                var checkCommand = new SqliteCommand("SELECT LinkedAccountsId FROM BoostyUsers WHERE Id = @Id", connection);
                                checkCommand.Parameters.AddWithValue("@Id", boostyUserId);
                                var result = checkCommand.ExecuteScalar();

                                if (result != null && result.ToString() == "")
                                {
                                    // Обновляем LinkedAccountsId для соответствующего BoostyUserId
                                    var updateCommand = new SqliteCommand("UPDATE BoostyUsers SET LinkedAccountsId = @LinkedAccountsId WHERE Id = @Id", connection);
                                    updateCommand.Parameters.AddWithValue("@LinkedAccountsId", linkedAccountsId);
                                    updateCommand.Parameters.AddWithValue("@Id", boostyUserId);
                                    updateCommand.ExecuteNonQuery();
                                }
                            }
                        }
                    }
                }

                connection.Close();

                Service.SendMessage("Обновление таблицы BoostyUsers завершено.");
            }
        }

        public static async Task AddMinecraftCommandAsync(MinecraftCommand newCommand)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                using var command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = "INSERT INTO MinecraftCommand (Name, Amount, DonationCost, CoolDownTime, Negative, Type, CommandCount, GroupCommand, Command) VALUES " +
                    "(@Name, @Amount, @DonationCost, @CoolDownTime, @Negative, @Type, @CommandCount, @GroupCommand, @Command)";
                command.Parameters.AddWithValue("@Name", newCommand.Name);
                command.Parameters.AddWithValue("@Amount", newCommand.Amount);
                command.Parameters.AddWithValue("@DonationCost", newCommand.DonationCost);
                command.Parameters.AddWithValue("@CoolDownTime", newCommand.CoolDownTime);
                command.Parameters.AddWithValue("@Negative", newCommand.Negative ? 1 : 0);
                command.Parameters.AddWithValue("@Type", newCommand.Type);
                command.Parameters.AddWithValue("@CommandCount", newCommand.CommandCount);
                command.Parameters.AddWithValue("@GroupCommand", newCommand.GroupCommand == null ? DBNull.Value : string.Join(",", newCommand.GroupCommand));
                command.Parameters.AddWithValue("@Command", string.IsNullOrEmpty(newCommand.Command) ? DBNull.Value : newCommand.Command);
                command.Transaction = transaction;
                await command.ExecuteNonQueryAsync();
                await transaction.CommitAsync();

            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.SendMessage($"ошибка {ex.Message} в методе DbSqlite.AddMinecraftCommandAsync");
                Service.AddCrashlog(ex);
            }
        }

        public static async Task LoadAllMinecraftCommandAsync()
        {

            string mineAccecedModfilePath = "./MinecraftAccecedMod.json";
            try
            {
                string jsonContent = File.ReadAllText(mineAccecedModfilePath);

                JObject jObject = JObject.Parse(jsonContent);

                string accecedModsValue = (string)jObject["AccecedMods"];

                var mdsName = accecedModsValue.Split(",");

                foreach (var _modName in mdsName)
                {
                    MinecraftCommand.AccecedModForCommand.Add(_modName);
                }

            }
            catch (FileNotFoundException ex)
            {
                Console.WriteLine($"Файл не найден: {ex.Message}");
            }
            catch (JsonReaderException ex)
            {
                Console.WriteLine($"Ошибка парсинга JSON: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Общая ошибка: {ex.Message}");
            }



            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                using var command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = @"SELECT * From MinecraftCommand";
                command.Transaction = transaction;

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (reader.Read())
                    {
                        var comand = reader.IsDBNull(9) ? string.Empty : reader.GetString(9);
                        if (!string.IsNullOrEmpty(comand)) 
                        {
                            if(!comand.Contains("chest") && !comand.Contains("teleport"))
                            {
                                if (!MinecraftCommand.AccecedModForCommand.Any(c => comand.Contains(c))) continue;
                            }
                        }

                        if (comand.Contains("boat")) continue;

                        if (!reader.IsDBNull(8))
                        {
                            ///
                        }

                        MinecraftCommand cd = new MinecraftCommand();
                        cd.Name = reader.GetString(1);
                        cd.Amount = reader.GetInt32(2);
                        cd.DonationCost = reader.GetInt32(3);
                        cd.CoolDownTime = reader.GetInt32(4);
                        cd.Negative = reader.GetInt32(5) == 0 ? false : true;
                        cd.Type = reader.GetString(6);
                        cd.CommandCount = reader.GetInt32(7);
                        cd.GroupCommand = reader.IsDBNull(8) ? null : reader.GetString(8).Split(',');
                        cd.Command = comand;
                        cd.ImgPath = GetMineCommandImgPath(cd.Name.Trim('#'));


                        MinecraftCommand.minecraftCommands.Add(cd);

                    }

                    HashSet<string> uniqueMods = new HashSet<string>();

                    foreach (var cmd in MinecraftCommand.minecraftCommands)
                    {
                        if (!string.IsNullOrEmpty(cmd.Command) && cmd.Command.Contains(":"))
                        {
                            // Используем Split() с ':' и берём вторую часть (после первой части до ':')
                            string[] parts = cmd.Command.Split(':', 2); // Разделяем строку ровно на две части по первому ":"

                            // Берём первое слово из правой части до пробела
                            string modName = parts[0].Split(' ').Last().Trim(); // Получаем последнее слово до двоеточия

                            uniqueMods.Add(modName);
                        }
                    }
                    StringBuilder sb = new StringBuilder();  
                    foreach (var item in uniqueMods)
                    {
                        sb.Append(item + Environment.NewLine);
                    }
                    Service.SendMessage("Minecraft: Список модов в текущих командах: " + sb.ToString());

                }

                await transaction.CommitAsync();

            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка {ex.Message} в методе DbSqlite.LoadAllMinecraftCommand");
            }
        }

        public static async Task UpdateMinecraftCommandImgPathAsync(string name, string imgPath)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();

            try
            {
                using var command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = @"UPDATE MinecraftCommand SET ImgPath = @ImgPath WHERE Name = @Name";
                command.Parameters.AddWithValue("@Name", name);
                command.Parameters.AddWithValue("@ImgPath", imgPath);
                command.Transaction = transaction;
                await command.ExecuteNonQueryAsync();
                await transaction.CommitAsync();

            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка {ex.Message} в методе DbSqlite.UpdateMinecraftCommandAsync");
            }
        }


        public static Uri GetMineCommandImgPath(string commandName)
        {
            Uri result = null;
            try
            {
                var files = Directory.GetFiles(@"C:\Users\Damir\Documents\Project\в разработке\ChatBot_Sharky\bin\Debug\net6.0-windows\MinecraftSummon", $"{commandName}.png");
                if (files == null || files.Length == 0 )
                {
                    //картинки нет
                    var files2 = Directory.GetFiles(@"C:\Users\Damir\Documents\Project\в разработке\ChatBot_Sharky\bin\Debug\net6.0-windows\Logo", $"noimg.png");
                    var file2 = files2[0];
                    using (FileStream fs = new FileStream(file2, FileMode.Open))
                    using (Bitmap bmp = new Bitmap(fs))
                    {

                        result = new Uri(file2);

                    }
                }
                else
                {

                    var file = files[0];
                    string summonName;
                    using (FileStream fs = new FileStream(file, FileMode.Open))
                    using (Bitmap bmp = new Bitmap(fs))
                    {

                        summonName = "#" + System.IO.Path.GetFileNameWithoutExtension(file);
                        result = new Uri(file);

                    }

                }
            }
            catch (Exception ex)
            {
                Service.SendMessage($"Ошибка {ex.Message} в DbSqlite.GetMineCommandImgPath");
              
            }
            

            return result;
            /*foreach (var file in files)
            {
                try
                {
                    string summonName;
                    Uri summonUri;
                    using (FileStream fs = new FileStream(file, FileMode.Open))
                    using (Bitmap bmp = new Bitmap(fs))
                    {

                        summonName = "#" + System.IO.Path.GetFileNameWithoutExtension(file);
                        summonUri = new Uri(file);

                        await UpdateMinecraftCommandAsync(summonName, summonUri.ToString());
                    }

                

                }
                catch (Exception ex)
                {
                    Service.SendMessage($"Ошибка: {ex.Message} в DbSqlite.UpdateAllMineCommandImgPath");
                }

            }*/

        }

        public static async Task UpdateMinecraftCommand(MinecraftCommand updateCommand)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                using var command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = $"UPDATE MinecraftCommand SET Name = @Name, Amount = @Amount, DonationCost = @DonationCost," +
                    $" CoolDownTime = @CoolDownTime, Negative = @Negative, Type =  @Type, CommandCount = @CommandCount, GroupCommand = @GroupCommand, Command = @Command WHERE Name = @Name";
                command.Parameters.AddWithValue("@Name", updateCommand.Name);
                command.Parameters.AddWithValue("@Amount", updateCommand.Amount);
                command.Parameters.AddWithValue("@DonationCost", updateCommand.DonationCost);
                command.Parameters.AddWithValue("@CoolDownTime", updateCommand.CoolDownTime);
                command.Parameters.AddWithValue("@Negative", updateCommand.Negative ? 1 : 0);
                command.Parameters.AddWithValue("@Type", updateCommand.Type);
                command.Parameters.AddWithValue("@CommandCount", updateCommand.CommandCount);

                command.Parameters.AddWithValue("@GroupCommand", updateCommand.GroupCommand == null ? DBNull.Value : string.Join(",", updateCommand.GroupCommand));
                command.Parameters.AddWithValue("@Command", string.IsNullOrEmpty(updateCommand.Command) ? DBNull.Value : updateCommand.Command);
                command.Transaction = transaction;
                await command.ExecuteNonQueryAsync();
                await transaction.CommitAsync();

                Service.SendMessage($"Команда {updateCommand.Name} обновлена.");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.SendMessage($"Ошибка {ex.Message} в методе DbSqlite.UpdateMinecraftCommand");
                Service.AddCrashlog(ex);
            }
        }

        public async static Task EditUserGenderAsync(UserFolder.User user)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                SqliteCommand command = new SqliteCommand();
                command.Connection = sqliteConnection;
                if (string.IsNullOrEmpty(user.LinkedAccountsId))
                {
                    command.CommandText = $"UPDATE Users SET Gender = @Gender WHERE UserId = @UserId";
                    command.Parameters.AddWithValue("@UserId", user.UserId);
                }
                else
                {
                    command.CommandText = $"UPDATE Users SET Gender = @Gender WHERE LinkedAccountsId = @LinkedAccountsId";
                    command.Parameters.AddWithValue("@LinkedAccountsId", user.LinkedAccountsId);
                }
                
                command.Parameters.AddWithValue("@Gender", user.Gender);
                command.Transaction = transaction;
                await command.ExecuteNonQueryAsync();

                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе DbSqlite.EditUserGenderAsync");
            }
        }

        public async static Task EditUserAdditionalInformationAsync(UserFolder.User user)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                SqliteCommand command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = $"UPDATE Users SET AdditionalInformation = @AdditionalInformation WHERE UserId = @UserId";
                command.Parameters.AddWithValue("@AdditionalInformation", user.AdditionalInformation);
                command.Parameters.AddWithValue("@UserId", user.UserId);
                command.Transaction = transaction;
                await command.ExecuteNonQueryAsync();

                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе DbSqlite.EditUserAdditionalInformationAsync");
            }
        }

        public async static Task<bool> ChekDonationFromIdAsnyc(string id)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            int count = 0;
            try
            {
                SqliteCommand command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = $"SELECT count(*) FROM Donation WHERE DonationId = @DonationId";
                command.Parameters.AddWithValue("@DonationId", id);
                command.Transaction = transaction;
                count = Convert.ToInt32(await command.ExecuteScalarAsync());

                if (count == 0)
                {
                    return false;
                }

            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
            }

            transaction.Commit();

            return true;
        }

        internal static async Task LoadAllVintageStoryCommandAsync()
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                using var command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = @"SELECT * From VintageStoryCommand";
                command.Transaction = transaction;

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (reader.Read())
                    {
                        VintageStoryCommand cd = new VintageStoryCommand();
                        cd.Id = reader.GetInt32(0);
                        cd.Name = reader.GetString(1);
                        cd.Amount = reader.GetInt32(2);
                        cd.DonationCost = reader.GetInt32(3);
                        cd.CoolDownTime = reader.GetInt32(4);
                        cd.Negative = reader.GetInt32(5) == 0 ? false : true;
                        cd.Type = reader.GetString(6);
                        cd.CommandCount = reader.GetInt32(7);
                        cd.GroupCommand = reader.IsDBNull(8) ? null : reader.GetString(8).Split(',');
                        cd.Command = reader.IsDBNull(9) ? string.Empty : reader.GetString(9);
                        VintageStoryCommand.VintageStoryCommands.Add(cd);

                    }
                }

                await transaction.CommitAsync();

            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка {ex.Message} в методе DbSqlite.LoadAllVintageStoryCommandAsync");
            }
        }

        internal static async Task UpdateVintageStoryCommand(VintageStoryCommand updateCommand)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                using var command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = $"UPDATE VintageStoryCommand SET Name = @Name, Amount = @Amount, DonationCost = @DonationCost," +
                    $" CoolDownTime = @CoolDownTime, Negative = @Negative, Type =  @Type, CommandCount = @CommandCount, GroupCommand = @GroupCommand, Command = @Command WHERE Id = @Id";
                command.Parameters.AddWithValue("@Name", updateCommand.Name);
                command.Parameters.AddWithValue("@Id", updateCommand.Id);
                command.Parameters.AddWithValue("@Amount", updateCommand.Amount);
                command.Parameters.AddWithValue("@DonationCost", updateCommand.DonationCost);
                command.Parameters.AddWithValue("@CoolDownTime", updateCommand.CoolDownTime);
                command.Parameters.AddWithValue("@Negative", updateCommand.Negative ? 1 : 0);
                command.Parameters.AddWithValue("@Type", updateCommand.Type);
                command.Parameters.AddWithValue("@CommandCount", updateCommand.CommandCount);
                command.Parameters.AddWithValue("@GroupCommand", updateCommand.GroupCommand == null ? DBNull.Value : string.Join(",", updateCommand.GroupCommand));
                command.Parameters.AddWithValue("@Command", string.IsNullOrEmpty(updateCommand.Command) ? DBNull.Value : updateCommand.Command);
                command.Transaction = transaction;
                await command.ExecuteNonQueryAsync();
                await transaction.CommitAsync();

                Service.SendMessage($"Команда {updateCommand.Name} обновлена.");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.SendMessage($"Ошибка {ex.Message} в методе DbSqlite.UpdateVintageStoryCommand");
                Service.AddCrashlog(ex);
            }
        }

        public static async Task AddVintageStoryCommandAsync(VintageStoryCommand newCommand)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                using var command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = "INSERT INTO VintageStoryCommand (Name, Amount, DonationCost, CoolDownTime, Negative, Type, CommandCount, GroupCommand, Command) VALUES " +
                    "(@Name, @Amount, @DonationCost, @CoolDownTime, @Negative, @Type, @CommandCount, @GroupCommand, @Command)";
                command.Parameters.AddWithValue("@Name", newCommand.Name);
                command.Parameters.AddWithValue("@Amount", newCommand.Amount);
                command.Parameters.AddWithValue("@DonationCost", newCommand.DonationCost);
                command.Parameters.AddWithValue("@CoolDownTime", newCommand.CoolDownTime);
                command.Parameters.AddWithValue("@Negative", newCommand.Negative ? 1 : 0);
                command.Parameters.AddWithValue("@Type", newCommand.Type);
                command.Parameters.AddWithValue("@CommandCount", newCommand.CommandCount);
                command.Parameters.AddWithValue("@GroupCommand", newCommand.GroupCommand == null ? DBNull.Value : string.Join(",", newCommand.GroupCommand));
                command.Parameters.AddWithValue("@Command", string.IsNullOrEmpty(newCommand.Command) ? DBNull.Value : newCommand.Command);
                command.Transaction = transaction;
                await command.ExecuteNonQueryAsync();
                await transaction.CommitAsync();

            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.SendMessage($"ошибка {ex.Message} в методе DbSqlite.AddVintageStoryCommandAsync");
                Service.AddCrashlog(ex);
            }
        }

        public static async Task SqlUpdateTeammateAsync(string userId, string userName, string userNick, string userAvatar, int countOfRecords)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                SqliteCommand command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = "UPDATE  WarFaceTeammate SET UserName = @UserName, UserNick = @UserNick, UserAvatar = @UserAvatar, CountOfRecords = @CountOfRecords WHERE UserId = @UserId";
                command.Parameters.AddWithValue("@UserName", userName);
                command.Parameters.AddWithValue("@UserId", userId);
                command.Parameters.AddWithValue("@UserNick", userNick);
                command.Parameters.AddWithValue("@UserAvatar", userAvatar);
                command.Parameters.AddWithValue("@CountOfRecords", countOfRecords);
                command.Transaction = transaction;
                await command.ExecuteNonQueryAsync();
                await transaction.CommitAsync();

                Service.SendMessage($"Sqlite: Обновлены данные тиммейта по варфейс {userName}! Осталось игр {countOfRecords}");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе DbSqlite.SqlUpdateTeammateAsync");
            }
        }

        public static async Task UpdateUserTotalDonateAllTimeAsync(UserFolder.User user)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                SqliteCommand command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = $"UPDATE Users SET TotalDonateAllTime = @TotalDonateAllTime WHERE UserId = @UserId";
                command.Parameters.AddWithValue("@UserId", user.UserId);
                command.Parameters.AddWithValue("@TotalDonateAllTime", user.TotalDonateAllTime);
                command.Transaction = transaction;
                await command.ExecuteNonQueryAsync();
                await transaction.CommitAsync();

                Service.SendMessage($"Обновилось поле TotalDonateAllTime для пользователя {user.Name}, донат за все время: {user.TotalDonateAllTime}");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе DbSqlite.UpdateUserTotalDonateAllTimeAsync");
            }
        }

        public static async Task AddVintageStoryTitles()
        {
            var titles = VintageStoryTitle.GenerateTitles();

            foreach (var title in titles)
            {
                using var sqliteConnection = new SqliteConnection(DbName);
                await sqliteConnection.OpenAsync();
                using var transaction = sqliteConnection.BeginTransaction();

                try
                {
                    SqliteCommand command = new SqliteCommand();
                    command.Connection = sqliteConnection;
                    command.CommandText = @"INSERT INTO VintageStoryTitle (TitleLevel, MonsterName, TitleName, BonusSpawn) 
                                                  VALUES (@TitleLevel, @MonsterName, @TitleName, @BonusSpawn)";
                    command.Parameters.AddWithValue("@TitleLevel", title.TitleLevel);
                    command.Parameters.AddWithValue("@MonsterName", title.MonsterName);
                    command.Parameters.AddWithValue("@TitleName", title.TitleName);
                    command.Parameters.AddWithValue("@BonusSpawn", title.BonusSpawn);
                    command.Transaction = transaction;
                    await command.ExecuteNonQueryAsync();
                    await transaction.CommitAsync();

                    Service.SendMessage($"Титул {title.TitleName} добавлен.");

                }
                catch (Exception ex)
                {

                    await transaction.RollbackAsync();
                    Service.AddCrashlog(ex);
                    Service.SendMessage($"ошибка {ex.Message} в методе DbSqlite.AddVintageStoryTitles");
                }

            }
        }

        public static async Task<List<SpinResult>> GetUserRouletteSpinResult(string userId)
        {
            List<SpinResult> spinResults = new List<SpinResult>();
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                using (var command = new SqliteCommand())
                {
                    command.Connection = sqliteConnection;
                    command.CommandText = "SELECT * FROM SpinResult WHERE UserId = @UserId";
                    command.Parameters.AddWithValue("@UserId", userId);
                    command.Transaction = transaction;

                    SqliteDataReader reader = await command.ExecuteReaderAsync();

                    while (await reader.ReadAsync())
                    {
                        var spinResult = new SpinResult();
                        spinResult.Id = reader.GetInt32(0);
                        spinResult.UserId = reader.GetString(1);
                        spinResult.MonsterName = reader.GetString(2);
                        spinResult.MonsterSpinCount = reader.GetInt32(3);
                        spinResults.Add(spinResult);

                    }

                    Service.SendMessage($"Получена история спинов пользователя");
                    await transaction.CommitAsync();

                }
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.SendMessage($"Ошибка {ex.Message} в методе DbSqlite.GetUserRouletteSpinResult");
                Service.AddCrashlog(ex);

            }

            return spinResults;
        }

        public static async Task UpdateUserIForSpinResult(string oldId, string newId)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();

            try
            {
                SqliteCommand updateCommand = new SqliteCommand(
                    $"UPDATE SpinResult SET UserId = '{newId}' WHERE UserId = '{oldId}'",
                    sqliteConnection,
                    transaction);


                await updateCommand.ExecuteNonQueryAsync();
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка {ex.Message} в методе DbSqlite.UpdateUserIForSpinResult");

            }
        }

        public static async Task AddUserSpinResultAsync(SpinResult result, string userId)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();

            try
            {
                // Проверяем, существует ли запись с таким же UserId и MonsterName
                SqliteCommand checkCommand = new SqliteCommand(
                    "SELECT COUNT(*) FROM SpinResult WHERE UserId = @UserId AND MonsterName = @MonsterName",
                    sqliteConnection,
                    transaction);

                checkCommand.Parameters.AddWithValue("@UserId", result.UserId);
                checkCommand.Parameters.AddWithValue("@MonsterName", result.MonsterName);

                int count = Convert.ToInt32(await checkCommand.ExecuteScalarAsync()); ;

                if (count > 0)
                {
                    // Обновляем существующую запись
                    SqliteCommand updateCommand = new SqliteCommand(
                        "UPDATE SpinResult SET MonsterSpinCount = MonsterSpinCount + 1 WHERE UserId = @UserId AND MonsterName = @MonsterName",
                        sqliteConnection,
                        transaction);

                    updateCommand.Parameters.AddWithValue("@UserId", result.UserId);
                    updateCommand.Parameters.AddWithValue("@MonsterName", result.MonsterName);

                    await updateCommand.ExecuteNonQueryAsync();

                    Service.SendMessage($"Обновлён спин {result.MonsterName} в истории");
                }
                else
                {
                    // Добавляем новую запись
                    SqliteCommand insertCommand = new SqliteCommand(
                        "INSERT INTO SpinResult (UserId, MonsterName, MonsterSpinCount) VALUES (@UserId, @MonsterName, @MonsterSpinCount)",
                        sqliteConnection,
                        transaction);

                    insertCommand.Parameters.AddWithValue("@UserId", result.UserId);
                    insertCommand.Parameters.AddWithValue("@MonsterName", result.MonsterName);
                    insertCommand.Parameters.AddWithValue("@MonsterSpinCount", result.MonsterSpinCount);

                    await insertCommand.ExecuteNonQueryAsync();

                    Service.SendMessage($"Добавлен спин {result.MonsterName} в историю");
                }

                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка {ex.Message} в методе DbSqlite.AddUserSpinResultAsync");
            }
        }

        public static async Task<VintageStoryTitle?> GetVintageStoryTitleAsync(int titleLevel, string weaponName)
        {
            if (titleLevel == 0) titleLevel = 1;
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            VintageStoryTitle vintageStoryTitle = null;
            try
            {
                using (var command = new SqliteCommand())
                {
                    command.Connection = sqliteConnection;
                    command.CommandText = "SELECT * FROM VintageStoryTitle WHERE TitleLevel = @TitleLevel AND MonsterName = @MonsterName";
                    command.Parameters.AddWithValue("@TitleLevel", titleLevel);
                    command.Parameters.AddWithValue("@MonsterName", weaponName);
                    command.Transaction = transaction;

                    SqliteDataReader reader = await command.ExecuteReaderAsync();

                    while (await reader.ReadAsync())
                    {
                        vintageStoryTitle = new VintageStoryTitle();
                        vintageStoryTitle.Id = reader.GetInt32(0);
                        vintageStoryTitle.TitleLevel = reader.GetInt32(1);
                        vintageStoryTitle.MonsterName = reader.GetString(2);
                        vintageStoryTitle.TitleName = reader.GetString(3);
                        vintageStoryTitle.BonusSpawn = reader.GetDouble(4);
                        Service.SendMessage($"Загрузил титул {vintageStoryTitle.TitleName}");
                        return vintageStoryTitle;

                    }

                    await transaction.CommitAsync();
                }
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.SendMessage($"Ошибка {ex.Message} в методе DbSqlite.GetVintageStoryTitleAsync");
                Service.AddCrashlog(ex);
                return null;
            }

            return vintageStoryTitle;
        }

        public static async Task AddVintageStoryGroupMonsterAsync(VintageStoryGroupMonster monsters)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();

            try
            {
                SqliteCommand insertCommand = new SqliteCommand(
                        "INSERT INTO VintageStoryGroupMonster (GroupName, Command, GroupImageUrl, IsOn, DonationCost, LastUse) VALUES (@GroupName, @Command, @GroupImageUrl, @IsOn, @DonationCost, @LastUse)",
                        sqliteConnection,
                        transaction);

                insertCommand.Parameters.AddWithValue("@GroupName", monsters.GroupName);
                insertCommand.Parameters.AddWithValue("@Command", string.Join(",", monsters.Command));
                insertCommand.Parameters.AddWithValue("@GroupImageUrl", monsters.GroupImageUrl);
                insertCommand.Parameters.AddWithValue("@IsOn", monsters.IsOn);
                insertCommand.Parameters.AddWithValue("@DonationCost", monsters.DonationCost);
                insertCommand.Parameters.AddWithValue("@LastUse", monsters.LastUse);

                await insertCommand.ExecuteNonQueryAsync();
                await transaction.CommitAsync();
                Service.SendMessage($"Группа монстров {monsters.GroupName} добавлена.");
            }
            catch (Exception ex)
            {

                Service.SendMessage($"Ошибка {ex.Message} в методе DbSqlite.AddVintageStoryGroupMonsterAsync");
                Service.AddCrashlog(ex);
            }
        }

        public static async Task AddMinecraftGroupMonsterAsync(MinecraftGroupMonster monsters)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();

            try
            {
                SqliteCommand insertCommand = new SqliteCommand(
                        "INSERT INTO MinecraftGroupMonster (GroupName, Command, GroupImageUrl, IsOn, DonationCost, LastUse) VALUES (@GroupName, @Command, @GroupImageUrl, @IsOn, @DonationCost, @LastUse)",
                        sqliteConnection,
                        transaction);

                insertCommand.Parameters.AddWithValue("@GroupName", monsters.GroupName);
                insertCommand.Parameters.AddWithValue("@Command", string.Join(",", monsters.Command));
                insertCommand.Parameters.AddWithValue("@GroupImageUrl", monsters.GroupImageUrl);
                insertCommand.Parameters.AddWithValue("@IsOn", monsters.IsOn);
                insertCommand.Parameters.AddWithValue("@DonationCost", monsters.DonationCost);
                insertCommand.Parameters.AddWithValue("@LastUse", monsters.LastUse);

                await insertCommand.ExecuteNonQueryAsync();
                await transaction.CommitAsync();
                Service.SendMessage($"Группа монстров {monsters.GroupName} добавлена.");
            }
            catch (Exception ex)
            {

                Service.SendMessage($"Ошибка {ex.Message} в методе DbSqlite.AddMinecraftGroupMonsterAsync");
                Service.AddCrashlog(ex);
            }
        }

        public static async Task<List<VintageStoryGroupMonster>> LoadVintageStoryGroupMonsterAsync()
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            List<VintageStoryGroupMonster> monsters = new List<VintageStoryGroupMonster>();
            try
            {
                using (var command = new SqliteCommand())
                {
                    command.Connection = sqliteConnection;
                    command.CommandText = "SELECT * FROM VintageStoryGroupMonster";
                    command.Transaction = transaction;

                    SqliteDataReader reader = await command.ExecuteReaderAsync();

                    while (await reader.ReadAsync())
                    {
                        var monster = new VintageStoryGroupMonster();
                        monster.Id = reader.GetInt32(0);
                        monster.GroupName = reader.GetString(1);
                        monster.Command = reader.GetString(2).Split(',');
                        monster.GroupImageUrl = reader.GetString(3);
                        monster.IsOn = reader.GetInt32(4) > 0 ? true : false;
                        monster.DonationCost = reader.GetInt32(5);
                        monster.LastUse = reader.GetString(6);
                        monsters.Add(monster);
                    }

                    await transaction.CommitAsync();
                }
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.SendMessage($"Ошибка {ex.Message} в методе DbSqlite.LoadVintageStoryGroupMonsterAsync");
                Service.AddCrashlog(ex);
                return null;
            }

            return monsters;
        }

        public static async Task<List<MinecraftGroupMonster>> LoadMinecraftGroupMonsterAsync()
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            List<MinecraftGroupMonster> monsters = new List<MinecraftGroupMonster>();
            try
            {
                using (var command = new SqliteCommand())
                {
                    command.Connection = sqliteConnection;
                    command.CommandText = "SELECT * FROM MinecraftGroupMonster";
                    command.Transaction = transaction;

                    SqliteDataReader reader = await command.ExecuteReaderAsync();

                    while (await reader.ReadAsync())
                    {
                        var monster = new MinecraftGroupMonster();
                        monster.Id = reader.GetInt32(0);
                        monster.GroupName = reader.GetString(1);
                        monster.Command = reader.GetString(2).Split(',');
                        monster.GroupImageUrl = reader.GetString(3);
                        monster.IsOn = reader.GetInt32(4) > 0 ? true : false;
                        monster.DonationCost = reader.GetInt32(5);
                        monster.LastUse = reader.GetString(6);
                        monsters.Add(monster);
                    }

                    await transaction.CommitAsync();
                }
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.SendMessage($"Ошибка {ex.Message} в методе DbSqlite.LoadMinecraftGroupMonsterAsync");
                Service.AddCrashlog(ex);
                return null;
            }

            return monsters;
        }

        public static async Task UpdateVintageStoryGroupMonsterAsync(VintageStoryGroupMonster monsters)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();

            try
            {
                SqliteCommand insertCommand = new SqliteCommand(
                        "UPDATE VintageStoryGroupMonster SET Command=@Command, GroupImageUrl=@GroupImageUrl, IsOn=@IsOn, DonationCost=@DonationCost, LastUse=@LastUse WHERE GroupName = @GroupName",
                        sqliteConnection,
                        transaction);

                insertCommand.Parameters.AddWithValue("@GroupName", monsters.GroupName);
                insertCommand.Parameters.AddWithValue("@Command", string.Join(",", monsters.Command));
                insertCommand.Parameters.AddWithValue("@GroupImageUrl", monsters.GroupImageUrl);
                insertCommand.Parameters.AddWithValue("@IsOn", monsters.IsOn);
                insertCommand.Parameters.AddWithValue("@DonationCost", monsters.DonationCost);
                insertCommand.Parameters.AddWithValue("@LastUse", monsters.LastUse);

                await insertCommand.ExecuteNonQueryAsync();
                await transaction.CommitAsync();
                Service.SendMessage($"Группа монстров {monsters.GroupName} добавлена.");
            }
            catch (Exception ex)
            {
                transaction.Rollback(); // Откатываем транзакцию в случае ошибки
                Service.SendMessage($"Ошибка {ex.Message} в методе DbSqlite.UpdateVintageStoryGroupMonsterAsync");
                Service.AddCrashlog(ex);
            }
        }

        public static async Task UpdateMinecraftGroupMonsterAsync(MinecraftGroupMonster monsters)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();

            try
            {
                SqliteCommand insertCommand = new SqliteCommand(
                        "UPDATE MinecraftGroupMonster SET Command=@Command, GroupImageUrl=@GroupImageUrl, IsOn=@IsOn, DonationCost=@DonationCost, LastUse=@LastUse WHERE GroupName = @GroupName",
                        sqliteConnection,
                        transaction);

                insertCommand.Parameters.AddWithValue("@GroupName", monsters.GroupName);
                insertCommand.Parameters.AddWithValue("@Command", string.Join(",", monsters.Command));
                insertCommand.Parameters.AddWithValue("@GroupImageUrl", monsters.GroupImageUrl);
                insertCommand.Parameters.AddWithValue("@IsOn", monsters.IsOn);
                insertCommand.Parameters.AddWithValue("@DonationCost", monsters.DonationCost);
                insertCommand.Parameters.AddWithValue("@LastUse", monsters.LastUse);

                await insertCommand.ExecuteNonQueryAsync();
                await transaction.CommitAsync();
                Service.SendMessage($"Группа монстров {monsters.GroupName} добавлена.");
            }
            catch (Exception ex)
            {
                transaction.Rollback(); // Откатываем транзакцию в случае ошибки
                Service.SendMessage($"Ошибка {ex.Message} в методе DbSqlite.UpdateMinecraftGroupMonsterAsync");
                Service.AddCrashlog(ex);
            }
        }

        public static async Task DeleteRepeatMessageAsync(int id)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();

            try
            {
                SqliteCommand updateCommand = new SqliteCommand(
                    $"DELETE FROM RepeatMessages WHERE Id = '{id}'",
                    sqliteConnection,
                    transaction);


                await updateCommand.ExecuteNonQueryAsync();
                await transaction.CommitAsync();

                Service.SendMessage("Повторяющеся сообщение удалено.");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка {ex.Message} в методе DbSqlite.DeleteRepeatMessageAsync");

            }
        }

        internal static async Task AddRouletteWeaponAsync(string summonName, Uri summonUri, string type)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();

            try
            {
                SqliteCommand insertCommand = new SqliteCommand(
                        "INSERT INTO RouletteWeapons (Name, Path, IsSelected, Type) VALUES (@Name, @Path, @IsSelected, @Type)",
                        sqliteConnection,
                        transaction);

                insertCommand.Parameters.AddWithValue("@Name", summonName);
                insertCommand.Parameters.AddWithValue("@Path", summonUri.ToString());
                insertCommand.Parameters.AddWithValue("@IsSelected", 0);
                insertCommand.Parameters.AddWithValue("@Type", type);


                await insertCommand.ExecuteNonQueryAsync();
                await transaction.CommitAsync();

            }
            catch (Exception ex)
            {

                Service.SendMessage($"Ошибка {ex.Message} в методе DbSqlite.AddRouletteWeaponAsync");
                Service.AddCrashlog(ex);
            }
        }

        internal static async Task<List<RouletteWeapons>?> LoadRouletteWeapons(string type)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            var weapons = new List<RouletteWeapons>();
            try
            {
                using (var command = new SqliteCommand())
                {
                    command.Connection = sqliteConnection;
                    command.CommandText = $"SELECT * FROM RouletteWeapons WHERE Type = @Type ORDER BY IsSelected DESC";
                    command.Parameters.AddWithValue("@Type", type);
                    command.Transaction = transaction;

                    SqliteDataReader reader = await command.ExecuteReaderAsync();

                    while (await reader.ReadAsync())
                    {
                        var weapon = new RouletteWeapons();
                        weapon.Id = reader.GetInt32(0);
                        weapon.Name = reader.GetString(1);
                        weapon.Path = reader.GetString(2);
                        weapon.IsSelected = reader.GetInt32(3) == 0 ? false : true;
                        weapon.Type = reader.GetString(4);
                        weapons.Add(weapon);
                    }

                    await transaction.CommitAsync();
                }
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.SendMessage($"Ошибка {ex.Message} в методе DbSqlite.LoadVRisingWeaponsAsync");
                Service.AddCrashlog(ex);
                return null;
            }

            return weapons;
        }

        internal static async Task UpdateSelectRouletteWeapon(RouletteWeapons rw)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();

            try
            {
                SqliteCommand insertCommand = new SqliteCommand(
                        "UPDATE RouletteWeapons SET IsSelected=@IsSelected WHERE Id = @Id",
                        sqliteConnection,
                        transaction);

                insertCommand.Parameters.AddWithValue("@IsSelected", rw.IsSelected == true ? 1 : 0);
                insertCommand.Parameters.AddWithValue("@Id", rw.Id);


                await insertCommand.ExecuteNonQueryAsync();
                await transaction.CommitAsync();
                Service.SendMessage($"Объект рулетки {rw.Name} обновлен");
            }
            catch (Exception ex)
            {
                transaction.Rollback(); 
                Service.SendMessage($"Ошибка {ex.Message} в методе DbSqlite.UpdateSelectRouletteWeapon");
                Service.AddCrashlog(ex);
            }
        }

        internal static async Task UpdateMinecraftBuffRateAsync(string hp, string maxhp, string attackSpeed, string armor, string attackPower, string speed)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();

            try
            {
                SqliteCommand insertCommand = new SqliteCommand(
                        "UPDATE MinecraftBuffRate SET Hp=@Hp, MaxHp=@MaxHp, AttackSpeed=@AttackSpeed, Armor=@Armor, AttackPower=@AttackPower, Speed=@Speed",
                        sqliteConnection,
                        transaction);

                insertCommand.Parameters.AddWithValue("@Hp", hp);
                insertCommand.Parameters.AddWithValue("@MaxHp", maxhp);
                insertCommand.Parameters.AddWithValue("@AttackSpeed", attackSpeed);
                insertCommand.Parameters.AddWithValue("@Armor", armor);
                insertCommand.Parameters.AddWithValue("@AttackPower", attackPower);
                insertCommand.Parameters.AddWithValue("@Speed", speed);



                await insertCommand.ExecuteNonQueryAsync();
                await transaction.CommitAsync();
                Service.SendMessage($"Модификаторы бафов обновлены:  \"tough2\" \"{hp},{maxhp},{attackSpeed},{armor},{attackPower},{speed}\" ");
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                Service.SendMessage($"Ошибка {ex.Message} в методе DbSqlite.UpdateMinecraftBuffRateAsync");
                Service.AddCrashlog(ex);
            }
        }
        internal static async Task UpdateMinecraftBuffRateGroupAsync(string hp, string maxhp, string attackSpeed, string armor, string attackPower, string speed)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();

            try
            {
                SqliteCommand insertCommand = new SqliteCommand(
                        "UPDATE MinecraftBuffRateGroup SET Hp=@Hp, MaxHp=@MaxHp, AttackSpeed=@AttackSpeed, Armor=@Armor, AttackPower=@AttackPower, Speed=@Speed",
                        sqliteConnection,
                        transaction);

                insertCommand.Parameters.AddWithValue("@Hp", hp);
                insertCommand.Parameters.AddWithValue("@MaxHp", maxhp);
                insertCommand.Parameters.AddWithValue("@AttackSpeed", attackSpeed);
                insertCommand.Parameters.AddWithValue("@Armor", armor);
                insertCommand.Parameters.AddWithValue("@AttackPower", attackPower);
                insertCommand.Parameters.AddWithValue("@Speed", speed);



                await insertCommand.ExecuteNonQueryAsync();
                await transaction.CommitAsync();
                Service.SendMessage($"Модификаторы бафов наемников обновлены:  \"tough2\" \"{hp},{maxhp},{attackSpeed},{armor},{attackPower},{speed}\" ");
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                Service.SendMessage($"Ошибка {ex.Message} в методе DbSqlite.UpdateMinecraftBuffRateAsync");
                Service.AddCrashlog(ex);
            }
        }
        internal static async Task UpdateMinecraftBuffRateChatAsync(string hp, string maxhp, string attackSpeed, string armor, string attackPower, string speed)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();

            try
            {
                SqliteCommand insertCommand = new SqliteCommand(
                        "UPDATE MinecraftBuffRateChat SET Hp=@Hp, MaxHp=@MaxHp, AttackSpeed=@AttackSpeed, Armor=@Armor, AttackPower=@AttackPower, Speed=@Speed",
                        sqliteConnection,
                        transaction);

                insertCommand.Parameters.AddWithValue("@Hp", hp);
                insertCommand.Parameters.AddWithValue("@MaxHp", maxhp);
                insertCommand.Parameters.AddWithValue("@AttackSpeed", attackSpeed);
                insertCommand.Parameters.AddWithValue("@Armor", armor);
                insertCommand.Parameters.AddWithValue("@AttackPower", attackPower);
                insertCommand.Parameters.AddWithValue("@Speed", speed);



                await insertCommand.ExecuteNonQueryAsync();
                await transaction.CommitAsync();
                Service.SendMessage($"Модификаторы бафов чата обновлены:  \"tough2\" \"{hp},{maxhp},{attackSpeed},{armor},{attackPower},{speed}\" ");
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                Service.SendMessage($"Ошибка {ex.Message} в методе DbSqlite.UpdateMinecraftBuffRateChatAsync");
                Service.AddCrashlog(ex);
            }
        }

        internal static async Task LoadMinecraftBuffRateAsync()
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            var weapons = new List<RouletteWeapons>();
            try
            {
                using (var command = new SqliteCommand())
                {
                    command.Connection = sqliteConnection;
                    command.CommandText = $"SELECT * FROM MinecraftBuffRate";
                    command.Transaction = transaction;

                    SqliteDataReader reader = await command.ExecuteReaderAsync();
                    string hp = string.Empty;
                    string maxhp = string.Empty;
                    string attackSpeed = string.Empty;
                    string armor = string.Empty;
                    string attackPower = string.Empty;
                    string speed = string.Empty;
                    while (await reader.ReadAsync())
                    {

                        hp = reader.GetString(1);
                        maxhp = reader.GetString(2);
                        attackSpeed = reader.GetString(3);
                        armor = reader.GetString(4);
                        attackPower = reader.GetString(5);
                        speed = reader.GetString(6);

                        MinecraftCommand.BuffCommand = $" \"tough2\" \"{hp},{maxhp},{attackSpeed},{armor},{attackPower},{speed}\""; ;

                    }

                    await transaction.CommitAsync();
                }
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.SendMessage($"Ошибка {ex.Message} в методе DbSqlite.LoadMinecraftBuffRateAsync");
                Service.AddCrashlog(ex);

            }
        }

        internal static async Task LoadMinecraftBuffRateGroupAsync()
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            var weapons = new List<RouletteWeapons>();
            try
            {
                using (var command = new SqliteCommand())
                {
                    command.Connection = sqliteConnection;
                    command.CommandText = $"SELECT * FROM MinecraftBuffRateGroup";
                    command.Transaction = transaction;

                    SqliteDataReader reader = await command.ExecuteReaderAsync();
                    string hp = string.Empty;
                    string maxhp = string.Empty;
                    string attackSpeed = string.Empty;
                    string armor = string.Empty;
                    string attackPower = string.Empty;
                    string speed = string.Empty;
                    while (await reader.ReadAsync())
                    {

                        hp = reader.GetString(1);
                        maxhp = reader.GetString(2);
                        attackSpeed = reader.GetString(3);
                        armor = reader.GetString(4);
                        attackPower = reader.GetString(5);
                        speed = reader.GetString(6);

                        MinecraftCommand.BuffCommandGroup = $" \"tough2\" \"{hp},{maxhp},{attackSpeed},{armor},{attackPower},{speed}\""; ;

                    }

                    await transaction.CommitAsync();
                }
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.SendMessage($"Ошибка {ex.Message} в методе DbSqlite.LoadMinecraftBuffRateGroupAsync");
                Service.AddCrashlog(ex);

            }
        }

        internal static async Task LoadMinecraftBuffRateChatAsync()
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            var weapons = new List<RouletteWeapons>();
            try
            {
                using (var command = new SqliteCommand())
                {
                    command.Connection = sqliteConnection;
                    command.CommandText = $"SELECT * FROM MinecraftBuffRateChat";
                    command.Transaction = transaction;

                    SqliteDataReader reader = await command.ExecuteReaderAsync();
                    string hp = string.Empty;
                    string maxhp = string.Empty;
                    string attackSpeed = string.Empty;
                    string armor = string.Empty;
                    string attackPower = string.Empty;
                    string speed = string.Empty;
                    while (await reader.ReadAsync())
                    {

                        hp = reader.GetString(1);
                        maxhp = reader.GetString(2);
                        attackSpeed = reader.GetString(3);
                        armor = reader.GetString(4);
                        attackPower = reader.GetString(5);
                        speed = reader.GetString(6);

                        MinecraftCommand.BuffCommandChat = $" \"tough2\" \"{hp},{maxhp},{attackSpeed},{armor},{attackPower},{speed}\""; ;

                    }

                    await transaction.CommitAsync();
                }
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.SendMessage($"Ошибка {ex.Message} в методе DbSqlite.LoadMinecraftBuffRateChatAsync");
                Service.AddCrashlog(ex);

            }
        }

        public static async Task AddTodoAsync(string channelId, string msg)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();

            try
            {
                SqliteCommand insertCommand = new SqliteCommand(
                        "INSERT INTO Todo (UserId, Todo, IsClosed) VALUES (@UserId, @Todo, @IsClosed)",
                        sqliteConnection,
                        transaction);

                insertCommand.Parameters.AddWithValue("@UserId", channelId);
                insertCommand.Parameters.AddWithValue("@Todo", msg);
                insertCommand.Parameters.AddWithValue("@IsClosed", 0);


                await insertCommand.ExecuteNonQueryAsync();
                await transaction.CommitAsync();

            }
            catch (Exception ex)
            {

                Service.SendMessage($"Ошибка {ex.Message} в методе DbSqlite.AddTodoAsync");
                Service.AddCrashlog(ex);
            }
        }

        public static async Task LoadTodosAsync()
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                using (var command = new SqliteCommand())
                {
                    command.Connection = sqliteConnection;
                    command.CommandText = $"SELECT * FROM Todo WHERE IsClosed = 0 ";
                    command.Transaction = transaction;

                    SqliteDataReader reader = await command.ExecuteReaderAsync();
                    string userId, todo;
                    int isClosed = 0;
                    while (await reader.ReadAsync())
                    {

                        userId = reader.GetString(1);
                        todo = reader.GetString(2);
                        isClosed = reader.GetInt32(3);

                        await SettingMainContext.AddTodoViewModelAsyns(userId, todo, isClosed == 0 ? false : true);

                    }

                    await transaction.CommitAsync();
                }
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.SendMessage($"Ошибка {ex.Message} в методе DbSqlite.LoadTodosAsync");
                Service.AddCrashlog(ex);

            }
        }

        internal static async Task UpdateTodoAsync(TodoViewModel todo)
        {
            using var sqliteConnection = new SqliteConnection(DbName);
            await sqliteConnection.OpenAsync();
            using var transaction = sqliteConnection.BeginTransaction();

            try
            {
                SqliteCommand insertCommand = new SqliteCommand(
                        "UPDATE Todo SET IsClosed=@IsClosed WHERE Todo=@Todo",
                        sqliteConnection,
                        transaction);

                insertCommand.Parameters.AddWithValue("@IsClosed", todo.IsClosed == false ? 0 : 1);
                insertCommand.Parameters.AddWithValue("@Todo", todo.Todo);
                await insertCommand.ExecuteNonQueryAsync();
                await transaction.CommitAsync();
                
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                Service.SendMessage($"Ошибка {ex.Message} в методе DbSqlite.UpdateTodoAsync");
                Service.AddCrashlog(ex);
            }
        }

       
    }
}

