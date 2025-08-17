<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPanel/AdminMaster.Master" AutoEventWireup="true" CodeBehind="KategoriListele.aspx.cs" Inherits="RotaniSec.AdminPanel.KategoriListele" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h3>Kategori Listesi</h3>
    <div>
        <asp:ListView ID="lv_kategori" runat="server" OnItemCommand="lv_kategori_ItemCommand">
            <LayoutTemplate>
                <table class="tablo" cellpadding="0" cellspacing="0" border="1">
                    <thead>
                        <tr>
                            <th>Kategori Resmi</th>
                            <th>kategori No</th>
                            <th>Kategori Adı</th>
                            <th>Durum</th>
                            <th>Seçenekler</th>
                        </tr>
                    </thead>
                    <tbody>
                        <asp:PlaceHolder ID="ItemPlaceHolder" runat="server" />
                    </tbody>
                </table>
            </LayoutTemplate>
            <ItemTemplate>
                <tr>
                    <td>
                        <img src="../Foto/<%# Eval("Foto")%>" alt="Alternate Text" width="50" />
                    </td>
                    <td><%# Eval("ID")%></td>
                    <td><%# Eval("Isim")%></td>
                    <td><%# Eval("DurumStr")%></td>
                    <td>
                        <asp:LinkButton ID="lbtn_durumDegis" runat="server" CommandName="Degis" CommandArgument='<%# Eval("ID")%>' CssClass="DegisButon">Durum Değiştir</asp:LinkButton>
                        <a href='KategoriDüzenle.aspx?kategoriid=<%# Eval("ID")%>'>Düzenle</a>
                    </td>
                </tr>
            </ItemTemplate>
        </asp:ListView>
    </div>
</asp:Content>
