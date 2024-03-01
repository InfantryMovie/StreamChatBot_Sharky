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
    /// Логика взаимодействия для FundRaisingWindow.xaml
    /// </summary>
    public partial class FundRaisingWindow : Window
    {
        public FundRaisingWindow(FundRaisingViewModel fundRaising)
        {
            InitializeComponent();
            this.DataContext = new FundRaisingWindowViewModel(fundRaising);

           
        }

       
    }
}
