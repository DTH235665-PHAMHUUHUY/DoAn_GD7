using Microsoft.Reporting.WinForms;
using QuanLyVatLieuXayDung.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyVatLieuXayDung.Reports
{
    public partial class frmThongKeSanPham : Form
    {
        QLVLDbContext context = new QLVLDbContext();
        QLVLDataSet._DanhSachSanPhamDataTable danhSachSanPhamDataTable = new QLVLDataSet._DanhSachSanPhamDataTable();
        string reportsFolder = Application.StartupPath.Replace("bin\\Debug\\net8.0-windows", "Reports");
        public frmThongKeSanPham()
        {
            InitializeComponent();
        }

        private void frmThongKeSanPham_Load(object sender, EventArgs e)
        {
            var danhSachSanPham = context.VatLieu.Select(r => new DanhSachSanPham
            {
                ID = r.ID,
                NhaCungCapID = r.NhaCungCapID,
                TenNhaCungCap = r.NhaCungCap.TenNhaCungCap,
                LoaiVatLieuID = r.LoaiVatLieuID,
                TenLoai = r.LoaiVatLieu.TenLoai,
                TenVatLieu = r.TenVatLieu,
                DonGia = r.DonGia,
                SoLuong = r.SoLuong,
                DonViTinh = r.DonViTinh,
                HinhAnh = r.HinhAnh
            }).ToList();
            danhSachSanPhamDataTable.Clear();
            foreach (var row in danhSachSanPham)
            {
                danhSachSanPhamDataTable.Add_DanhSachSanPhamRow(row.ID,
                row.NhaCungCapID,
                row.TenNhaCungCap,
                row.LoaiVatLieuID,
                row.TenLoai,
                row.TenVatLieu,
                row.DonGia,
                row.SoLuong,
                row.DonViTinh,
                row.HinhAnh);
            }
            ReportDataSource reportDataSource = new ReportDataSource();
            reportDataSource.Name = "DanhSachSanPham";
            reportDataSource.Value = danhSachSanPhamDataTable;
            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.DataSources.Add(reportDataSource);
            reportViewer1.LocalReport.ReportPath = Path.Combine(reportsFolder, "rptThongKeSanPham.rdlc");
            reportViewer1.SetDisplayMode(DisplayMode.PrintLayout);
            reportViewer1.ZoomMode = ZoomMode.Percent;
            reportViewer1.ZoomPercent = 100;
            reportViewer1.RefreshReport();

        }
    }
}
