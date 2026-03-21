using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyCuaHang.Data
{
    internal class LoaiSanPham
    {
        public int ID { get; set; }
        public string TenLoai { get; set; } // Ví dụ: Bàn phím cơ, Keycap, Phụ kiện
        public virtual ObservableCollectionListSource<SanPham> SanPham { get; } = new();
    }
}
