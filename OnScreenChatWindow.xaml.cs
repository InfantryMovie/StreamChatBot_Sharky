using ChatBot_Sharky.ViewModel;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace ChatBot_Sharky
{
    public partial class OnScreenChatWindow : Window
    {
        public static OnScreenChatWindow _window { get; set; }

        private bool _isChatShowing;
        private CancellationTokenSource _hideCts;

        public OnScreenChatWindow()
        {
            InitializeComponent();
            _window = this;
            _isChatShowing = false;

            // Один раз подписываемся на завершение fade-out.
            // Коллекцию НЕ чистим — только фиксируем, что список скрыт.
            var fadeOut = (Storyboard)FindResource("FadeOutStoryboard");
            fadeOut.Completed += (s, e) =>
            {
                _isChatShowing = false;
            };
        }

        public async Task MessageAndScrollToBottom(ObservableCollection<StreamMessageViewModel> messages)
        {
            if (!messages.Any())
                return;

            // Если список скрыт или в процессе исчезновения — показываем заново.
            if (!_isChatShowing)
            {
                var fadeOut = (Storyboard)FindResource("FadeOutStoryboard");
                fadeOut.Stop(listMessage); // прерываем недоигранный fade-out

                var fadeIn = (Storyboard)FindResource("FadeInStoryboard");
                fadeIn.Begin(listMessage);

                _isChatShowing = true;
            }

            // Ждём прохода layout/render, чтобы ExtentHeight был актуальным.
            await Dispatcher.InvokeAsync(() => { }, DispatcherPriority.Render);

            SmoothScrollToBottom();

            // Перезапускаем 30-секундный таймер скрытия.
            RestartHideTimer();
        }

        private void SmoothScrollToBottom()
        {
            if (ChatScrollViewer == null) return;

            ChatScrollViewer.Dispatcher.BeginInvoke(new Action(() =>
            {
                double targetOffset = ChatScrollViewer.ScrollableHeight;
                if (targetOffset <= 0) return;

                var animation = new DoubleAnimation
                {
                    To = targetOffset,
                    Duration = TimeSpan.FromSeconds(0.5),
                    EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
                };

                ChatScrollViewer.BeginAnimation(ScrollAnimationBehavior.VerticalOffsetProperty, animation);
            }), System.Windows.Threading.DispatcherPriority.ContextIdle);
        }

        private void RestartHideTimer()
        {
            _hideCts?.Cancel();
            _hideCts = new CancellationTokenSource();
            var token = _hideCts.Token;

            _ = Task.Run(async () =>
            {
                try
                {
                    await Task.Delay(TimeSpan.FromSeconds(30), token);
                }
                catch (TaskCanceledException)
                {
                    return; // пришло новое сообщение — таймер перезапущен
                }

                await Dispatcher.InvokeAsync(() =>
                {
                    if (token.IsCancellationRequested) return;

                    var fadeOut = (Storyboard)FindResource("FadeOutStoryboard");
                    fadeOut.Begin(listMessage);
                    // _isChatShowing станет false в обработчике Completed (см. конструктор)
                });
            }, token);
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