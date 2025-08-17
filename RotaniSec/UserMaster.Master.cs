using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace RotaniSec
{
    public partial class UserMaster : System.Web.UI.MasterPage
    {
        DataModel dm = new DataModel();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["kullanici"] != null)
            {
                pnl_girisYok.Visible = false;
                pnl_girisVar.Visible = true;
                Kullanicilar k = (Kullanicilar)Session["kullanici"];
                lbl_kullaniciadi.Text = k.KullaniciAdi + " " + "||" + " " + k.KullaniciTurStr;
            }
            else
            {
                pnl_girisYok.Visible = true;
                pnl_girisVar.Visible = false;
            }
            rp_menu.DataSource = dm.AktifIlListele();
            rp_menu.DataBind();
            Session["type"] = "il";
        }

        protected void lbtn_sehir_Click(object sender, EventArgs e)
        {
            rp_menu.DataSource = dm.AktifIlListele();
            rp_menu.DataBind();
            Session["type"] = "il";
        }

        protected void lbtn_kategori_Click(object sender, EventArgs e)
        {
            rp_menu.DataSource = dm.AktifKategoriListele();
            rp_menu.DataBind();
            Session["type"] = "kategori";
        }

        protected void lbtn_cikis_Click(object sender, EventArgs e)
        {
            Session["kullanici"] = null;
            Response.Redirect("Default.aspx");
        }
    }
}