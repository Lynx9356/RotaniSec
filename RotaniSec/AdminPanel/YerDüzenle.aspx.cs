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
    public partial class YerDüzenle : System.Web.UI.Page
    {
        DataModel dm = new DataModel();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.QueryString.Count != 0)
            {
                if (!IsPostBack)
                {
                    ddl_kategori.DataTextField = "Isim";
                    ddl_kategori.DataValueField = "ID";
                    ddl_kategori.DataSource = dm.KategoriListele();
                    ddl_kategori.DataBind();

                    ddl_il.DataTextField = "Isim";
                    ddl_il.DataValueField = "ID";
                    ddl_il.DataSource = dm.IlListele();
                    ddl_il.DataBind();

                    int id = Convert.ToInt32(Request.QueryString["yerid"]);
                    Yerler y = dm.YerGetir(id);
                    tb_isim.Text = y.Isim;
                    tb_özet.Text = y.Ozet;
                    tb_detay.Text = y.Detay;
                    ddl_kategori.SelectedValue = y.KategoriID.ToString();
                    ddl_il.SelectedValue = y.IlID.ToString();
                    img_resim.ImageUrl = "~/Foto/" + y.Foto;
                }
            }
            else
            {
                Response.Redirect("YerleriListele.aspx");
            }

        }

        protected void lbtn_duzenle_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(Request.QueryString["yerid"]);
            Yerler y = dm.YerGetir(id);
            y.Isim = tb_isim.Text;
            y.Ozet = tb_özet.Text;
            y.Detay = tb_detay.Text;
            y.KategoriID = Convert.ToInt32(ddl_kategori.SelectedItem.Value);
            y.IlID = Convert.ToInt32(ddl_il.SelectedItem.Value);
            if (fu_resim.HasFile)
            {
                FileInfo fi = new FileInfo(fu_resim.FileName);
                if (fi.Extension == ".jpeg" || fi.Extension == ".png" || fi.Extension == ".jpg")
                {
                    string uzantı = fi.Extension;
                    string isim = Guid.NewGuid().ToString();
                    y.Foto = isim + uzantı;
                    fu_resim.SaveAs(Server.MapPath("-/Foto/" + isim + uzantı));
                    if (dm.YerGuncelle(y))
                    {
                        pnl_basarili.Visible = true;
                        pnl_basarisiz.Visible = false;
                        tb_isim.Text = "";
                        tb_özet.Text = "";
                        tb_detay.Text = "";
                        ddl_kategori.SelectedValue = "0";
                        ddl_il.SelectedValue = "0";
                    }
                    else
                    {
                        pnl_basarili.Visible = false;
                        pnl_basarisiz.Visible = true;
                        lbl_basarisiz.Text = "Yer Ekleme Başarısız Olmuştur";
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
                if (dm.YerGuncelle(y))
                {
                    pnl_basarili.Visible = true;
                    pnl_basarisiz.Visible = false;
                    tb_isim.Text = "";
                    tb_özet.Text = "";
                    tb_detay.Text = "";
                    ddl_kategori.SelectedValue = "0";
                    ddl_il.SelectedValue = "0";
                }
                else
                {
                    pnl_basarili.Visible = false;
                    pnl_basarisiz.Visible = true;
                    lbl_basarisiz.Text = "Yer Ekleme Başarısız Olmuştur";
                }
            }

        }
    }
}