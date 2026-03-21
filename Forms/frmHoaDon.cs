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

namespace QuanLyCuaHang.Forms
{
    public partial class frmHoaDon : Form
    {
        QLCHDbContext db = new QLCHDbContext();
        int id;
        public frmHoaDon()
        {
            InitializeComponent();
        }

        private void frmHoaDon_Load(object sender, EventArgs e)
        {
            LoadDanhSachHoaDon();
        }

        private void LoadDanhSachHoaDon()
        {
            dataGridView.AutoGenerateColumns = false;

            List<DanhSachHoaDon> list = new List<DanhSachHoaDon>();
            list = db.HoaDon.Select(hd => new DanhSachHoaDon
            {
                ID = hd.ID,
                NhanVienID = hd.NhanVienID,
                HoVaTenNhanVien = hd.NhanVien.HoVaTen,
                KhachHangID = hd.KhachHangID,
                HoVaTenKhachHang = hd.KhachHang.HoVaTen,
                NgayLap = hd.NgayLap,
                PhuongThucThanhToan = hd.PhuongThucThanhToan,
                TongTienHoaDon = hd.HoaDon_ChiTiet.Any() ? hd.HoaDon_ChiTiet.Sum(ct => (long)ct.SoLuongBan * ct.DonGiaBan): 0,
                XemChiTiet = "Xem chi tiết"
            }).ToList();

            dataGridView.DataSource = list;
        }

        private void btnLapHoaDon_Click(object sender, EventArgs e)
        {
            using (frmHoaDon_ChiTiet frm = new frmHoaDon_ChiTiet())
            {
                frm.ShowDialog();
            }
            LoadDanhSachHoaDon();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn hóa đơn cần sửa.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            id = Convert.ToInt32(dataGridView.CurrentRow.Cells["STT"].Value);

            using (frmHoaDon_ChiTiet frm = new frmHoaDon_ChiTiet(id))
            {
                frm.ShowDialog();
            }
            // Load lại sau khi đóng form
            LoadDanhSachHoaDon();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn hóa đơn cần xóa.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            id = Convert.ToInt32(dataGridView.CurrentRow.Cells["STT"].Value);
            string tenKH = dataGridView.CurrentRow.Cells["HoVaTenKhachHang"].Value.ToString();

            if (MessageBox.Show($"Xác nhận xóa hóa đơn của khách hàng {tenKH}?", "Xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                // Xóa chi tiết trước, sau đó xóa hóa đơn
                var chiTiet = db.HoaDon_ChiTiet.Where(r => r.HoaDonID == id).ToList();
                db.HoaDon_ChiTiet.RemoveRange(chiTiet);

                HoaDon hd = db.HoaDon.Find(id);
                if (hd != null)
                    db.HoaDon.Remove(hd);

                db.SaveChanges();
                LoadDanhSachHoaDon();
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Kiểm tra đúng cột "Chi tiết" và không phải header
            if (e.RowIndex < 0) return;
            if (dataGridView.Columns[e.ColumnIndex].Name != "XemChiTiet") return;

            id = Convert.ToInt32(dataGridView.Rows[e.RowIndex].Cells["STT"].Value);

            using (frmHoaDon_ChiTiet frm = new frmHoaDon_ChiTiet(id))
            {
                frm.ShowDialog();
            }

            // Load lại sau khi đóng
            LoadDanhSachHoaDon();
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            var listHoaDon = dataGridView.DataSource as List<DanhSachHoaDon>;
            if (listHoaDon == null || listHoaDon.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu hóa đơn để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Title = "Xuất danh sách hóa đơn ra Excel";
                saveFileDialog.Filter = "Tập tin Excel|*.xlsx";
                saveFileDialog.FileName = "DanhSachHoaDon_" + DateTime.Now.ToString("ddMMyyyy_HHmmss") + ".xlsx";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (ClosedXML.Excel.XLWorkbook wb = new ClosedXML.Excel.XLWorkbook())
                        {
                            DataTable table = new DataTable();
                            table.Columns.Add("ID", typeof(int));
                            table.Columns.Add("NhanVienID", typeof(int));
                            table.Columns.Add("Tên Nhân Viên", typeof(string));
                            table.Columns.Add("KhachHangID", typeof(int));
                            table.Columns.Add("Tên Khách Hàng", typeof(string));
                            table.Columns.Add("NgayLap", typeof(DateTime));
                            table.Columns.Add("PhuongThucThanhToan", typeof(string));
                            table.Columns.Add("TongTienHoaDon", typeof(long));

                            foreach (var hd in listHoaDon)
                            {
                                table.Rows.Add(hd.ID, hd.NhanVienID, hd.HoVaTenNhanVien, hd.KhachHangID, hd.HoVaTenKhachHang, hd.NgayLap, hd.PhuongThucThanhToan, hd.TongTienHoaDon);
                            }

                            var sheet = wb.Worksheets.Add(table, "DanhSachHoaDon");
                            sheet.Columns().AdjustToContents();
                            wb.SaveAs(saveFileDialog.FileName);

                            MessageBox.Show("Đã xuất dữ liệu hóa đơn thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi trong quá trình xuất file:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnNhap_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Title = "Nhập danh sách hóa đơn từ Excel";
                openFileDialog.Filter = "Tập tin Excel|*.xls;*.xlsx";
                openFileDialog.Multiselect = false;

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        DataTable table = new DataTable();
                        using (ClosedXML.Excel.XLWorkbook workbook = new ClosedXML.Excel.XLWorkbook(openFileDialog.FileName))
                        {
                            ClosedXML.Excel.IXLWorksheet worksheet = workbook.Worksheet(1);
                            bool firstRow = true;
                            string readRange = "1:1";

                            // Đọc file Excel vào bảng
                            foreach (ClosedXML.Excel.IXLRow row in worksheet.RowsUsed())
                            {
                                if (firstRow)
                                {
                                    readRange = string.Format("{0}:{1}", 1, row.LastCellUsed().Address.ColumnNumber);
                                    foreach (ClosedXML.Excel.IXLCell cell in row.Cells(readRange))
                                        table.Columns.Add(cell.Value.ToString().Trim());
                                    firstRow = false;
                                }
                                else
                                {
                                    table.Rows.Add();
                                    int cellIndex = 0;
                                    foreach (ClosedXML.Excel.IXLCell cell in row.Cells(readRange))
                                    {
                                        table.Rows[table.Rows.Count - 1][cellIndex] = cell.Value.ToString();
                                        cellIndex++;
                                    }
                                }
                            }

                            // Xử lý tạo hóa đơn mới
                            if (table.Rows.Count > 0)
                            {
                                int soDongThanhCong = 0;
                                foreach (DataRow r in table.Rows)
                                {
                                    // Bỏ qua nếu thiếu NhanVienID hoặc KhachHangID
                                    if (!int.TryParse(r["NhanVienID"]?.ToString(), out int maNV)) continue;
                                    if (!int.TryParse(r["KhachHangID"]?.ToString(), out int maKH)) continue;

                                    HoaDon hd = new HoaDon();
                                    hd.NhanVienID = maNV;
                                    hd.KhachHangID = maKH;
                                    hd.PhuongThucThanhToan = r["PhuongThucThanhToan"]?.ToString() ?? "Tiền mặt";

                                    // Lấy ngày lập, nếu trống thì lấy ngày giờ hiện tại
                                    if (DateTime.TryParse(r["NgayLap"]?.ToString(), out DateTime ngayLap))
                                        hd.NgayLap = ngayLap;
                                    else
                                        hd.NgayLap = DateTime.Now;

                                    db.HoaDon.Add(hd);
                                    soDongThanhCong++;
                                }

                                db.SaveChanges();
                                MessageBox.Show($"Đã nhập thành công {soDongThanhCong} hóa đơn mới vào hệ thống.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                LoadDanhSachHoaDon(); // Làm mới lại lưới
                            }
                            else
                            {
                                MessageBox.Show("Tập tin Excel rỗng hoặc không đúng định dạng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi trong quá trình nhập dữ liệu:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}
