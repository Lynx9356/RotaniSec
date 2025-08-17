<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPanel/AdminMaster.Master" AutoEventWireup="true" CodeBehind="YerleriListele.aspx.cs" Inherits="RotaniSec.AdminPanel.YerleriListele" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h3>Yerler Listesi</h3>
    <div>
        <asp:ListView ID="lv_yerler" runat="server" OnItemCommand="lv_yerler_ItemCommand">
            <LayoutTemplate>
                <table class="tablo" cellpadding="0" cellspacing="0" border="1">
                    <thead>
                        <tr>
                            <th>Yer Resmi</th>
                            <th>Yer No</th>
                            <th>Yer İsmi</th>
                            <th>Yer Kategorisi</th>
                            <th>Yerin Bulunduğu İl</th>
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
                    <td><%# Eval("KategoriStr")%></td>
                    <td><%# Eval("IlStr")%></td>
                    <td><%# Eval("DurumStr")%></td>
                    <td style="padding: 10px">
                        <asp:LinkButton ID="lbtn_durumDegis" runat="server" CommandName="Degis" CommandArgument='<%# Eval("ID")%>' CssClass="DegisButon">Durum Değiştir</asp:LinkButton>
                        <a href='YerDüzenle.aspx?yerid=<%# Eval("ID")%>'>Düzenle</a>
                    </td>
                </tr>
            </ItemTemplate>
        </asp:ListView>
    </div>
</asp:Content>
