using System.Windows;
using System.Windows.Input;
using Geometry_Dash.ViewModels;

namespace Geometry_Dash
{
    // CODE-BEHIND: chỉ làm đúng một việc là báo cho ViewModel biết người chơi
    // đang GIỮ hay đã NHẢ phím nhảy / chuột trái.
    // (Command chỉ biết "vừa bấm", không biết "đang giữ", nên phần này dùng sự kiện
    //  cho đơn giản. Mọi thứ còn lại đều qua Binding và Command.)
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        // ViewModel đang gắn với cửa sổ (khai báo ở Window.DataContext trong XAML)
        private GameViewModel Game => (GameViewModel)DataContext;

        private static bool IsJumpKey(Key key)
        {
            return key == Key.Space || key == Key.Up;
        }

        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (IsJumpKey(e.Key))
            {
                // Không đặt e.Handled: sự kiện đi tiếp để KeyBinding của hai phím nhảy
                // trong XAML (chơi tiếp khi đang tạm dừng) còn nhận được.
                Game.IsJumpHeld = true;
            }
        }

        private void Window_PreviewKeyUp(object sender, KeyEventArgs e)
        {
            if (IsJumpKey(e.Key))
            {
                Game.IsJumpHeld = false;
            }
        }

        private void Stage_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            Game.IsJumpHeld = true;
        }

        private void Window_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            Game.IsJumpHeld = false;
        }
    }
}
