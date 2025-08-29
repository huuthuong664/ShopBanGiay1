using System.Collections.Generic; // Cần thiết cho List

namespace shopbangiay.ViewModels // Đảm bảo namespace này khớp với project của bạn
{
    public class AdminDashboardViewModel
    {
        // Các số liệu tổng quan
        public int TotalShoes { get; set; }
        public int TotalUsers { get; set; }
        public int TotalItemsSold { get; set; } // Đã thêm: Tổng số sản phẩm đã bán

        // Dữ liệu cho biểu đồ: Số lượng giày theo thương hiệu (biểu đồ cột)
        public List<string> ChartLabels { get; set; } = new List<string>();
        public List<int> ChartData { get; set; } = new List<int>();
        public string ChartTitle { get; set; } = string.Empty;

        // Dữ liệu cho biểu đồ tròn: Thống kê sản phẩm đã bán
        public List<string> ItemsSoldLabels { get; set; } = new List<string>(); // Tên sản phẩm đã bán
        public List<int> ItemsSoldData { get; set; } = new List<int>();     // Số lượng đã bán
        public string ItemsSoldChartTitle { get; set; } = string.Empty; // Tiêu đề biểu đồ tròn
    }
}
