using ChatBot_Sharky.Model.UserFolder;
using Microsoft.Data.Sqlite;
using System;
using System.Data.Common;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Transactions;

namespace ChatBot_Sharky.Model
{
    public static class DbSqlite
    {
        private static string DbName = @"Data Source=C:\Users\Дамир\Documents\Project\в разработке\Keys\MainDB.db";
        private static SqliteConnection sqliteConnection = new SqliteConnection();
        private static SemaphoreSlim Semaphore = new SemaphoreSlim(1, 1);

        public static async Task OpenSqlConnectionAsync()
        {
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                var connection = new SqliteConnection(DbName);
                sqliteConnection = connection;
                await sqliteConnection.OpenAsync();
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе CreateSqlConnectionAsync");
            }
        }

        public static async Task EditUserNameAsync(string userId, string userName)
        {
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                SqliteCommand command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = $"UPDATE Users SET UserName ='{userName}' WHERE UserId LIKE '{userId}'";
                await command.ExecuteNonQueryAsync();
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе EditUserName");
            }

        }

        public static async Task EditUserScoreAndDonationCountInChatAsync(string userName, int score, int donationCount)
        {
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                SqliteCommand command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = $"UPDATE Users SET UserScore ='{score}', UserDonationCount ='{donationCount}'  WHERE UserName LIKE '{userName}'";
                await command.ExecuteNonQueryAsync();
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе EditUserScoreAndDonationCountInChatAsync");
            }
            
        }

        public static async Task EditUserScoreInDonationsAsync(string userName, int score)
        {
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                SqliteCommand command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = $"UPDATE Users SET UserScore ='{score}' WHERE UserName LIKE '{userName}'";
                await command.ExecuteNonQueryAsync();
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе EditUserScoreInDonationsAsync");
            }
            
        }

        public static async Task EditUserScoreAsync(string userId, int score)
        {
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                SqliteCommand command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = $"UPDATE Users SET UserScore ='{score}' WHERE UserId LIKE '{userId}'";
                await command.ExecuteNonQueryAsync();

                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе EditUserScoreAsync");
            }
            
        }

        public static async Task EditUserDonationsCountAsync(int amount, string userName)
        {
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                SqliteCommand command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = $"UPDATE Users SET UserDonationCount ='{amount}' WHERE UserName LIKE '{userName}'";
                await command.ExecuteNonQueryAsync();

                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();

                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе EditUserDonationsCountAsync");
            }
        }

        public static async Task EditUserStatMessageCountAndScoreAsync(string userId, int messageCount, int score)
        {
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                SqliteCommand command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = $"UPDATE Users SET MessageCount ='{messageCount}', UserScore ='{score}' WHERE UserId LIKE '{userId}'";
                await command.ExecuteNonQueryAsync();
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе EditUserStatMessageCountAndScoreAsync");
            }
        }

        public static async Task SqlAddTeammateAsync(string userId, string userName, string userNick)
        {
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                SqliteCommand command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = "INSERT INTO WarFaceTeammate (UserName, UserId, UserNick) VALUES" +
                " (@UserName, @UserId, @UserNick)";
                command.Parameters.AddWithValue("@UserName", userName);
                command.Parameters.AddWithValue("@UserId", userId);
                command.Parameters.AddWithValue("@UserNick", userNick);
                await command.ExecuteNonQueryAsync();
                await transaction.CommitAsync();

                Service.SendMessage($"Sqlite: Добавлен новый Teammate {userName}");
            }
            catch (Exception ex)
            {

                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе SqlAddTeammateAsync");
            }

        }

        public static async Task AddChallangeAsync(int id, string message, string name)
        {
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
                await command.ExecuteNonQueryAsync();
                await transaction.CommitAsync();
                Service.SendMessage($"Sqlite: Добавлен новый Челлендж {message}");
            }
            catch (Exception ex)
            {

                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе AddChallangeAsync");
            }

        }

        public static async Task SqlDeleteSoloChallengeAsync(int id)
        {
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                SqliteCommand command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = "DELETE FROM SoloChallenge WHERE IdChallenge = @IdChallenge";
                command.Parameters.AddWithValue("@IdChallenge", id);
                await command.ExecuteNonQueryAsync();
                await transaction.CommitAsync();

            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе SqlDeleteSoloChallengeAsync");
            }
        }

        public static async Task SqlDeleteTeammateAsync(string userId, string userName)
        {
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                SqliteCommand command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = "DELETE FROM WarFaceTeammate WHERE UserId = @UserId";
                command.Parameters.AddWithValue("@UserId", userId);
                await command.ExecuteNonQueryAsync();
                await transaction.CommitAsync();
                
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе SqlDeleteTeammateAsync");
            }
        }

        public static async Task SqlAddVipUserAsync(string vipId, string vipName)
        {
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                SqliteCommand command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = "INSERT INTO Vips (VipId, VipName) VALUES" +
                " (@VipId, @VipName)";
                command.Parameters.AddWithValue("@VipId", vipId);
                command.Parameters.AddWithValue("@VipName", vipName);
                await command.ExecuteNonQueryAsync();
                await transaction.CommitAsync();

                Service.SendMessage($"Sqlite: Добавлен новый Vip {vipName}");
            }
            catch (Exception ex)
            {

                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе SqlAddVipUserAsync");
            }

        }

        public static async Task<bool> SqlCheckVipUserAsync(string vipId)
        {
            using var transaction = sqliteConnection.BeginTransaction();
            bool exists = false;
            try
            {
                SqliteCommand command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = "SELECT COUNT(*) FROM Vips WHERE VipId = @VipId";
                command.Parameters.AddWithValue("@VipId", vipId);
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
                Service.SendMessage($"ошибка {ex.Message} в методе SqlCheckVipUserAsync");
                return await Task.FromResult(exists);
            }

            
        }

        public static async Task SqlDeleteVipUserAsync(string vipId, string vipName)
        {
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                SqliteCommand command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = "DELETE FROM Vips WHERE VipId = @VipId";
                command.Parameters.AddWithValue("@VipId", vipId);
                await command.ExecuteNonQueryAsync();
                await transaction.CommitAsync();
                Service.SendMessage($"Sqlite: Удален Vip {vipName}");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе SqlDeleteVipUserAsync");
            }
        }

        public static async Task AddUserAsync(string userId, string userName, int messageCount, int userScore, int userKarma, int userDonationCount, string userBoostySubStatus, string userBoostySubLvl, string userBanStatus, string platform)
        {
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                SqliteCommand command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = "INSERT INTO Users (UserId, UserName, MessageCount, UserScore, UserKarma, UserDonationCount, UserBoostySubStatus, UserBoostySubLvl, UserBanStatus, StreamPlatform ) VALUES" +
                " (@UserId, @UserName, @MessageCount, @UserScore, @UserKarma, @UserDonationCount, @UserBoostySubStatus, @UserBoostySubLvl, @UserBanStatus, @StreamPlatform)";
                command.Parameters.AddWithValue("@UserId", userId);
                command.Parameters.AddWithValue("@UserName", userName);
                command.Parameters.AddWithValue("@MessageCount", messageCount);
                command.Parameters.AddWithValue("@UserScore", userScore);
                command.Parameters.AddWithValue("@UserKarma", userKarma);
                command.Parameters.AddWithValue("@UserDonationCount", userDonationCount);
                command.Parameters.AddWithValue("@UserBoostySubStatus", userBoostySubStatus);
                command.Parameters.AddWithValue("@UserBoostySubLvl", userBoostySubLvl);
                command.Parameters.AddWithValue("@UserBanStatus", userBanStatus);
                command.Parameters.AddWithValue("@StreamPlatform", platform);
                await command.ExecuteNonQueryAsync();
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе AddUserAsync");
            }
        }

        public static async Task<int> GetUserScoreAsync(string userId)
        {
            using var transaction = sqliteConnection.BeginTransaction();
            int result = 0;
            try
            {
                SqliteCommand command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = $"SELECT UserScore FROM Users WHERE UserId LIKE '{userId}'";
                result = Convert.ToInt32(await command.ExecuteScalarAsync());
                await transaction.CommitAsync();
                return await Task.FromResult(result);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе GetUserScoreAsync");
                return await Task.FromResult(result);
            }
        }

        public static async Task AddPollThisDayTableAsync(string userName, string userId, string userVote)
        {
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                var thisDay = DateTime.Now.ToString("dd");
                string newTableName = $"PollThisDay{thisDay}";
                SqliteCommand command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = $"INSERT INTO {newTableName} (Name, Vote, UserId) VALUES ('{userName}', '{userVote}', '{userId}')";
                await command.ExecuteNonQueryAsync();
                await transaction.CommitAsync();    
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе AddPollThisDayTableAsync");
            }
        }

        public static async Task ChekPollThisDayTableAsync()
        {
            using var transaction = sqliteConnection.BeginTransaction();
            var thisDay = DateTime.Now.ToString("dd");
            string newTableName = $"PollThisDay{thisDay}";

            try
            {
                // Проверка наличия таблицы в базе данных

                string checkTableQuery = $"SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name='{newTableName}'";
                SqliteCommand checkTableCommand = new SqliteCommand(checkTableQuery, sqliteConnection);
                int count = Convert.ToInt32(await checkTableCommand.ExecuteScalarAsync());
                

                if (count <= 0) // если в момент загрузки приложения, в базе нет таблицы с голосами за игру с текущего дня
                {
                    // Создание таблицы в базе данных
                    string createTableQuery = $"CREATE TABLE {newTableName} (Id INTEGER PRIMARY KEY AUTOINCREMENT, Name TEXT, Vote TEXT, UserId TEXT)";
                    SqliteCommand createTableCommand = new SqliteCommand(createTableQuery, sqliteConnection);
                    await createTableCommand.ExecuteNonQueryAsync();
                }
                else
                {
                    // если в течении стрима были голоса и мы перезагрузили приложение, то таблица с текущем днем будет
                    // нужно перебрать всех пользователей которые голосовали и проставить соответствующую инфу
                    SqliteCommand loadCommand = new SqliteCommand();
                    loadCommand.Connection = sqliteConnection;
                    loadCommand.CommandText = $"SELECT * FROM {newTableName}";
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
                SqliteDataReader readerDelete = await searchCommand.ExecuteReaderAsync();
                if (readerDelete.HasRows)
                {
                    while (await readerDelete.ReadAsync())
                    {
                        string tableName = readerDelete.GetString(0);
                        string deleteQuery = $"DROP TABLE IF EXISTS {tableName}";
                        SqliteCommand deleteCommand = new SqliteCommand(deleteQuery, sqliteConnection);
                        _ = Task.Run(async () => {
                            await deleteCommand.ExecuteNonQueryAsync();

                        });

                    }
                }
                await readerDelete.CloseAsync();
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе ChekPollThisDayTableAsync");
            }

           
        }


        public static async Task LoadAllSoloChallengeAsync(string tableName)
        {
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                SqliteCommand commandCount = new SqliteCommand();
                commandCount.Connection = sqliteConnection;
                commandCount.CommandText = $"SELECT count(*) FROM {tableName}";
                int count = Convert.ToInt32(await commandCount.ExecuteScalarAsync());

                if (count == 0)
                {
                    return;
                }

                SqliteCommand command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = $"SELECT * FROM {tableName}";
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
                    /*lock (VipUser.BlockVipUsers)
                    {
                        SoloChallenge.Challenges.Add(new SoloChallenge()
                        {
                            IdChallenge = reader.GetInt32(0),
                            CreaterName = reader.GetString(1),
                            Description = reader.GetString(2),
                            IsEnd = isEnd,
                        });
                    }*/
                }
                await reader.CloseAsync();
                await transaction.CommitAsync();

            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе Sql.LoadAllSoloChallengeAsync");
            }
        }

        public static async Task LoadAllVipUserAsync(string tableName)
        {
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                SqliteCommand commandCount = new SqliteCommand();
                commandCount.Connection = sqliteConnection;
                commandCount.CommandText = $"SELECT count(*) FROM {tableName}";
                int count = Convert.ToInt32(await commandCount.ExecuteScalarAsync());

                if (count == 0)
                {
                    return;
                }

                SqliteCommand command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = $"SELECT * FROM {tableName}";
                SqliteDataReader reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    VipUser user = new VipUser((string)reader.GetValue(2), (string)reader.GetValue(1));
                    if (user != null)
                    {
                        await VipUser.AddUserList(user);

                    }
                }
                await reader.CloseAsync();
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {

                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе Sql.LoadAllVipuserAsync");
            }
        }

        public static async Task LoadAllTeammatesAsync(string tableName)
        {
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                SqliteCommand commandCount = new SqliteCommand();
                commandCount.Connection = sqliteConnection;
                commandCount.CommandText = $"SELECT count(*) FROM {tableName}";
                int count = Convert.ToInt32(await commandCount.ExecuteScalarAsync());

                if (count == 0)
                {
                    return;
                }

                SqliteCommand command = new SqliteCommand();
                command.Connection = sqliteConnection;
                command.CommandText = $"SELECT * FROM {tableName}";
                SqliteDataReader reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    bool isVip = await VipUser.ChekContainsUser((string)reader.GetValue(3));
                    string vipStatus = "Basic";
                    if (isVip)
                    {
                        vipStatus = "Vip";
                    }


                    /*lock (WarFaceUserTeammate.BlockTeammate)
                    {
                        WarFaceUserTeammate.Teammates.Add(new WarFaceUserTeammate()
                        {
                            UserName = (string)reader.GetValue(1),
                            UserNick = (string)reader.GetValue(2),
                            UserId = (string)reader.GetValue(3),
                            Status = "ожидает",
                            IsGame = false,
                            UserIsVip = isVip,


                        });
                    }

                    await System.Windows.Application.Current.Dispatcher.BeginInvoke(() =>
                    {
                        lock (WarFaceUserTeammateViewModel.BlockTeammate)
                        {
                            WarFaceUserTeammateViewModel.warFaceUserTeammates.Add(new WarFaceUserTeammateViewModel()
                            {
                                UserName = (string)reader.GetValue(1),
                                UserNick = (string)reader.GetValue(2),
                                UserId = (string)reader.GetValue(3),
                                Status = "ожидание",
                                UserVipStatus = vipStatus,
                                UserIsVip = isVip
                            });

                        }
                    });*/

                }
                await reader.CloseAsync();
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе Sql.LoadAllTeammatesAsync");
            }
        }

        public static async Task LoadAllUsersAsync(string tableName)
        {
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                SqliteCommand commandCount = new SqliteCommand();
                commandCount.Connection = sqliteConnection;
                commandCount.CommandText = $"SELECT count(*) FROM {tableName}";
                int count = Convert.ToInt32(await commandCount.ExecuteScalarAsync());

                if (count > 0)
                {
                    SqliteCommand command = new SqliteCommand();
                    command.Connection = sqliteConnection;
                    command.CommandText = $"SELECT * FROM {tableName}";
                    SqliteDataReader reader = await command.ExecuteReaderAsync();
                    while (await reader.ReadAsync())
                    {
                        var user = new User()
                        {
                            Id = (int)(long)reader.GetValue(0),
                            UserId = (string)reader.GetValue(1),
                            Name = (string)reader.GetValue(2),
                            Score = (int)(long)reader.GetValue(4),
                            Karma = (int)(long)reader.GetValue(5),
                        };
                        await user.AddUserList(user);


                    }
                    await reader.CloseAsync();
                    await transaction.CommitAsync();
                }
            }
            catch (Exception ex)
            {

                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе Sql.LoadAllUsersAsync");
            }
            
            
        }

        public static async Task CloseSqlConnectionAsync()
        {
            using var transaction = sqliteConnection.BeginTransaction();
            try
            {
                await sqliteConnection.CloseAsync();
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе CreateSqlConnectionAsync");
            }
        }
    }
}