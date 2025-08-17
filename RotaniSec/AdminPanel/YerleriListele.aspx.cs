using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace RotaniSec.AdminPanel
{
    public partial class YerleriListele : System.Web.UI.Page
    {
        DataModel dm = new DataModel();
        protected void Page_Load(object sender, EventArgs e)
        {
            lv_yerler.DataSource = dm.YerListele();
            lv_yerler.DataBind();
        }

        protected void lv_yerler_ItemCommand(object sender, ListViewCommandEventArgs e)
        {
            if (e.CommandName == "Degis")
            {
                int id = Convert.ToInt32(e.CommandArgument);
                dm.YerDurumGetir(id);
            }
            lv_yerler.DataSource = dm.YerListele();
            lv_yerler.DataBind();
        }
    }
}