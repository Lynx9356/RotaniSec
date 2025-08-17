using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace RotaniSec.AdminPanel
{
    public partial class KategoriListele : System.Web.UI.Page
    {
        DataModel dm = new DataModel();
        protected void Page_Load(object sender, EventArgs e)
        {
            ListeDoldur();
        }

        protected void lv_kategori_ItemCommand(object sender, ListViewCommandEventArgs e)
        {
            if (e.CommandName == "Degis")
            {
                int id = Convert.ToInt32(e.CommandArgument);
                dm.KategoriDurumDegis(id);
            }
            ListeDoldur();
        }
        public void ListeDoldur()
        {
            lv_kategori.DataSource = dm.KategoriListele();
            lv_kategori.DataBind();
        }
    }
}