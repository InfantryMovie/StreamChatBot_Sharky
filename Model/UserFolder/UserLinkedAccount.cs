using ChatBot_Sharky.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBot_Sharky.Model.UserFolder
{
    public class UserLinkedAccount
    {
        public string LinkedAccountsId { get; }
        public int Score { get; set; }
        public List<string> LinkedUsersId { get; set; } 


        public UserLinkedAccount(string linkedAccountsId, int score, string originalUseId, string userId)
        {
            LinkedAccountsId = linkedAccountsId;
            Score = score;
            LinkedUsersId = new List<string>() { originalUseId, userId };




        }

        public UserLinkedAccount(string linkedAccountsId, int score, List<string> linkedUsersId)
        {
            LinkedAccountsId = linkedAccountsId;
            Score = score;
            LinkedUsersId = linkedUsersId;

        }


        public async Task AddUserLinkedAccountAsync(User _originalUser, UserViewModel userView)
        {
            //текущий метод добавляет новый аккаунт в уже существующий залинкованный аккаунт, у юзера _originalUser уже есть залинкованный аккаунт, добавляется userView

            LinkedUsersId.Add(userView.UserId);
            Score += userView.Score;
            userView.Score = Score;
            userView.LinkedAccountsId = LinkedAccountsId;

            var _user = await Model.UserFolder.User.GetUserAsync(userView.UserId);
            _user.Score = Score;
            _user.LinkedAccountsId = LinkedAccountsId;
            await DbSqlite.EditUserScoreAsync(_user.UserId, Score);

          
            await _originalUser.EditScoreAsync(Score);
            


            List<string> linkedUsersId = new List<string>();


            if (LinkedUsersId.Count > 0)
            {
                foreach (var item in LinkedUsersId)
                {
                    //у всех залинкованных юзеров обновляем поля Score, в итоге у всех будет один баланс.
                    var user = await Model.UserFolder.User.GetUserAsync(item);
                    if (user == null)
                        continue;

                    user.Score = Score;
                    await DbSqlite.EditUserScoreAsync(user.UserId, user.Score);
                }
            }

            await DbSqlite.EditUserLinkedAccountsIdAsync(userView.UserId, userView.LinkedAccountsId);
            await DbSqlite.UpdateUserLinkedAccountAsync(this);

            Service.SendMessage($"Аккаунт {_originalUser.Name} с платформы {_originalUser.PlatformName} связан с аккаунтом {userView.Name} с платформы {userView.PlatformName}");
        }

        public async Task AddUserLinkedAccountAsync(User _originalUser, User userView)
        {
            //текущий метод добавляет новый аккаунт в уже существующий залинкованный аккаунт, у юзера _originalUser уже есть залинкованный аккаунт, добавляется userView

            LinkedUsersId.Add(userView.UserId);
            Score += userView.Score;
            userView.Score = Score;
            userView.LinkedAccountsId = LinkedAccountsId;

            var _user = await Model.UserFolder.User.GetUserAsync(userView.UserId);
            _user.Score = Score;
            _user.LinkedAccountsId = LinkedAccountsId;
            await DbSqlite.EditUserScoreAsync(_user.UserId, Score);


            await _originalUser.EditScoreAsync(Score);



            List<string> linkedUsersId = new List<string>();


            if (LinkedUsersId.Count > 0)
            {
                foreach (var item in LinkedUsersId)
                {
                    //у всех залинкованных юзеров обновляем поля Score, в итоге у всех будет один баланс.
                    var user = await Model.UserFolder.User.GetUserAsync(item);
                    if (user == null)
                        continue;

                    user.Score = Score;
                    await DbSqlite.EditUserScoreAsync(user.UserId, user.Score);
                }
            }

            await DbSqlite.EditUserLinkedAccountsIdAsync(userView.UserId, userView.LinkedAccountsId);
            await DbSqlite.UpdateUserLinkedAccountAsync(this);

            Service.SendMessage($"Аккаунт {_originalUser.Name} с платформы {_originalUser.PlatformName} связан с аккаунтом {userView.Name} с платформы {userView.PlatformName}");
        }

        public async Task AddUserLinkedAccountAsync(User _originalUser, BoostyUserViewModel userView)
        {
            //текущий метод добавляет в уже залинкованный аккаунт от _originalUser, бусти аккаунт

            LinkedUsersId.Add(userView.UserId);
            userView.LinkedAccountsId = LinkedAccountsId;

            var boostyUser = await Model.UserFolder.BoostyUser.GetBoostyUserAsync(userView.Id);
            boostyUser.LinkedAccountsId = LinkedAccountsId;
            await DbSqlite.UpdateBoostyUserAsync(boostyUser);
            await DbSqlite.UpdateUserLinkedAccountAsync(this);

            Service.SendMessage($"Аккаунт {_originalUser.Name} с платформы {_originalUser.PlatformName} связан с аккаунтом {userView.Name} с платформы {userView.PlatformName}");
        }

        public async Task AddUserLinkedAccountAsync(UserViewModel userView, User _originalUser)
        {
            //текущий метод добавляет новый аккаунт в уже существующий залинкованный аккаунт, у юзера userView уже есть залинкованный аккаунт,  добавляется _originalUser

            LinkedUsersId.Add(_originalUser.UserId);
            Score += _originalUser.Score;
            _originalUser.Score = Score;
            userView.Score = Score;
            _originalUser.LinkedAccountsId = LinkedAccountsId;
            await _originalUser.EditScoreAsync(Score);


            if (LinkedUsersId.Count > 0)
            {
                foreach (var item in LinkedUsersId)
                {
                    //у всех залинкованных юзеров обновляем поля Score, в итоге у всех будет один баланс.
                    var user = await Model.UserFolder.User.GetUserAsync(item);
                    if (user == null)
                        continue;

                    user.Score = Score;
                    await DbSqlite.EditUserScoreAsync(user.UserId, user.Score);
                }
            }
            
            await DbSqlite.EditUserLinkedAccountsIdAsync(_originalUser.UserId, _originalUser.LinkedAccountsId);
            await DbSqlite.UpdateUserLinkedAccountAsync(this);

            Service.SendMessage($"Аккаунт {_originalUser.Name} с платформы {_originalUser.PlatformName} связан с аккаунтом {userView.Name} с платформы {userView.PlatformName}");
        }

        public async Task AddUserLinkedAccountInBoostyAsync(BoostyUserViewModel userView, User _originalUser)
        {
            //черех залинкованный бусти аккаунт привязываем другую стрим платформу
            LinkedUsersId.Add(_originalUser.UserId);
            Score += _originalUser.Score;
            _originalUser.Score = Score;
            _originalUser.LinkedAccountsId = LinkedAccountsId;
            await _originalUser.EditScoreAsync(Score);


            if (LinkedUsersId.Count > 0)
            {
                foreach (var item in LinkedUsersId)
                {

                    //у всех залинкованных юзеров обновляем поля Score, в итоге у всех будет один баланс.
                    var user = await Model.UserFolder.User.GetUserAsync(item);
                    if (user == null)
                        continue;

                    user.Score = Score;
                    await DbSqlite.EditUserScoreAsync(user.UserId, user.Score);
                }
            }

            await DbSqlite.EditUserLinkedAccountsIdAsync(_originalUser.UserId, _originalUser.LinkedAccountsId);
            await DbSqlite.UpdateUserLinkedAccountAsync(this);

            Service.SendMessage($"Аккаунт {_originalUser.Name} с платформы {_originalUser.PlatformName} связан с аккаунтом {userView.Name} с платформы {userView.PlatformName}");
        }
    }



    

}
