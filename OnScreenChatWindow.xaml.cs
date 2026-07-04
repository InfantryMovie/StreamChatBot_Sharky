using ChatBot_Sharky.ViewModel;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace ChatBot_Sharky
{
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

                // Даем время на отрисовку
                await Task.Delay(100);

                // Плавный скролл
                SmoothScrollToBottom();

                chatVisible = true;
                _index = 0;
                ChekChatVisible();
            }
        }

        private void SmoothScrollToBottom()
        {
            if (ChatScrollViewer == null) return;

            double targetOffset = ChatScrollViewer.ExtentHeight - ChatScrollViewer.ViewportHeight;

            if (targetOffset <= 0) return;

            // Создаем анимацию скролла
            var animation = new DoubleAnimation
            {
                To = targetOffset,
                Duration = TimeSpan.FromSeconds(0.5),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };

            ChatScrollViewer.BeginAnimation(ScrollAnimationBehavior.VerticalOffsetProperty, animation);
        }

        async void ChekChatVisible()
        {
            if (IsChatChekerRun) return;

            IsChatChekerRun = true;

            await Task.Run(async () =>
            {
                while (chatVisible)
                {
                    await Task.Delay(1000);
                    _index++;

                    if (_index >= 30)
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
            });
        }

        private void listMessage_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (!e.Handled)
            {
                try
                {
                    this.DragMove();
                }
                catch (InvalidOperationException)
                {
                    // Обработка возможного исключения
                }
            }
        }
    }

    // Вспомогательный класс для анимации ScrollViewer
    public static class ScrollAnimationBehavior
    {
        public static readonly DependencyProperty VerticalOffsetProperty =
            DependencyProperty.RegisterAttached(
                "VerticalOffset",
                typeof(double),
                typeof(ScrollAnimationBehavior),
                new UIPropertyMetadata(0.0, OnVerticalOffsetChanged));

        public static void SetVerticalOffset(FrameworkElement target, double value)
        {
            target.SetValue(VerticalOffsetProperty, value);
        }

        public static double GetVerticalOffset(FrameworkElement target)
        {
            return (double)target.GetValue(VerticalOffsetProperty);
        }

        private static void OnVerticalOffsetChanged(DependencyObject target, DependencyPropertyChangedEventArgs e)
        {
            if (target is ScrollViewer scrollViewer)
            {
                scrollViewer.ScrollToVerticalOffset((double)e.NewValue);
            }
        }
    }
}