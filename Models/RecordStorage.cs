using System.IO;

namespace Geometry_Dash.Models
{
    // Lưu kỷ lục (số phần trăm cao nhất) vào file "kyluc.txt" nằm cạnh file chạy,
    // để tắt game mở lại vẫn còn.
    public static class RecordStorage
    {
        private static readonly string FilePath =
            Path.Combine(AppContext.BaseDirectory, "kyluc.txt");

        public static int Load()
        {
            try
            {
                if (File.Exists(FilePath) && int.TryParse(File.ReadAllText(FilePath), out int value))
                {
                    return Math.Clamp(value, 0, 100);
                }
            }
            catch (Exception)
            {
                // Không đọc được thì coi như chưa có kỷ lục
            }
            return 0;
        }

        public static void Save(int percent)
        {
            try
            {
                File.WriteAllText(FilePath, percent.ToString());
            }
            catch (Exception)
            {
                // Không ghi được thì bỏ qua, game vẫn chạy bình thường
            }
        }
    }
}
