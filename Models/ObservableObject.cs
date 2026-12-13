using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Geometry_Dash.Models
{
    // Lớp cha cho các lớp cần báo cho giao diện biết khi thuộc tính thay đổi.
    // Nhờ INotifyPropertyChanged mà Data Binding tự vẽ lại giao diện.
    public class ObservableObject : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        // [CallerMemberName] tự điền tên thuộc tính đang gọi hàm này
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
