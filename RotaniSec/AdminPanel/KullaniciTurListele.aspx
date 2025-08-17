<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPanel/AdminMaster.Master" AutoEventWireup="true" CodeBehind="KullaniciTurListele.aspx.cs" Inherits="RotaniSec.AdminPanel.KullaniciTurListele" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h3>Kullanıcı Tür Listesi</h3>
    <div>
        <asp:ListView ID="lv_kullaniciTur" runat="server">
            <LayoutTemplate>
                <table class="tablo" cellpadding="0" cellspacing="0" border="1">
                    <thead>
                        <tr>
                            <th>Kullanıcı Tür No / </th>
                            <th>Kullanıcı Tür Adı</th>
                        </tr>
                    </thead>
                    <tbody>
                        <asp:PlaceHolder ID="ItemPlaceHolder" runat="server" />
                    </tbody>
                </table>
            </LayoutTemplate>
            <ItemTemplate>
                <tr>
                    <td><%# Eval("ID")%></td>
                    <td><%# Eval("Isim")%></td>
                </tr>
            </ItemTemplate>
        </asp:ListView>
    </div>
</asp:Content>
