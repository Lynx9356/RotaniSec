<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="KayitOl.aspx.cs" Inherits="RotaniSec.KayitOl" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link href="Assets/CSS/KayitOl.css" rel="stylesheet" />
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div class="kayitOl">
            <div class="loginbox">
                <asp:Panel ID="pnl_basarisiz" runat="server" CssClass="basarisiz" Visible="false">
                    <asp:Label ID="lbl_basarisiz" runat="server"></asp:Label>
                </asp:Panel>
                <div style="margin-bottom: 10px" class="kullaniciAdi">
                    <label>İsim:</label>
                    <asp:TextBox ID="tb_isim" runat="server" CssClass="inputBox"></asp:TextBox>
                    <label>Soy İsim:</label>
                    <asp:TextBox ID="tb_soyisim" runat="server" CssClass="inputBox"></asp:TextBox>
                    <label>Kullanıcı Adı:</label>
                    <asp:TextBox ID="tb_kullaniciAdi" runat="server" />
                </div>
                <div class="sifre">
                    <label>Şifre:</label>
                    <asp:TextBox ID="tb_sifre" runat="server" TextMode="Password" />
                </div>
                <div class="girisButon">
                    <asp:LinkButton ID="lbtn_kayit" runat="server" OnClick="lbtn_kayit_Click">Kayıt Ol</asp:LinkButton>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
