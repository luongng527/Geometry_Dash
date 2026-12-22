using System.Windows.Input;

namespace Geometry_Dash.ViewModels
{
    // Bọc một hàm thành Command để Button và phím tắt (KeyBinding) gọi được.
    //   execute:    việc cần làm
    //   canExecute: điều kiện được phép làm (không truyền = luôn được phép)
    public class RelayCommand : ICommand
    {
        private readonly Action execute;
        private readonly Func<bool>? canExecute;

        public RelayCommand(Action execute, Func<bool>? canExecute = null)
        {
            this.execute = execute;
            this.canExecute = canExecute;
        }

        // Nhờ CommandManager, WPF tự hỏi lại CanExecute sau mỗi thao tác của người dùng
        public event EventHandler? CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }

        public bool CanExecute(object? parameter)
        {
            return canExecute == null || canExecute();
        }

        public void Execute(object? parameter)
        {
            execute();
        }
    }
}
