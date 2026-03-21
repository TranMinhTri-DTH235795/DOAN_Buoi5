using ClosedXML.Excel;
using QuanLyCuaHang.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static QuanLyCuaHang.Data.HoaDon_ChiTiet;

namespace QuanLyCuaHang.Forms
{
    public partial class frmHoaDon_ChiTiet : Form
    {
        QLCHDbContext context = new QLCHDbContext();    // Khởi tạo biến ngữ cảnh CSDL 
        int id;                                         // Lấy mã hóa đơn (dùng cho Sửa và Xóa) 
        BindingList<DanhSachHoaDon_ChiTiet> hoaDonChiTiet = new BindingList<DanhSachHoaDon_ChiTiet>();
        public frmHoaDon_ChiTiet(int maHoaDon = 0)
        {
            InitializeComponent();
            id = maHoaDon;
        }

        public void LayNhanVienVaoComboBox()
        {
            cboNhanVien.DataSource = context.NhanVien.ToList();
            cboNhanVien.ValueMember = "ID";
            cboNhanVien.DisplayMember = "HoVaTen";
        }

        public void LayKhachHangVaoComboBox()
        {
            cboKhachHang.DataSource = context.KhachHang.ToList();
            cboKhachHang.ValueMember = "ID";
            cboKhachHang.DisplayMember = "HoVaTen";
        }

        public void LaySanPhamVaoComboBox()
        {
            cboSanPham.DataSource = context.SanPham.ToList();
            cboSanPham.ValueMember = "ID";
            cboSanPham.DisplayMember = "TenSanPham";
        }

        public void BatTatChucNang()
        {
            if (id == 0 && dataGridView.Rows.Count == 0) // Thêm 
            {
                // Xóa trắng các trường 
                cboKhachHang.Text = "";
                cboNhanVien.Text = "";
                cboSanPham.Text = "";
                numSoLuongBan.Value = 1;
                numDonGiaBan.Value = 0;
            }

            // Nút lưu và xóa chỉ sáng khi có sản phẩm 
            btnLuuHoaDon.Enabled = dataGridView.Rows.Count > 0;
            btnXoa.Enabled = dataGridView.Rows.Count > 0;
        }

        private void frmHoaDon_ChiTiet_Load(object sender, EventArgs e)
        {
            LayNhanVienVaoComboBox();
            LayKhachHangVaoComboBox();
            LaySanPhamVaoComboBox();

            dataGridView.AutoGenerateColumns = false;
            if (id != 0) // Đã tồn tại chi tiết 
            {
                var hoaDon = context.HoaDon.Where(r => r.ID == id).SingleOrDefault();
                cboNhanVien.SelectedValue = hoaDon.NhanVienID;
                cboKhachHang.SelectedValue = hoaDon.KhachHangID;
                txtThanhToan.Text = hoaDon.PhuongThucThanhToan;

                var ct = context.HoaDon_ChiTiet.Where(r => r.HoaDonID == id).Select(r => new DanhSachHoaDon_ChiTiet
                {
                    ID = r.ID,
                    HoaDonID = r.HoaDonID,
                    SanPhamID = r.SanPhamID,
                    TenSanPham = r.SanPham.TenSanPham,
                    SoLuongBan = r.SoLuongBan,
                    DonGiaBan = r.DonGiaBan,
                    ThanhTien = Convert.ToInt32(r.SoLuongBan * r.DonGiaBan),
                    ThoiGianBaoHanh = r.ThoiGianBaoHanh
                }).ToList();

                hoaDonChiTiet = new BindingList<DanhSachHoaDon_ChiTiet>(ct);
            }

            dataGridView.DataSource = hoaDonChiTiet;
            BatTatChucNang();
        }

        private void btnXacNhanBan_Click(object sender, EventArgs e)
        {
            // ===== VALIDATE — dùng return thay vì else if =====
            if (string.IsNullOrWhiteSpace(cboSanPham.Text))
            {
                MessageBox.Show("Vui lòng chọn sản phẩm.", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (numSoLuongBan.Value <= 0)
            {
                MessageBox.Show("Số lượng bán phải lớn hơn 0.", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (numDonGiaBan.Value <= 0)
            {
                MessageBox.Show("Đơn giá bán sản phẩm phải lớn hơn 0.", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int baoHanh = 0;
            if (!int.TryParse(txtBaoHanh.Text.Trim(), out baoHanh))
            {
                MessageBox.Show("Bảo hành phải là số nguyên (số tháng).", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // ===== XỬ LÝ =====
            int maSanPham = Convert.ToInt32(cboSanPham.SelectedValue.ToString());
            var chiTiet = hoaDonChiTiet.FirstOrDefault(x => x.SanPhamID == maSanPham);

            if (chiTiet != null)
            {
                chiTiet.SoLuongBan = Convert.ToInt16(numSoLuongBan.Value);
                chiTiet.DonGiaBan = Convert.ToInt32(numDonGiaBan.Value);
                chiTiet.ThanhTien = Convert.ToInt32(numSoLuongBan.Value * numDonGiaBan.Value);
                chiTiet.ThoiGianBaoHanh = baoHanh;
                dataGridView.Refresh();
            }
            else
            {
                hoaDonChiTiet.Add(new DanhSachHoaDon_ChiTiet
                {
                    ID = 0,
                    HoaDonID = id,
                    SanPhamID = maSanPham,
                    TenSanPham = cboSanPham.Text,
                    SoLuongBan = Convert.ToInt16(numSoLuongBan.Value),
                    DonGiaBan = Convert.ToInt32(numDonGiaBan.Value),
                    ThanhTien = Convert.ToInt32(numSoLuongBan.Value * numDonGiaBan.Value),
                    ThoiGianBaoHanh = baoHanh
                });
            }

            BatTatChucNang();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            int maSanPham = Convert.ToInt32(dataGridView.CurrentRow.Cells["SanPhamID"].Value.ToString());
            var chiTiet = hoaDonChiTiet.FirstOrDefault(x => x.SanPhamID == maSanPham);
            if (chiTiet != null)
            {
                hoaDonChiTiet.Remove(chiTiet);
            }
            BatTatChucNang();
        }

        private void btnLuuHoaDon_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cboNhanVien.Text))
                MessageBox.Show("Vui lòng chọn nhân viên lập hóa đơn.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (string.IsNullOrWhiteSpace(cboKhachHang.Text))
                MessageBox.Show("Vui lòng chọn khách hàng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else
            {
                if (id != 0) // Đã tồn tại chi tiết thì chỉ cập nhật 
                {
                    HoaDon hd = context.HoaDon.Find(id);
                    if (hd != null)
                    {
                        hd.NhanVienID = Convert.ToInt32(cboNhanVien.SelectedValue.ToString());
                        hd.KhachHangID = Convert.ToInt32(cboKhachHang.SelectedValue.ToString());
                        hd.PhuongThucThanhToan = txtThanhToan.Text;
                        context.HoaDon.Update(hd);

                        // Xóa chi tiết cũ 
                        var old = context.HoaDon_ChiTiet.Where(r => r.HoaDonID == id).ToList();
                        context.HoaDon_ChiTiet.RemoveRange(old);

                        // Thêm lại chi tiết mới 
                        foreach (var item in hoaDonChiTiet.ToList())
                        {
                            HoaDon_ChiTiet ct = new HoaDon_ChiTiet();
                            ct.HoaDonID = id;
                            ct.SanPhamID = item.SanPhamID;
                            ct.SoLuongBan = item.SoLuongBan;
                            ct.DonGiaBan = item.DonGiaBan;
                            ct.ThoiGianBaoHanh = item.ThoiGianBaoHanh;
                            context.HoaDon_ChiTiet.Add(ct);

                        }

                        context.SaveChanges();
                    }
                }
                else // Thêm mới 
                {
                    HoaDon hd = new HoaDon();
                    hd.NhanVienID = Convert.ToInt32(cboNhanVien.SelectedValue.ToString());
                    hd.KhachHangID = Convert.ToInt32(cboKhachHang.SelectedValue.ToString());
                    hd.NgayLap = DateTime.Now;
                    hd.PhuongThucThanhToan = txtThanhToan.Text;
                    context.HoaDon.Add(hd);
                    context.SaveChanges();

                    // Thêm chi tiết 
                    foreach (var item in hoaDonChiTiet.ToList())
                    {
                        HoaDon_ChiTiet ct = new HoaDon_ChiTiet();
                        ct.HoaDonID = hd.ID;
                        ct.SanPhamID = item.SanPhamID;
                        ct.SoLuongBan = item.SoLuongBan;
                        ct.DonGiaBan = item.DonGiaBan;
                        ct.ThoiGianBaoHanh = item.ThoiGianBaoHanh;
                        context.HoaDon_ChiTiet.Add(ct);
                    }
                    context.SaveChanges();
                }

                MessageBox.Show("Đã lưu thành công!", "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
        }

        private void cboSanPham_SelectionChangeCommitted(object sender, EventArgs e)
        {
            int maSanPham = Convert.ToInt32(cboSanPham.SelectedValue.ToString());
            var sanPham = context.SanPham.Find(maSanPham);
            numDonGiaBan.Value = sanPham.DonGia;
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnNhap_Click(object sender, EventArgs e)
        {
           
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "Nhập chi tiết hóa đơn từ Excel";
            openFileDialog.Filter = "Tập tin Excel|*.xls;*.xlsx";
            openFileDialog.Multiselect = false;

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();
                    using (XLWorkbook workbook = new XLWorkbook(openFileDialog.FileName))
                    {
                        IXLWorksheet worksheet = workbook.Worksheet(1);
                        bool firstRow = true;
                        string readRange = "1:1";

                        // Đọc dữ liệu từ file Excel vào DataTable
                        foreach (IXLRow row in worksheet.RowsUsed())
                        {
                            if (firstRow)
                            {
                                readRange = string.Format("{0}:{1}", 1, row.LastCellUsed().Address.ColumnNumber);
                                foreach (IXLCell cell in row.Cells(readRange))
                                    table.Columns.Add(cell.Value.ToString().Trim());
                                firstRow = false;
                            }
                            else
                            {
                                table.Rows.Add();
                                int cellIndex = 0;
                                foreach (IXLCell cell in row.Cells(readRange))
                                {
                                    table.Rows[table.Rows.Count - 1][cellIndex] = cell.Value.ToString();
                                    cellIndex++;
                                }
                            }
                        }

                        // Xử lý đẩy dữ liệu từ DataTable vào BindingList trên GridView
                        if (table.Rows.Count > 0)
                        {
                            int soDongThanhCong = 0;

                            foreach (DataRow r in table.Rows)
                            {
                                // Kiểm tra an toàn cho SanPhamID, nếu không có bỏ qua dòng này
                                if (!int.TryParse(r["SanPhamID"]?.ToString(), out int maSanPham)) continue;

                                short.TryParse(r["SoLuongBan"]?.ToString(), out short soLuongBan);
                                int.TryParse(r["DonGiaBan"]?.ToString(), out int donGiaBan);
                                int.TryParse(r["ThoiGianBaoHanh"]?.ToString(), out int thoiGianBaoHanh);
                                string tenSanPham = r["TenSanPham"]?.ToString();

                                // Kiểm tra xem sản phẩm đã có trong list chưa (để cộng dồn hoặc thêm mới)
                                var chiTietExist = hoaDonChiTiet.FirstOrDefault(x => x.SanPhamID == maSanPham);

                                if (chiTietExist != null)
                                {
                                    // Cộng dồn nếu đã tồn tại
                                    chiTietExist.SoLuongBan = (short)(chiTietExist.SoLuongBan + soLuongBan);
                                    chiTietExist.ThanhTien = chiTietExist.SoLuongBan * chiTietExist.DonGiaBan;
                                }
                            
                                else
                                {
                                    // Thêm dòng mới
                                    hoaDonChiTiet.Add(new DanhSachHoaDon_ChiTiet
                                    {
                                        ID = 0,
                                        HoaDonID = this.id,
                                        SanPhamID = maSanPham,
                                        TenSanPham = string.IsNullOrEmpty(tenSanPham) ? "Sản phẩm không tên" : tenSanPham,
                                        SoLuongBan = soLuongBan,
                                        DonGiaBan = donGiaBan,
                                        ThanhTien = soLuongBan * donGiaBan,
                                        ThoiGianBaoHanh = thoiGianBaoHanh
                                    });
                                }
                                soDongThanhCong++;
                            }

                            dataGridView.Refresh(); // Làm mới lại lưới
                            BatTatChucNang();       // Cập nhật trạng thái nút Lưu, Xóa

                            MessageBox.Show($"Đã nạp thành công {soDongThanhCong} dòng sản phẩm vào lưới. Vui lòng kiểm tra lại và nhấn 'Lưu hóa đơn' để lưu vào hệ thống.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("Tập tin Excel rỗng hoặc không đúng định dạng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi trong quá trình nhập dữ liệu:\n" + ex.Message, "Lỗi định dạng", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            if (hoaDonChiTiet == null || hoaDonChiTiet.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu chi tiết hóa đơn để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Xuất chi tiết hóa đơn ra Excel";
            saveFileDialog.Filter = "Tập tin Excel|*.xlsx";
            saveFileDialog.FileName = "ChiTietHoaDon_" + DateTime.Now.ToString("ddMMyyyy_HHmmss") + ".xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();
                    table.Columns.Add("SanPhamID", typeof(int));
                    table.Columns.Add("TenSanPham", typeof(string));
                    table.Columns.Add("DonGiaBan", typeof(int));
                    table.Columns.Add("SoLuongBan", typeof(int));
                    table.Columns.Add("ThanhTien", typeof(int));
                    table.Columns.Add("ThoiGianBaoHanh", typeof(int)); // Thêm cột bảo hành (số tháng)

                    foreach (var item in hoaDonChiTiet)
                    {
                        table.Rows.Add(item.SanPhamID, item.TenSanPham, item.DonGiaBan, item.SoLuongBan, item.ThanhTien, item.ThoiGianBaoHanh);
                    }

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "ChiTietHoaDon");
                        sheet.Columns().AdjustToContents(); // Tự động căn chỉnh độ rộng cột
                        wb.SaveAs(saveFileDialog.FileName);

                        MessageBox.Show("Đã xuất dữ liệu chi tiết hóa đơn thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi trong quá trình xuất file:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
