<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="ChiTietTour.aspx.cs" Inherits="Exam_HoTen.ChiTietTour" %>

<asp:Content ID="Content1" ContentPlaceHolderID="NoiDung" runat="server">
    <h2>Chi tiết tour</h2>
    <hr />

    <asp:Label ID="lbThongBao" runat="server" EnableViewState="false" CssClass="text-danger font-weight-bold" />

    <asp:Panel ID="pnlNoiDung" runat="server" Visible="false">
        <div class="row">
            <div class="col-md-5 mb-3">
                <asp:Image ID="imgTour" runat="server" CssClass="img-fluid rounded shadow-sm" />
            </div>
            <div class="col-md-7">
                <h4 class="font-weight-bold mb-2">
                    <asp:Label ID="lbTenTour" runat="server" />
                </h4>
                <div class="mb-2">
                    <span class="text-muted">Giá tour:</span>
                    <span class="text-warning font-weight-bold">
                        <asp:Label ID="lbDonGia" runat="server" />
                    </span>
                </div>
                <div class="mb-3">
                    <span class="text-muted">Số ngày:</span>
                    <span class="text-warning font-weight-bold">
                        <asp:Label ID="lbSoNgay" runat="server" />
                    </span>
                    <span class="text-muted ml-2">Số đêm:</span>
                    <span class="text-warning font-weight-bold">
                        <asp:Label ID="lbSoDem" runat="server" />
                    </span>
                </div>

                <div class="mb-3">
                    <div class="font-weight-bold mb-1">Chương trình</div>
                    <asp:Literal ID="litChuongTrinh" runat="server" />
                </div>

                <a class="btn btn-primary" runat="server" id="lnkDatTour">Đặt tour</a>
                <a class="btn btn-secondary" href="XemTour.aspx">Quay lại</a>
            </div>
        </div>
    </asp:Panel>
</asp:Content>

