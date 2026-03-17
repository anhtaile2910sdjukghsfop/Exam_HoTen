<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="XemTour.aspx.cs" Inherits="Exam_HoTen.XemTour" %>

<asp:Content ID="Content1" ContentPlaceHolderID="NoiDung" runat="server">
    <div class="d-flex align-items-center justify-content-between flex-wrap">
        <h2 class="mb-2">Xem tour</h2>
        <div class="form-inline mb-2">
            <label class="mr-2 font-weight-bold" for="<%= ddlDiaDiem.ClientID %>">Chọn địa điểm</label>
            <asp:DropDownList ID="ddlDiaDiem" runat="server"
                CssClass="form-control"
                DataTextField="TenDiaDiem"
                DataValueField="MDD"
                AutoPostBack="true"
                OnSelectedIndexChanged="ddlDiaDiem_SelectedIndexChanged" />
        </div>
    </div>
    <hr />

    <asp:Label ID="lbThongBao" runat="server" EnableViewState="false" CssClass="text-danger font-weight-bold" />

    <div class="row">
        <asp:Repeater ID="rptTours" runat="server">
            <ItemTemplate>
                <div class="col-lg-4 col-md-6 mb-4">
                    <div class="card h-100 shadow-sm">
                        <img class="card-img-top"
                             style="height: 220px; object-fit: cover"
                             src='<%# ResolveUrl("~/Hinh_Tour/" + (string.IsNullOrWhiteSpace(Eval("Hinh") as string) ? "no_image.jpg" : Eval("Hinh"))) %>'
                             alt='<%# Eval("TenTour") %>' />

                        <div class="card-body">
                            <div class="font-weight-bold"><%# Eval("TenTour") %></div>

                            <div class="mt-2">
                                <span class="text-muted">Giá tour:</span>
                                <span class="text-warning font-weight-bold"><%# string.Format("{0:N0} đồng", Eval("Dongia")) %></span>
                            </div>

                            <div>
                                <span class="text-muted">Số ngày:</span>
                                <span class="text-warning font-weight-bold"><%# Eval("SoNgay") %></span>
                                <span class="text-muted ml-2">Số đêm:</span>
                                <span class="text-warning font-weight-bold"><%# (Convert.ToInt32(Eval("SoNgay")) - 1) %></span>
                            </div>
                        </div>

                        <div class="card-footer bg-white border-0 pt-0 pb-3">
                            <a class="btn btn-sm btn-primary"
                               href='<%# "DatTour.aspx?MaTour=" + Eval("MaTour") %>'>Đặt tour</a>
                            <a class="btn btn-sm btn-success"
                               href='<%# "ChiTietTour.aspx?MaTour=" + Eval("MaTour") %>'>Xem chi tiết</a>
                        </div>
                    </div>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>
</asp:Content>
