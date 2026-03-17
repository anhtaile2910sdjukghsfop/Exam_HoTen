using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Exam_HoTen.Models;

namespace Exam_HoTen
{
    public partial class XemTour : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                try
                {
                    BindDiaDiem();
                    BindToursBySelectedDiaDiem();
                }
                catch (Exception ex)
                {
                    lbThongBao.Text = "Không kết nối được CSDL. Vui lòng kiểm tra SQL Server/LocalDB và database QlTourDB. (" + ex.Message + ")";
                    rptTours.DataSource = new List<Tour>();
                    rptTours.DataBind();
                }
            }
        }

        protected void ddlDiaDiem_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindToursBySelectedDiaDiem();
        }

        private void BindDiaDiem()
        {
            var dao = new DiaDiemDAO();
            ddlDiaDiem.DataSource = dao.getAll();
            ddlDiaDiem.DataBind();
        }

        private void BindToursBySelectedDiaDiem()
        {
            lbThongBao.Text = string.Empty;

            int mdd;
            if (!int.TryParse(ddlDiaDiem.SelectedValue, out mdd))
            {
                rptTours.DataSource = new List<Tour>();
                rptTours.DataBind();
                return;
            }

            var dao = new TourDAO();
            var tours = dao.getByDiaDiem(mdd);
            rptTours.DataSource = tours;
            rptTours.DataBind();

            if (tours == null || tours.Count == 0)
            {
                lbThongBao.Text = "Không có tour nào thuộc địa điểm đã chọn.";
            }
        }
    }
}