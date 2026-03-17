using System;
using System.Web;
using System.Web.UI;
using Exam_HoTen.Models;
using System.Text.RegularExpressions;

namespace Exam_HoTen
{
    public partial class DatTour : Page
    {
        private int _maTour;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadTour();
            }
        }

        private void LoadTour()
        {
            lbThongBao.Text = string.Empty;

            if (!int.TryParse(Request.QueryString["MaTour"], out _maTour))
            {
                lbThongBao.Text = "Thiếu mã tour.";
                pnlNoiDung.Visible = false;
                return;
            }

            var dao = new TourDAO();
            var tour = dao.getByMaTour(_maTour);
            if (tour == null)
            {
                lbThongBao.Text = "Không tìm thấy tour.";
                pnlNoiDung.Visible = false;
                return;
            }

            pnlNoiDung.Visible = true;
            lbTenTour.Text = HttpUtility.HtmlEncode(tour.TenTour);
            lbDonGia.Text = string.Format("{0:N0} đồng", tour.Dongia);

            // keep MaTour for postback
            ViewState["MaTour"] = tour.MaTour;
        }

        protected void btnDat_Click(object sender, EventArgs e)
        {
            lbThongBao.Text = string.Empty;

            object v = ViewState["MaTour"];
            if (v == null)
            {
                lbThongBao.Text = "Phiên làm việc không hợp lệ. Vui lòng chọn tour lại.";
                return;
            }

            var hoTen = (txtHoTen.Text ?? string.Empty).Trim();
            var sdt = (txtSdt.Text ?? string.Empty).Trim();
            var email = (txtEmail.Text ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(hoTen) || string.IsNullOrWhiteSpace(sdt) || string.IsNullOrWhiteSpace(email))
            {
                lbThongBao.Text = "Vui lòng nhập họ tên, số điện thoại và email.";
                return;
            }

            // Simple email validation (sufficient for form validation)
            if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                lbThongBao.Text = "Email không hợp lệ.";
                return;
            }

            // Đề không yêu cầu lưu đơn đặt tour; xác nhận UI là đủ
            lbThongBao.CssClass = "text-success font-weight-bold";
            lbThongBao.Text = "Đặt tour thành công (mô phỏng). Cảm ơn bạn!";
        }
    }
}

