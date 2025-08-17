using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace RotaniSec.AdminPanel
{
    public partial class KategoriDüzenle : System.Web.UI.Page
    {
        DataModel dm = new DataModel();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.QueryString.Count != 0)
            {
                if (!IsPostBack)
                {
                    int id = Convert.ToInt32(Request.QueryString["kategoriid"]);
                    Kategoriler k = dm.KategoriGetir(id);
                    if (k != null && k.Isim != null)
                    {
                        tb_isim.Text = k.Isim;
                        img_resim.ImageUrl = "~/Foto/" + k.Foto;
                    }
                    else
                    {
                        Response.Redirect("KategoriListele.aspx");
                    }
                }
            }
            else
            {
                Response.Redirect("KategoriListele.aspx");
            }
        }

        protected void lbtn_duzenle_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(tb_isim.Text.Trim()))
            {
                int id = Convert.ToInt32(Request.QueryString["kategoriid"]);
                Kategoriler k = dm.KategoriGetir(id);
                k.Isim = tb_isim.Text.Trim();
                if (fu_resim.HasFile)
                {
                    FileInfo fi = new FileInfo(fu_resim.FileName);
                    if (fi.Extension == ".jpeg" || fi.Extension == ".png" || fi.Extension == ".jpg")
                    {
                        string uzantı = fi.Extension;
                        string isim = Guid.NewGuid().ToString();
                        k.Foto = isim + uzantı;
                        fu_resim.SaveAs(Server.MapPath("~/Foto/" + isim + uzantı));
                        if (dm.KategoriGuncelle(k))
                        {
                            pnl_basarili.Visible = true;
                            pnl_basarisiz.Visible = false;
                            tb_isim.Text = "";
                        }
                        else
                        {
                            pnl_basarili.Visible = false;
                            pnl_basarisiz.Visible = true;
                            lbl_basarisiz.Text = "Kategori Ekleme Başarısız Olmuştur";
                        }
                    }
                    else
                    {
                        pnl_basarili.Visible = false;
                        pnl_basarisiz.Visible = true;
                        lbl_basarisiz.Text = "Resim Uzantısı .jpeg veya .png veya .jpg Olmalıdır";
                    }
                }
                else
                {
                    if (dm.KategoriGuncelle(k))
                    {
                        pnl_basarili.Visible = true;
                        pnl_basarisiz.Visible = false;
                        tb_isim.Text = "";
                    }
                    else
                    {
                        pnl_basarili.Visible = false;
                        pnl_basarisiz.Visible = true;
                        lbl_basarisiz.Text = "Kategori Ekleme Başarısız Olmuştur";
                    }
                }
            }
            else
            {
                pnl_basarili.Visible = false;
                pnl_basarisiz.Visible = true;
                lbl_basarisiz.Text = "Kategori İsmi Boş Bırakılamaz";
            }
        }
    }
}