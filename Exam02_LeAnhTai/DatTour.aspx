<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="DatTour.aspx.cs" Inherits="Exam_HoTen.DatTour" %>

<asp:Content ID="Content1" ContentPlaceHolderID="NoiDung" runat="server">
    <h2>Đặt tour</h2>
    <hr />

    <asp:Label ID="lbThongBao" runat="server" EnableViewState="false" CssClass="text-danger font-weight-bold" />

    <asp:Panel ID="pnlNoiDung" runat="server" Visible="false">
        <div class="alert alert-info">
            Bạn đang đặt tour:
            <b><asp:Label ID="lbTenTour" runat="server" /></b>
            - Giá:
            <b><asp:Label ID="lbDonGia" runat="server" /></b>
        </div>

        <div class="form-group">
            <label>Họ tên khách</label>
            <asp:TextBox ID="txtHoTen" runat="server" CssClass="form-control" />
        </div>
        <div class="form-group">
            <label>Số điện thoại</label>
            <asp:TextBox ID="txtSdt" runat="server" CssClass="form-control" />
        </div>
        <div class="form-group">
            <label>Email</label>
            <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" />
        </div>

        <asp:Button ID="btnDat" runat="server" CssClass="btn btn-primary" Text="Xác nhận đặt tour" OnClick="btnDat_Click" />
        <a class="btn btn-secondary" href="XemTour.aspx">Quay lại</a>
    </asp:Panel>
</asp:Content>

