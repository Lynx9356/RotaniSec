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
    public partial class İlEkle : System.Web.UI.Page
    {
        DataModel dm = new DataModel();
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void lbtn_ekle_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(tb_isim.Text.Trim()))
            {
                if (dm.VeriKontrol("Iller", "Isim", tb_isim.Text.Trim()))
                {
                    Iller ı = new Iller();
                    ı.Isim = tb_isim.Text.Trim();
                    ı.Durum = cb_durum.Checked;
                    if (fu_resim.HasFile)
                    {
                        FileInfo fi = new FileInfo(fu_resim.FileName);
                        if (fi.Extension == ".jpeg" || fi.Extension == ".png" || fi.Extension == ".jpg")
                        {
                            string uzantı = fi.Extension;
                            string isim = Guid.NewGuid().ToString();
                            ı.Foto = isim + uzantı;
                            fu_resim.SaveAs(Server.MapPath("-/Foto/" + isim + uzantı));
                            if (dm.IlEkle(ı))
                            {
                                pnl_basarili.Visible = true;
                                pnl_basarisiz.Visible = false;
                                tb_isim.Text = "";
                            }
                            else
                            {
                                pnl_basarili.Visible = false;
                                pnl_basarisiz.Visible = true;
                                lbl_basarisiz.Text = "İl Ekleme Başarısız Olmuştur";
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
                        ı.Foto = "none.png";
                        if (dm.IlEkle(ı))
                        {
                            pnl_basarili.Visible = true;
                            pnl_basarisiz.Visible = false;
                            tb_isim.Text = "";
                        }
                        else
                        {
                            pnl_basarili.Visible = false;
                            pnl_basarisiz.Visible = true;
                            lbl_basarisiz.Text = "İl Ekleme Başarısız Olmuştur";
                        }
                    }
                }
                else
                {
                    pnl_basarili.Visible = false;
                    pnl_basarisiz.Visible = true;
                    lbl_basarisiz.Text = "İl Daha Önce Eklenmiştir";
                }
            }
            else
            {
                pnl_basarili.Visible = false;
                pnl_basarisiz.Visible = true;
                lbl_basarisiz.Text = "İl İsmi Boş Bırakılamaz";
            }
        }
    }
}