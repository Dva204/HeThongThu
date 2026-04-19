using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace HeThongPhat
{
    public class AppSettings
    {
        public string username { get; set; } = "viewer";
        public string password { get; set; } = "123456";
        private static string FilePath =>
            Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "HeThongPhat",
                "settings.json"
            );
        public static AppSettings Load()
        {
            try
            {
                if (File.Exists(FilePath))
                {
                    string json = File.ReadAllText(FilePath);
                    return JsonSerializer.Deserialize<AppSettings>(json) ?? new AppSettings();
                }
            }
            catch { }

            // Lần đầu chạy → tạo file mặc định
            var defaults = new AppSettings();
            defaults.Save();
            return defaults;
        }
        public void Save()
        {
            try
            {
                // Tạo thư mục nếu chưa có
                string dir = Path.GetDirectoryName(FilePath);
                if (!Directory.Exists(dir))
                    Directory.CreateDirectory(dir);

                string json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(FilePath, json);
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Lỗi lưu cài đặt: {ex.Message}");
            }
        }
    }
}
