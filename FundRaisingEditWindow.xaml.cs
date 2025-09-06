using ChatBot_Sharky.Model;
using ChatBot_Sharky.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace ChatBot_Sharky
{
    /// <summary>
    /// Логика взаимодействия для FundRaisingEditWindow.xaml
    /// </summary>
    public partial class FundRaisingEditWindow : Window
    {
        FundRaisingViewModel fundRaisingViewModel;
        public FundRaisingEditWindow(FundRaisingViewModel fundRaising)
        {
            InitializeComponent();
            fundRaisingViewModel = fundRaising;
            this.DataContext = fundRaising;

            tb_edit_currentAmountFundRaising.Text = fundRaising.CurrentAmount.ToString();
            tb_edit_targetAmountFundRaising.Text = fundRaising.TargetAmount.ToString();
            tb_edit_nameFundRaising.Text = fundRaising.Name;

        }

        private void tb_edit_nameFundRaising_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key != Key.Enter) return;

            try
            {
                fundRaisingViewModel.UpdateNameAsync(tb_edit_nameFundRaising.Text);
            }
            catch (Exception ex)
            {
                Service.SendMessage($"Ошибка {ex.Message}. в FundRaisingEditWindow.tb_edit_nameFundRaising_KeyDown");
                Service.AddCrashlog(ex);
            }
        }

        private void tb_edit_targetAmountFundRaising_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key != Key.Enter) return;

            try
            {
                fundRaisingViewModel.UpdateTargetAmount(Convert.ToInt32(tb_edit_targetAmountFundRaising.Text.Trim()));
            }
            catch (Exception ex)
            {
                Service.SendMessage($"Ошибка {ex.Message}. в FundRaisingEditWindow.tb_edit_targetAmountFundRaising_KeyDown");
                Service.AddCrashlog(ex);
            }
        }

        private void tb_edit_currentAmountFundRaising_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key != Key.Enter) return;

            try
            {
                fundRaisingViewModel.UpdateCurrentAmountAsync(Convert.ToInt32(tb_edit_currentAmountFundRaising.Text.Trim()));
            }
            catch (Exception ex)
            {
                Service.SendMessage($"Ошибка {ex.Message}. в FundRaisingEditWindow.tb_edit_currentAmountFundRaising_KeyDown");
                Service.AddCrashlog(ex);
            }
        }
    }
}
