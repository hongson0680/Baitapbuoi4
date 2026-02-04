namespace TodoListApp.Models
{
    public class CongViec
    {
        public int MaCongViec { get; set; }

        // Tên công việc
        public string TenCongViec { get; set; }

        // Trạng thái hoàn thành (checkbox)
        public bool TrangThaiHoanThanh { get; set; }
    }
}
