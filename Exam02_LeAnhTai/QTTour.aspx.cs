using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Exam_HoTen.Models;

namespace Exam_HoTen
{
    public partial class QTTour : System.Web.UI.Page
    {
       
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                try
                {
                    BindGrid();
                }
                catch (Exception ex)
                {
                    lbThongBao.Text = "Không kết nối được CSDL. Vui lòng kiểm tra SQL Server/LocalDB và database QlTourDB. (" + ex.Message + ")";
                    gvTours.DataSource = new List<Tour>();
                    gvTours.DataBind();
                }
            }
        }

        protected void btnTraCuu_Click(object sender, EventArgs e)
        {
            gvTours.PageIndex = 0;
            try
            {
                BindGrid();
            }
            catch (Exception ex)
            {
                lbThongBao.Text = "Không kết nối được CSDL. (" + ex.Message + ")";
            }
        }

        private void BindGrid()
        {
            lbThongBao.Text = string.Empty;

            var keyword = (txtTenTour.Text ?? string.Empty).Trim();
            var dao = new TourDAO();
            var data = string.IsNullOrWhiteSpace(keyword) ? dao.getAll() : dao.getTheoTen(keyword);

            gvTours.DataSource = data;
            gvTours.DataBind();

            if (data == null || data.Count == 0)
            {
                lbThongBao.Text = "Không có tour nào thỏa điều kiện";
            }
        }

        protected void gvTours_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvTours.PageIndex = e.NewPageIndex;
            BindGrid();
        }

        protected void gvTours_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvTours.EditIndex = e.NewEditIndex;
            BindGrid();
        }

        protected void gvTours_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvTours.EditIndex = -1;
            BindGrid();
        }

        protected void gvTours_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            lbThongBao.Text = string.Empty;

            int maTour = Convert.ToInt32(gvTours.DataKeys[e.RowIndex].Value);
            GridViewRow row = gvTours.Rows[e.RowIndex];
            TextBox txtDonGia = row.FindControl("txtDonGia") as TextBox;
            TextBox txtSoNgay = row.FindControl("txtSoNgay") as TextBox;

            int donGia, soNgay;
            if (txtDonGia == null || !int.TryParse(txtDonGia.Text.Trim(), out donGia) || donGia < 0 ||
                txtSoNgay == null || !int.TryParse(txtSoNgay.Text.Trim(), out soNgay) || soNgay <= 0)
            {
                lbThongBao.Text = "Dữ liệu cập nhật không hợp lệ (đơn giá >= 0, số ngày > 0).";
                return;
            }

            var dao = new TourDAO();
            int ok = dao.Update(new Tour { MaTour = maTour, Dongia = donGia, SoNgay = soNgay });

            gvTours.EditIndex = -1;
            BindGrid();

            if (ok <= 0)
            {
                lbThongBao.Text = "Cập nhật không thành công.";
            }
        }

        protected void gvTours_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            lbThongBao.Text = string.Empty;

            int maTour = Convert.ToInt32(gvTours.DataKeys[e.RowIndex].Value);
            var dao = new TourDAO();
            int ok = dao.Delete(new Tour { MaTour = maTour });
            BindGrid();

            if (ok <= 0)
            {
                lbThongBao.Text = "Xóa không thành công.";
            }
        }

        protected void gvTours_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow) return;

            LinkButton btnXoa = e.Row.FindControl("btnXoa") as LinkButton;
            if (btnXoa != null)
            {
                btnXoa.OnClientClick = "return confirm('Bạn có chắc chắn muốn xóa tour này?');";
            }
        }
    }
}