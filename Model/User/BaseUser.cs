using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBot_Sharky.Model.User
{
    public abstract class BaseUser
    {
        protected int Id { get; set; }

        protected string Name { get; set; }

        protected string UserId { get; set; }


        public virtual async Task<string> GetUserName()
        {
            return await Task.FromResult(Name);
        }

        public virtual async Task<string> GetUserId()
        {
            return await Task.FromResult(UserId);
        }

        public virtual async Task<int> GetId()
        {
            return await Task.FromResult(Id);
        }
    }
}
