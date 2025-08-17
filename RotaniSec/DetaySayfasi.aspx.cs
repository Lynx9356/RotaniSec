using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace RotaniSec
{
    public partial class DetaySayfasi : System.Web.UI.Page
    {
        DataModel dm = new DataModel();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString.Count != 0)
                {
                    int id = Convert.ToInt32(Request.QueryString["yid"]);
                    Yerler yer = dm.YerGetir(id);
                    img_resim.ImageUrl = "Foto/" + yer.Foto;
                    ltrl_isim.Text = yer.Isim;
                    ltrl_detay.Text = yer.Detay;
                    rp_yorum.DataSource = dm.YorumListele(true,id);
                    rp_yorum.DataBind();
                    if (Session["kullanici"] == null)
                    {
                        pnl_yorumYap.Visible = false;
                        pnl_yorumYapma.Visible = true;
                    }
                    else
                    {
                        pnl_yorumYap.Visible = true;
                        pnl_yorumYapma.Visible = false;
                    }
                }
                else
                {
                    Response.Redirect("Default.aspx");
                }
            }
        }

        protected void lbtn_girisYonlendirme_Click(object sender, EventArgs e)
        {
            Session["link"] = "DetaySayfasi.aspx?yid=" + Request.QueryString["yid"];
            Response.Redirect("UserLogin.aspx");
        }

        protected void lbtn_yorumEkle_Click(object sender, EventArgs e)
        {
            Kullanicilar kul = (Kullanicilar)Session["kullanici"];
            Yorumlar yor = new Yorumlar();
            yor.KullaniciID = kul.ID;
            yor.YerID = Convert.ToInt32(Request.QueryString["yid"]);
            yor.Icerik = tb_yorum.Text;
            yor.Durum = true;
            if (dm.YorumEkle(yor))
            {
                rp_yorum.DataSource = dm.YorumListele(true,yor.YerID);
                rp_yorum.DataBind();
                tb_yorum.Text = "";
            }
        }
    }
}