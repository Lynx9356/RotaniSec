<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPanel/AdminMaster.Master" AutoEventWireup="true" CodeBehind="YerDüzenle.aspx.cs" Inherits="RotaniSec.AdminPanel.YerDüzenle" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div>
        <h3 style="margin: 30px 270px 0 0">Yer Düzenle</h3>
        <div>
            <div>
                <asp:Panel ID="pnl_basarili" runat="server" CssClass="basarili" Visible="false">
                    Yer Düzenleme Başarılı
                </asp:Panel>
                <asp:Panel ID="pnl_basarisiz" runat="server" CssClass="basarisiz" Visible="false">
                    <asp:Label ID="lbl_basarisiz" runat="server"></asp:Label>
                </asp:Panel>
            </div>
            <div style="float: left; width: 50%">
                <div class="row" style="margin: 10px 0 0 115px">
                    <label>İsim</label>
                    <asp:TextBox ID="tb_isim" runat="server" CssClass="inputBox"></asp:TextBox>
                </div>
                <div class="row" style="margin: 10px 0 0 115px">
                    <label>Yerin Bulunduğu Kategori</label>
                    <asp:DropDownList ID="ddl_kategori" runat="server" CssClass="inputBox" AppendDataBoundItems="true">
                        <asp:ListItem Text="Seçiniz" Value="0"></asp:ListItem>
                    </asp:DropDownList>
                    <br />
                    <br />
                    <label>Yerin Bulunduğu İl</label>
                    <asp:DropDownList ID="ddl_il" runat="server" CssClass="inputBox" AppendDataBoundItems="true">
                        <asp:ListItem Text="Seçiniz" Value="0"></asp:ListItem>
                    </asp:DropDownList>
                </div>
            </div>
            <div style="float: left; width: 50%">
                <label>Özet</label>
                <asp:TextBox ID="tb_özet" runat="server" CssClass="inputBox" TextMode="MultiLine"></asp:TextBox>
            </div>
            <br />
            <div style="margin: 30px 0 0 115px">
                <label>Detay</label>
                <asp:TextBox ID="tb_detay" runat="server" CssClass="inputBox" TextMode="MultiLine"></asp:TextBox>
            </div>
            <br />
            <div style="margin: 30px 0 0 115px">
                <label>Resim</label>
                <asp:FileUpload ID="fu_resim" runat="server" />
            </div>
            <br />
            <div style="margin: 30px 0 0 115px">
                <asp:Image ID="img_resim" runat="server" Width="100" />
            </div>
            <div style="text-align: center; width: 50%; margin: 15px 0 0 165px">
                <asp:LinkButton ID="lbtn_duzenle" Text="Yer Düzenle" runat="server" CssClass="ekleButon" OnClick="lbtn_duzenle_Click"></asp:LinkButton>
            </div>
        </div>
    </div>
</asp:Content>
