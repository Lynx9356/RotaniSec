using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace RotaniSec.AdminPanel
{
    public partial class KullaniciTurListele : System.Web.UI.Page
    {
        DataModel dm = new DataModel();
        protected void Page_Load(object sender, EventArgs e)
        {
            lv_kullaniciTur.DataSource = dm.KullanıcıTurListele();
            lv_kullaniciTur.DataBind();
        }
    }
}