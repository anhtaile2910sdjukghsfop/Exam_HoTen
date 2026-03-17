<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="QTTour.aspx.cs" Inherits="Exam_HoTen.QTTour" %>

<asp:Content ID="Content1" ContentPlaceHolderID="NoiDung" runat="server">
    
    <div class="d-flex align-items-center justify-content-between flex-wrap">
        <h2 class="mb-2">Quản trị tour</h2>
        <div class="form-inline mb-2">
            <label class="mr-2 font-weight-bold" for="<%= txtTenTour.ClientID %>">Tên Tour</label>
            <asp:TextBox ID="txtTenTour" runat="server" CssClass="form-control mr-2" />
            <asp:Button ID="btnTraCuu" runat="server" CssClass="btn btn-info" Text="Tra cứu" OnClick="btnTraCuu_Click" />
        </div>
    </div>
    <hr />

    <asp:Label ID="lbThongBao" runat="server" EnableViewState="false" CssClass="text-danger font-weight-bold" />

    <asp:GridView ID="gvTours" runat="server"
        CssClass="table table-bordered table-striped table-hover"
        AutoGenerateColumns="false"
        DataKeyNames="MaTour"
        AllowPaging="true"
        PageSize="5"
        OnPageIndexChanging="gvTours_PageIndexChanging"
        OnRowEditing="gvTours_RowEditing"
        OnRowCancelingEdit="gvTours_RowCancelingEdit"
        OnRowUpdating="gvTours_RowUpdating"
        OnRowDeleting="gvTours_RowDeleting"
        OnRowDataBound="gvTours_RowDataBound">

        <Columns>
            <asp:BoundField DataField="TenTour" HeaderText="Tên tour" ReadOnly="true" />

            <asp:TemplateField HeaderText="Hình">
                <ItemTemplate>
                    <img alt="tour"
                         style="width: 160px; height: 80px; object-fit: cover"
                         src='<%# ResolveUrl("~/Hinh_Tour/" + (string.IsNullOrWhiteSpace(Eval("Hinh") as string) ? "no_image.jpg" : Eval("Hinh"))) %>' />
                </ItemTemplate>
            </asp:TemplateField>

            <asp:TemplateField HeaderText="Đơn giá">
                <ItemTemplate>
                    <%# string.Format("{0:N0} đồng", Eval("Dongia")) %>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox ID="txtDonGia" runat="server" CssClass="form-control" Text='<%# Bind("Dongia") %>' />
                </EditItemTemplate>
            </asp:TemplateField>

            <asp:TemplateField HeaderText="Số ngày">
                <ItemTemplate>
                    <%# Eval("SoNgay") %>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox ID="txtSoNgay" runat="server" CssClass="form-control" Text='<%# Bind("SoNgay") %>' />
                </EditItemTemplate>
            </asp:TemplateField>

            <asp:TemplateField HeaderText="Thao tác">
                <ItemStyle Width="180px" />
                <ItemTemplate>
                    <asp:LinkButton ID="btnSua" runat="server"
                        CssClass="btn btn-sm btn-success"
                        CommandName="Edit"
                        Text="Sửa" />
                    <asp:LinkButton ID="btnXoa" runat="server"
                        CssClass="btn btn-sm btn-danger ml-1"
                        CommandName="Delete"
                        Text="Xóa" />
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:LinkButton ID="btnUpdate" runat="server"
                        CssClass="btn btn-sm btn-success"
                        CommandName="Update"
                        Text="Update" />
                    <asp:LinkButton ID="btnCancel" runat="server"
                        CssClass="btn btn-sm btn-secondary ml-1"
                        CommandName="Cancel"
                        Text="Cancel" />
                </EditItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>

</asp:Content>
