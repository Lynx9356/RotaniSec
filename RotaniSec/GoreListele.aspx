<%@ Page Title="" Language="C#" MasterPageFile="~/UserMaster.Master" AutoEventWireup="true" CodeBehind="GoreListele.aspx.cs" Inherits="RotaniSec.GoreListele" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="card">
        <asp:Repeater ID="rp_yerler" runat="server">
            <ItemTemplate>
                <a href='DetaySayfasi.aspx?yid=<%# Eval("ID") %>'>
                    <div class="cardContent">
                        <div class="cardFoto">
                            <img src='../Foto/<%# Eval("Foto")%>' />
                        </div>
                        <div class="cardTitle">
                            <label>Yer Adı:<%# Eval("Isim") %></label>
                            <br />
                            <label>Kategorisi:<%# Eval("KategoriStr") %></label>
                            <br />
                            <label>Bulunduğu İl:<%# Eval("IlStr") %></label>
                        </div>
                        <div class="ozet">
                            <b>Yer Hakkında Özet Bilgi:</b>
                            <br />
                            <%# Eval("Ozet") %>
                        </div>
                    </div>
                </a>
            </ItemTemplate>
        </asp:Repeater>
    </div>
</asp:Content>
