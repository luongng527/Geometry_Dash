namespace Geometry_Dash.Models
{
    // BẢN ĐỒ MÀN CHƠI, viết bằng chữ cho dễ nhìn và dễ sửa.
    // Màn chơi gồm nhiều đoạn nối tiếp nhau từ trái sang phải. Trong mỗi đoạn:
    //   - mỗi ký tự là một ô 40 x 40, dòng dưới cùng là hàng nằm sát mặt đất
    //   - '.' = trống     '#' = khối vuông     '^' = gai nhọn
    // Nhớ rằng một cú nhảy bay xa đúng 4 ô và cao khoảng 2 ô.
    public static class LevelData
    {
        private static readonly string[][] Sections =
        {
            // 0. Khởi động: đường trống
            new[] { "................" },

            // 1. Gai đơn
            new[] { "......^........." },
            new[] { "....^.......^......." },

            // 2. Gai đôi
            new[] { "......^^........" },

            // 3. Nhảy lên bục rồi nhảy qua gai
            new[] { "....................",
                    "....####.....^......" },

            // 4. Nhảy chuyền trên các bục, bên dưới là gai (giữ phím nhảy)
            new[] { "....##^^##^^##......" },

            // 5. Gai đơn rồi gai đôi
            new[] { "....^.......^^......" },

            // 6. Mái che thấp: nhảy dưới mái là đụng đầu
            new[] { ".........#####........",
                    "......................",
                    "...^...............^.." },

            // 7. Cầu thang 3 bậc
            new[] { "..........##........",
                    "......##..##........",
                    "..##^^##^^##........" },

            // 8. Bục dài có gai nằm bên trên
            new[] { "..........^.........",
                    "....###########....." },

            // 9. Ba gai đơn liên tiếp theo nhịp
            new[] { "....^.....^.....^......." },

            // 10. Bục nổi phía trên bãi gai
            new[] { "........####..####......",
                    "...####.^^^^^^^^^^......" },

            // 11. Gai đôi, nghỉ, gai đôi
            new[] { "....^^........^^........" },

            // 12. Mái che thấp có gai ở hai đầu
            new[] { "..........####..........",
                    "........................",
                    "....^^..............^..." },

            // 13. Cầu thang lên rồi đi trên cao
            new[] { "..............^.........",
                    "......##..########......",
                    "..##^^##^^########......" },

            // 14. Nhảy chuyền dài
            new[] { "....##^^##^^##^^##......" },

            // 15. Chặng cuối: gai đơn, gai đôi, bục có gai
            new[] { "....^.......^^......" },
            new[] { ".........^..........",
                    "....#########...^..." },

            // 16. Về đích: đường trống
            new[] { "................" }
        };

        // Đổi bản đồ chữ thành danh sách vật cản (đã xếp theo thứ tự từ trái sang phải).
        // levelWidth trả về tổng chiều dài của màn chơi.
        public static List<Obstacle> Build(out double levelWidth)
        {
            List<Obstacle> result = new List<Obstacle>();
            int startColumn = 0;

            foreach (string[] section in Sections)
            {
                int width = section[0].Length;
                for (int column = 0; column < width; column++)
                {
                    for (int line = 0; line < section.Length; line++)
                    {
                        // Dòng cuối cùng trong mảng là hàng số 0 (sát mặt đất)
                        int row = section.Length - 1 - line;
                        char symbol = section[line][column];

                        double x = (startColumn + column) * GameEngine.Cell;
                        double y = row * GameEngine.Cell;

                        if (symbol == '#') result.Add(new Block(x, y));
                        if (symbol == '^') result.Add(new Spike(x, y));
                    }
                }
                startColumn += width;
            }

            levelWidth = startColumn * GameEngine.Cell;
            return result;
        }
    }
}
