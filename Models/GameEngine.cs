namespace Geometry_Dash.Models
{
    // BỘ MÁY TRÒ CHƠI: chỉ chứa phép tính (di chuyển, nhảy, va chạm),
    // hoàn toàn không dính tới giao diện.
    public class GameEngine
    {
        // ----- Các hằng số của trò chơi (đơn vị: điểm ảnh và giây) -----
        public const double Cell = 40;          // cạnh của một ô (bằng cạnh nhân vật)
        public const double Speed = 400;        // tốc độ chạy ngang: 10 ô mỗi giây
        public const double Gravity = 4200;     // trọng lực kéo xuống
        public const double JumpSpeed = 840;    // vận tốc bật lên khi nhảy
        // Với 3 số trên: một cú nhảy cao khoảng 2 ô, bay xa đúng 4 ô, mất 0.4 giây.

        private const double SpinSpeed = 450;   // độ/giây: xoay nửa vòng trong một cú nhảy
        private const double Step = 1.0 / 240;  // mỗi bước tính toán dài 1/240 giây
        private const double LandTolerance = 12; // được "nhấc" lên nếu chỉ hụt mép khối một chút

        private readonly List<Obstacle> obstacles;
        private double velocityY;     // vận tốc theo chiều dọc (dương = đang bay lên)
        private bool onGround;        // đang đứng trên mặt đất hoặc trên khối
        private double timeBank;      // thời gian chưa tính hết của khung hình trước
        private int firstIndex;       // vật cản đầu tiên còn ở phía trước (bỏ qua những cái đã vượt)

        public GameEngine()
        {
            obstacles = LevelData.Build(out double levelWidth);
            FinishX = levelWidth - 4 * Cell;
            Reset();
        }

        public IReadOnlyList<Obstacle> Obstacles => obstacles;

        // Vị trí vạch đích
        public double FinishX { get; }

        // Vị trí nhân vật: X = mép trái, Y = độ cao của đáy so với mặt đất
        public double PlayerX { get; private set; }
        public double PlayerY { get; private set; }

        // Góc xoay của nhân vật (độ)
        public double Angle { get; private set; }

        public bool IsDead { get; private set; }
        public bool IsFinished { get; private set; }

        // Đã đi được bao nhiêu phần trăm màn chơi (0 - 100)
        public int Percent
        {
            get
            {
                if (IsFinished) return 100;
                return (int)Math.Clamp(PlayerX / FinishX * 100, 0, 99);
            }
        }

        // Đưa mọi thứ về vạch xuất phát
        public void Reset()
        {
            PlayerX = 0;
            PlayerY = 0;
            Angle = 0;
            velocityY = 0;
            onGround = true;
            timeBank = 0;
            firstIndex = 0;
            IsDead = false;
            IsFinished = false;
        }

        // Được gọi mỗi khung hình. seconds = thời gian trôi qua từ khung hình trước.
        // Chia nhỏ thành nhiều bước 1/240 giây để va chạm chính xác dù máy nhanh hay chậm.
        public void Update(double seconds, bool jumpHeld)
        {
            timeBank += Math.Min(seconds, 0.05);
            while (timeBank >= Step && !IsDead && !IsFinished)
            {
                timeBank -= Step;
                StepOnce(jumpHeld);
            }
        }

        // Một bước tính toán
        public void StepOnce(bool jumpHeld)
        {
            double previousY = PlayerY;

            // 1) Di chuyển: chạy ngang đều, chiều dọc chịu trọng lực
            PlayerX += Speed * Step;
            velocityY -= Gravity * Step;
            PlayerY += velocityY * Step;
            onGround = false;

            // 2) Chạm mặt đất
            if (PlayerY <= 0)
            {
                PlayerY = 0;
                velocityY = 0;
                onGround = true;
            }

            // 3) Va chạm với vật cản
            CheckObstacles(previousY);
            if (IsDead) return;

            // 4) Nhảy và xoay
            if (onGround)
            {
                // Đứng vững thì "vuông" lại theo góc 90 độ gần nhất
                Angle = Math.Round(Angle / 90) * 90;
                if (jumpHeld)
                {
                    velocityY = JumpSpeed;
                    onGround = false;
                }
            }
            else
            {
                Angle += SpinSpeed * Step;
            }

            // 5) Về đích
            if (PlayerX >= FinishX) IsFinished = true;
        }

        private void CheckObstacles(double previousY)
        {
            // Bỏ qua các vật cản đã nằm hẳn phía sau nhân vật
            while (firstIndex < obstacles.Count && obstacles[firstIndex].X + Cell < PlayerX)
            {
                firstIndex++;
            }

            for (int i = firstIndex; i < obstacles.Count; i++)
            {
                Obstacle o = obstacles[i];
                if (o.X >= PlayerX + Cell) break;   // từ đây trở đi đều ở xa phía trước

                if (o is Spike)
                {
                    if (HitsSpike(o)) { IsDead = true; return; }
                }
                else
                {
                    double top = o.Y + Cell;
                    if (o.X + Cell <= PlayerX) continue;     // không chồng nhau theo chiều ngang
                    if (PlayerY >= top) continue;            // nhân vật ở hẳn phía trên khối
                    if (PlayerY + Cell <= o.Y) continue;     // nhân vật ở hẳn phía dưới khối

                    // Đang rơi xuống và trước đó ở trên mặt khối => đáp lên khối
                    if (velocityY <= 0 && previousY >= top - LandTolerance)
                    {
                        PlayerY = top;
                        velocityY = 0;
                        onGround = true;
                    }
                    else
                    {
                        // Đâm vào cạnh bên hoặc đụng đầu vào đáy khối
                        IsDead = true;
                        return;
                    }
                }
            }
        }

        // Vùng nguy hiểm của gai nhỏ hơn hình vẽ (rộng 14, cao 24 ở giữa ô)
        // để người chơi không bị thua oan khi chỉ sượt qua.
        private bool HitsSpike(Obstacle spike)
        {
            double left = spike.X + 13;
            double right = spike.X + 27;
            double bottom = spike.Y;
            double top = spike.Y + 24;

            bool overlapX = PlayerX + 3 < right && PlayerX + Cell - 3 > left;
            bool overlapY = PlayerY < top && PlayerY + Cell > bottom;
            return overlapX && overlapY;
        }
    }
}
