namespace Geometry_Dash.Models
{
    // MODEL: một vật cản trong màn chơi. Mỗi vật cản chiếm đúng 1 ô vuông 40 x 40.
    //   X = khoảng cách từ đầu màn chơi tới mép trái của vật cản
    //   Y = độ cao của đáy vật cản so với mặt đất (0 = nằm trên mặt đất)
    public abstract class Obstacle
    {
        protected Obstacle(double x, double y)
        {
            X = x;
            Y = y;
        }

        public double X { get; }
        public double Y { get; }
    }

    // Khối vuông: đáp lên mặt trên thì an toàn, đâm vào cạnh bên hoặc mặt dưới thì thua
    public class Block : Obstacle
    {
        public Block(double x, double y) : base(x, y) { }
    }

    // Gai nhọn: chạm vào là thua
    public class Spike : Obstacle
    {
        public Spike(double x, double y) : base(x, y) { }
    }
}
