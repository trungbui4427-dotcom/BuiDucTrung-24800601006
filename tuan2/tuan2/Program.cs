namespace tuan2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            List<Student> students = new List<Student>
            {
                new Student { Id = 1, Name = "An", Age = 15 },
                new Student { Id = 2, Name = "MamBo", Age = 17 },
                new Student { Id = 3, Name = "Anh", Age = 18 },
                new Student { Id = 4, Name = "CayGuong", Age = 14 },
                new Student { Id = 5, Name = "BapThuat", Age = 19 }
            };

            // a. In toàn bộ danh sách học sinh
            Console.WriteLine("a. Toàn bộ danh sách học sinh:");
            students.ForEach(s => s.Xuat());

            // b. Tìm và in ra danh sách học sinh có tuổi từ 15 đến 18
            Console.WriteLine("\nb. Học sinh có tuổi từ 15 đến 18:");
            var tuoi15Den18 = students.Where(s => s.Age >= 15 && s.Age <= 18).ToList();
            tuoi15Den18.ForEach(s => s.Xuat());

            // c. Tìm và in ra học sinh có tên bắt đầu bằng chữ "A"
            Console.WriteLine("\nc. Học sinh có tên bắt đầu bằng chữ A :");
            var tenBatDauA = students
                .Where(s => !string.IsNullOrEmpty(s.Name) && s.Name.StartsWith("A", StringComparison.OrdinalIgnoreCase))
                .ToList();
            tenBatDauA.ForEach(s => s.Xuat());

            // d. Tính tổng tuổi của tất cả học sinh
            int tongTuoi = students.Sum(s => s.Age);
            Console.WriteLine($"\nd. Tổng tuổi tất cả học sinh: {tongTuoi} ");

            // e. Tìm và in ra học sinh có tuổi lớn nhất
            Console.WriteLine("\n e. Học sinh có tuổi lớn nhất ");
            int tuoiLonNhat = students.Max(s => s.Age);
            var hocSinhLonTuoiNhat = students.Where(s => s.Age == tuoiLonNhat).ToList();
            hocSinhLonTuoiNhat.ForEach(s => s.Xuat());

            // f. Sắp xếp danh sách học sinh theo tuổi tăng dần và in ra
            Console.WriteLine("\nf. Danh sách sắp xếp theo tuổi tăng dần ");
            var sapXepTuoiTangDan = students.OrderBy(s => s.Age).ToList();
            sapXepTuoiTangDan.ForEach(s => s.Xuat());
        }
    }
}
