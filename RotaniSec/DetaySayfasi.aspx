<%@ Page Title="" Language="C#" MasterPageFile="~/UserMaster.Master" AutoEventWireup="true" CodeBehind="DetaySayfasi.aspx.cs" Inherits="RotaniSec.DetaySayfasi" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="detayPage">
        <div class="detayHeader">
            <div class="detayFoto">
                <asp:Image ID="img_resim" runat="server" />
            </div>
            <div class="detayContent">
                <h3>
                    <asp:Literal ID="ltrl_isim" runat="server" />
                </h3>
                <p>
                    <asp:Literal ID="ltrl_detay" runat="server" />
                </p>
            </div>
        </div>
        <div class="detayFooter">
            <asp:Panel ID="pnl_yorumYapma" runat="server">
                Yorum Yapmak İçin Öncelikle 
                <asp:LinkButton ID="lbtn_girisYonlendirme" runat="server" OnClick="lbtn_girisYonlendirme_Click">Üye Girişi Yapınız</asp:LinkButton>
            </asp:Panel>
            <asp:Panel ID="pnl_yorumYap" runat="server">
                <asp:TextBox ID="tb_yorum" runat="server" TextMode="MultiLine" />
                <asp:LinkButton ID="lbtn_yorumEkle" runat="server" OnClick="lbtn_yorumEkle_Click">Yorum Yap</asp:LinkButton>
            </asp:Panel>
            <div class="tumYorumlar">
                <asp:Repeater ID="rp_yorum" runat="server">
                    <ItemTemplate>
                        <div class="yorum">
                            Yorum Yapan: 
                        <label><%# Eval("KullaniciStr") %></label>
                            <br />
                            <%# Eval("Icerik") %>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
        </div>
    </div>
</asp:Content>
