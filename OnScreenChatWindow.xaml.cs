using ChatBot_Sharky.ViewModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace ChatBot_Sharky
{
    /// <summary>
    /// Логика взаимодействия для OnScreenChatWindow.xaml
    /// </summary>
    public partial class OnScreenChatWindow : Window
    {
        public static OnScreenChatWindow _window { get; set; }
        private bool chatVisible { get; set; }
        private bool IsChatChekerRun { get; set; }
        int _index { get; set; }
        
        public OnScreenChatWindow()
        {
            InitializeComponent();
            _window = this;
            chatVisible = true;
            IsChatChekerRun = false;

            if(MainContextViewModel.MessagesOnScreen.Any())
            {
                listMessage.ScrollIntoView(MainContextViewModel.MessagesOnScreen.Last());
            }
            ChekChatVisible();


        }

        public async Task MessageAndScrollToBottom(ObservableCollection<StreamMessageViewModel> messages)
        {
            if (messages.Any())
            {
                
                if (listMessage.Opacity == 0)
                {
                    Storyboard fadeInStoryboard = (Storyboard)FindResource("FadeInStoryboard");
                    fadeInStoryboard.Begin(listMessage);
                }

               

                listMessage.ScrollIntoView(messages.Last());
               
                chatVisible = true;
                _index = 0;
                ChekChatVisible();
            }
        }

        async void ChekChatVisible()
        {
            
            /*
            if (IsChatChekerRun) return;

            IsChatChekerRun = true;

            await Task.Run(async () =>
            {
                while(chatVisible)
                {
                    await Task.Delay(1000);
                    _index++;
                    
                    if(_index >= 30)
                    {
                        await System.Windows.Application.Current.Dispatcher.BeginInvoke(async () => 
                        {
                            Storyboard fadeOutStoryboard = (Storyboard)FindResource("FadeOutStoryboard");
                            fadeOutStoryboard.Completed += (s, e) =>
                            {
                                if (listMessage.ItemsSource is ObservableCollection<StreamMessageViewModel> itemsSourceBoundCollection)
                                {
                                    itemsSourceBoundCollection.Clear();
                                }
                            };
                            fadeOutStoryboard.Begin(listMessage);
                        });
                        
                        chatVisible = false;
                        IsChatChekerRun = false;

                    }
                }
            });*/
        }

        
        public ScrollViewer FindScrollViewer(DependencyObject d)
        {
            if (d is ScrollViewer) return d as ScrollViewer;

            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(d); i++)
            {
                var child = VisualTreeHelper.GetChild(d, i);
                var result = FindScrollViewer(child);
                if (result != null) return result;
            }
            return null;
        }


        private void SmoothScrollToListBoxItem()
        {
            var scrollViewer = FindScrollViewer(listMessage);
            if (scrollViewer == null) return;

            // Желаемая продолжительность анимации в секундах
            double animationDuration = 10.0;
            // Интервал таймера в миллисекундах
            double timerInterval = 20;

            // Вычисляем целевую позицию прокрутки
            double targetVerticalOffset = scrollViewer.ExtentHeight - scrollViewer.ViewportHeight;
            double startingOffset = scrollViewer.VerticalOffset;
            double delta = targetVerticalOffset - startingOffset;

            if (Math.Abs(delta) < 1) return;

            // Количество шагов для анимации
            double steps = animationDuration * 1000 / timerInterval;
            // Вычисляем шаг прокрутки для каждого тика таймера
            double step = delta / steps;

            var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(timerInterval) };
            timer.Start();

            timer.Tick += (s, e) =>
            {
                // Проверяем, не достигли ли мы уже цели
                if (Math.Abs(scrollViewer.VerticalOffset - targetVerticalOffset) < Math.Abs(step) || Math.Abs(step) < 1)
                {
                    scrollViewer.ScrollToVerticalOffset(targetVerticalOffset);
                    timer.Stop();
                }
                else
                {
                    // Прокручиваем на шаг
                    scrollViewer.ScrollToVerticalOffset(scrollViewer.VerticalOffset + step);
                }
            };
        }







        private void listMessage_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            // Проверяем, что событие не было уже обработано
            if (!e.Handled)
            {
                // Пытаемся переместить окно
                try
                {
                    this.DragMove();
                }
                catch (InvalidOperationException)
                {
                    // Обработка возможного исключения, если DragMove не может быть выполнен
                }
            }
        }
    }

    public static class ScrollViewerExtensions
    {
        public static void SmoothScrollToBottom(this ScrollViewer scrollViewer)
        {
            var toValue = scrollViewer.ExtentHeight - scrollViewer.ViewportHeight;
            DoubleAnimation verticalAnimation = new DoubleAnimation(toValue, new Duration(TimeSpan.FromSeconds(0.5)))
            {
                DecelerationRatio = 0.2
            };
            Storyboard storyboard = new Storyboard();
            storyboard.Children.Add(verticalAnimation);
            Storyboard.SetTarget(verticalAnimation, scrollViewer);
            Storyboard.SetTargetProperty(verticalAnimation, new PropertyPath("VerticalOffset"));
            storyboard.Begin();
        }
    }
}
