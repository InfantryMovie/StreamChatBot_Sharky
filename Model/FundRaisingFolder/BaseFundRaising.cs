using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls.Primitives;

namespace ChatBot_Sharky.Model.FundRaisingFolder
{
    public abstract class BaseFundRaising
    {
        /*  Это базовый класс для разных типов сбора средств, в классе MainFundRaising мы создаем текущий активный общий сбор, в который попадает вся полученная
            поддержка, до тех пока пока сбор не будет собран, а в классе FundRaisingToRandomChallengе мы создаем челлендж который посоянно будут открываться и закрываться,
            ибо сумма сбора будет не большой, таким образом за 1 стрим у нас может быть много открытых и закрытых сборов на челленджи, но как правило будет 1 общий сбор,
            в котором будет сумма собранная минимум за 1 стрим 
        */
        public string? Name { get; set; }
        public int TargetAmount { get; set; }
        public int CurrentAmount { get; set; }
        public int Id { get; set; }
        public bool IsClosed { get; set; }
        public string Type { get; set; }
        public bool IsDonationEnabled { get; set; }

        protected static List<BaseFundRaising> FundRaisings { get; set; } = new List<BaseFundRaising>();




        public abstract Task AddFundRaising(string name, int targetAmount, int currentAmount);

        public abstract Task DeleteFundRaising(int id);

        public abstract Task AddAmount(int amount);

        public virtual int GenerateId()
        {
            int uniqueId;
            Random random = new Random();
            do
            {
                uniqueId = random.Next();
            } while (FundRaisings.Any(x => x.Id == uniqueId));

            return uniqueId;
        }

        

    }
}
