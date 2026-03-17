using System;
using System.Web;
using System.Web.UI;
using Exam_HoTen.Models;

namespace Exam_HoTen
{
    public partial class ChiTietTour : Page
    {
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

            int maTour;
            if (!int.TryParse(Request.QueryString["MaTour"], out maTour))
            {
                lbThongBao.Text = "Thiếu mã tour.";
                pnlNoiDung.Visible = false;
                return;
            }

            var dao = new TourDAO();
            var tour = dao.getByMaTour(maTour);
            if (tour == null)
            {
                lbThongBao.Text = "Không tìm thấy tour.";
                pnlNoiDung.Visible = false;
                return;
            }

            pnlNoiDung.Visible = true;
            lbTenTour.Text = HttpUtility.HtmlEncode(tour.TenTour);
            lbDonGia.Text = string.Format("{0:N0} đồng", tour.Dongia);
            lbSoNgay.Text = tour.SoNgay.ToString();
            lbSoDem.Text = Math.Max(0, tour.SoNgay - 1).ToString();

            imgTour.ImageUrl = ResolveUrl("~/Hinh_Tour/" + (string.IsNullOrWhiteSpace(tour.Hinh) ? "no_image.jpg" : tour.Hinh));
            imgTour.AlternateText = tour.TenTour;

            // keep content simple but safe
            litChuongTrinh.Text = "<pre class='p-3 bg-light border rounded' style='white-space: pre-wrap;'>" +
                                  HttpUtility.HtmlEncode(tour.ChuongTrinh ?? "Chưa có chương trình") +
                                  "</pre>";

            lnkDatTour.HRef = "DatTour.aspx?MaTour=" + tour.MaTour;
        }
    }
}

