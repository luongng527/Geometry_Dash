using System.Diagnostics;
using System.Windows.Input;
using System.Windows.Media;
using Geometry_Dash.Models;

namespace Geometry_Dash.ViewModels
{
    // Các màn hình / trạng thái của trò chơi
    public enum GameState
    {
        Menu,       // màn hình chính
        Playing,    // đang chơi
        Paused,     // tạm dừng
        Dead,       // vừa thua, đang chờ vòng "nổ" chạy xong
        Won         // về đích
    }

    // VIEWMODEL: cầu nối giữa bộ máy trò chơi (GameEngine) và giao diện (MainWindow.xaml).
    // Mỗi khung hình, ViewModel bảo GameEngine tính tiếp rồi công bố vị trí mới qua các
    // thuộc tính; giao diện Binding vào các thuộc tính đó nên tự vẽ lại.
    public class GameViewModel : ObservableObject
    {
        // Nhân vật luôn đứng cách mép trái màn hình 240 điểm ảnh
        private const double PlayerScreenX = 240;

        private readonly GameEngine engine = new GameEngine();
        private readonly Stopwatch clock = new Stopwatch();
        private GameState state = GameState.Menu;

        // Thua xong thì chờ 0.4 giây rồi mới chơi lại, vừa đủ để vòng "nổ"
        // (Storyboard dài 0.35 giây trong MainWindow.xaml) chạy xong.
        private const double DeathDelay = 0.4;
        private double deadSeconds;     // đã chờ được bao lâu kể từ lúc thua

        public GameViewModel()
        {
            PlayCommand = new RelayCommand(Play, CanPlay);
            PauseCommand = new RelayCommand(TogglePause, CanTogglePause);
            MenuCommand = new RelayCommand(GoToMenu);
            ResumeCommand = new RelayCommand(Resume, () => state == GameState.Paused);

            bestPercent = RecordStorage.Load();
            UpdatePositions();

            // CompositionTarget.Rendering: WPF gọi hàm này mỗi lần chuẩn bị vẽ một khung hình
            // (khoảng 60 lần mỗi giây). Đây chính là "vòng lặp trò chơi".
            // Vòng lặp này chỉ lo phần LUẬT CHƠI (chạy, nhảy, va chạm) vì mỗi khung hình
            // phải kiểm tra lại có chạm vật cản hay không. Còn các hiệu ứng thuần hình ảnh
            // (nút lớn lên, bảng bật ra, vòng "nổ" khi thua...) đều là Storyboard viết trong XAML.
            CompositionTarget.Rendering += OnRendering;
            clock.Start();
        }

        // ================== DỮ LIỆU CHO GIAO DIỆN BINDING ==================

        // Danh sách vật cản: giao diện dùng ItemsControl để vẽ ra
        public IReadOnlyList<Obstacle> Obstacles => engine.Obstacles;

        // Vị trí vạch đích trong màn chơi
        public double FinishX => engine.FinishX;

        // ----- Thay đổi theo từng khung hình -----

        private double playerX;
        public double PlayerX
        {
            get => playerX;
            set { playerX = value; OnPropertyChanged(); }
        }

        private double playerY;
        public double PlayerY
        {
            get => playerY;
            set { playerY = value; OnPropertyChanged(); }
        }

        private double playerAngle;
        public double PlayerAngle
        {
            get => playerAngle;
            set { playerAngle = value; OnPropertyChanged(); }
        }

        // Độ dịch của cả màn chơi: nhân vật chạy sang phải bao nhiêu thì
        // màn chơi bị kéo sang trái bấy nhiêu (tạo cảm giác máy quay bám theo)
        private double worldX;
        public double WorldX
        {
            get => worldX;
            set { worldX = value; OnPropertyChanged(); }
        }

        // Độ dịch của họa tiết mặt đất (lặp lại sau mỗi 80 điểm ảnh)
        private double groundX;
        public double GroundX
        {
            get => groundX;
            set { groundX = value; OnPropertyChanged(); }
        }

        // Độ dịch của dãy nhà phía xa: trôi chậm hơn 4 lần cho có chiều sâu
        private double backgroundX;
        public double BackgroundX
        {
            get => backgroundX;
            set { backgroundX = value; OnPropertyChanged(); }
        }

        // ----- Thay đổi theo trạng thái -----

        private int percent;
        public int Percent
        {
            get => percent;
            set { percent = value; OnPropertyChanged(); }
        }

        private int bestPercent;
        public int BestPercent
        {
            get => bestPercent;
            set { bestPercent = value; OnPropertyChanged(); }
        }

        private int attempt = 1;
        public int Attempt
        {
            get => attempt;
            set { attempt = value; OnPropertyChanged(); }
        }

        private string panelTitle = "";
        public string PanelTitle
        {
            get => panelTitle;
            set { panelTitle = value; OnPropertyChanged(); }
        }

        // Các thuộc tính true/false để giao diện bật tắt từng màn hình
        public bool IsMenu => state == GameState.Menu;
        // Lúc đang "nổ" vẫn tính là đang trong màn chơi, để nút tạm dừng không chớp tắt
        public bool IsPlaying => state == GameState.Playing || state == GameState.Dead;
        public bool IsDead => state == GameState.Dead;
        public bool IsWon => state == GameState.Won;
        public bool IsPanelVisible => state == GameState.Paused || state == GameState.Won;

        // Người chơi có đang giữ phím nhảy / giữ chuột hay không (do giao diện báo vào)
        public bool IsJumpHeld { get; set; }

        // ================== COMMAND ==================

        public ICommand PlayCommand { get; }    // nút tam giác: chơi / chơi lại / chơi tiếp
        public ICommand PauseCommand { get; }   // nút tạm dừng, phím Esc
        public ICommand MenuCommand { get; }    // nút ba gạch: về màn hình chính
        public ICommand ResumeCommand { get; }  // Space / mũi tên lên lúc đang tạm dừng: chơi tiếp

        // ================== XỬ LÝ ==================

        // Nút tam giác / phím Enter chỉ dùng được khi một màn hình chờ đang hiện
        // (màn hình chính, bảng tạm dừng, bảng thắng)
        private bool CanPlay()
        {
            return state == GameState.Menu || state == GameState.Paused || state == GameState.Won;
        }

        // Nút tam giác làm việc khác nhau tùy màn hình đang hiện
        private void Play()
        {
            if (state == GameState.Paused)
            {
                // Đang tạm dừng => chơi tiếp
                Resume();
                return;
            }

            // Thắng rồi chơi lại thì tính thêm một lần thử
            if (state == GameState.Won) Attempt++;

            engine.Reset();
            IsJumpHeld = false;
            UpdatePositions();
            SetState(GameState.Playing);
        }

        private bool CanTogglePause()
        {
            return state == GameState.Playing || state == GameState.Paused;
        }

        private void TogglePause()
        {
            if (state == GameState.Playing)
            {
                PanelTitle = "TẠM DỪNG";
                SetState(GameState.Paused);
            }
            else if (state == GameState.Paused)
            {
                Resume();
            }
        }

        // Chơi tiếp sau khi tạm dừng (nút tam giác, Enter, Esc, Space hoặc mũi tên lên).
        // Bỏ trạng thái "đang giữ phím nhảy" để cú nhấn phím dùng cho việc chơi tiếp
        // không làm nhân vật nhảy ngay lập tức.
        private void Resume()
        {
            IsJumpHeld = false;
            SetState(GameState.Playing);
        }

        private void GoToMenu()
        {
            engine.Reset();
            Attempt = 1;
            UpdatePositions();
            SetState(GameState.Menu);
        }

        // Vòng lặp trò chơi: chạy mỗi khung hình
        private void OnRendering(object? sender, EventArgs e)
        {
            // Thời gian trôi qua từ khung hình trước
            double seconds = clock.Elapsed.TotalSeconds;
            clock.Restart();

            // Vừa thua: đứng yên chờ vòng "nổ" chạy xong rồi tự chơi lại từ đầu
            if (state == GameState.Dead)
            {
                deadSeconds += seconds;
                if (deadSeconds >= DeathDelay) RestartAfterDeath();
                return;
            }

            if (state != GameState.Playing) return;

            engine.Update(seconds, IsJumpHeld);
            UpdatePositions();

            if (engine.IsDead)
            {
                // Thua: không hiện bảng. Ghi kỷ lục rồi chuyển sang trạng thái Dead
                // (giao diện thấy IsDead = True sẽ chạy vòng "nổ").
                SaveRecord();
                deadSeconds = 0;
                SetState(GameState.Dead);
            }
            else if (engine.IsFinished)
            {
                PanelTitle = "HOÀN THÀNH!";
                SaveRecord();
                SetState(GameState.Won);
            }
        }

        // Chơi lại sau khi thua: tính thêm một lần thử và đưa nhân vật về vạch xuất phát
        private void RestartAfterDeath()
        {
            Attempt++;
            engine.Reset();
            UpdatePositions();
            SetState(GameState.Playing);
        }

        // Chép kết quả tính toán của GameEngine ra các thuộc tính cho giao diện
        private void UpdatePositions()
        {
            PlayerX = engine.PlayerX;
            PlayerY = engine.PlayerY;
            PlayerAngle = engine.Angle;
            Percent = engine.Percent;

            double camera = engine.PlayerX - PlayerScreenX;
            WorldX = -camera;
            GroundX = -(engine.PlayerX % 80);
            BackgroundX = -(engine.PlayerX * 0.25 % 240);
        }

        private void SaveRecord()
        {
            if (Percent > BestPercent)
            {
                BestPercent = Percent;
                RecordStorage.Save(BestPercent);
            }
        }

        // Đổi trạng thái và báo cho giao diện biết các thuộc tính true/false đã đổi theo
        private void SetState(GameState newState)
        {
            state = newState;
            OnPropertyChanged(nameof(IsMenu));
            OnPropertyChanged(nameof(IsPlaying));
            OnPropertyChanged(nameof(IsDead));
            OnPropertyChanged(nameof(IsWon));
            OnPropertyChanged(nameof(IsPanelVisible));

            // Nhắc WPF hỏi lại CanExecute của các Command
            CommandManager.InvalidateRequerySuggested();
        }
    }
}
