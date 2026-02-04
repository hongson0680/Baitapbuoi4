using Microsoft.AspNetCore.Mvc;
using TodoListApp.Models;
using System.Collections.Generic;
using System.Linq;

namespace TodoListApp.Controllers
{
    public class CongViecController : Controller
    {
        // Giả lập cơ sở dữ liệu tạm thời
        static List<CongViec> danhSachCongViec = new List<CongViec>()
        {
            new CongViec { MaCongViec = 1, TenCongViec = "Đi chợ", TrangThaiHoanThanh = true },
            new CongViec { MaCongViec = 2, TenCongViec = "Chơi thể thao", TrangThaiHoanThanh = false },
            new CongViec { MaCongViec = 3, TenCongViec = "Chơi game", TrangThaiHoanThanh = false },
            new CongViec { MaCongViec = 4, TenCongViec = "Học bài", TrangThaiHoanThanh = true }
        };

        // 1. Xem danh sách (Index)
        public IActionResult Index()
        {
            return View(danhSachCongViec);
        }

        // 2. Thêm mới (Create) - Hiển thị form
        public IActionResult Create()
        {
            return View();
        }

        // 2. Thêm mới (Create) - Xử lý dữ liệu gửi lên
        [HttpPost]
        public IActionResult Create(CongViec cv)
        {
            danhSachCongViec.Add(cv);
            return RedirectToAction("Index");
        }

        // 3. Sửa (Edit) - Hiển thị form với dữ liệu cũ
        public IActionResult Edit(int id)
        {
            var cv = danhSachCongViec.FirstOrDefault(x => x.MaCongViec == id);
            if (cv == null) return NotFound();
            return View(cv);
        }

        // 3. Sửa (Edit) - Cập nhật dữ liệu
        [HttpPost]
        public IActionResult Edit(CongViec cvMoi)
        {
            var cvCu = danhSachCongViec.FirstOrDefault(x => x.MaCongViec == cvMoi.MaCongViec);
            if (cvCu != null)
            {
                cvCu.TenCongViec = cvMoi.TenCongViec;
                cvCu.TrangThaiHoanThanh = cvMoi.TrangThaiHoanThanh;
            }
            return RedirectToAction("Index");
        }

        // 4. Xóa (Delete)
        public IActionResult Delete(int id)
        {
            var cv = danhSachCongViec.FirstOrDefault(x => x.MaCongViec == id);
            if (cv != null)
            {
                danhSachCongViec.Remove(cv);
            }
            return RedirectToAction("Index");
        }

        // 5. Chi tiết (Details)
        public IActionResult Details(int id)
        {
            var cv = danhSachCongViec.FirstOrDefault(x => x.MaCongViec == id);
            return View(cv);
        }
    }
}