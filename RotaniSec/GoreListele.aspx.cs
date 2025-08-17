using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace RotaniSec
{
    public partial class GoreListele : System.Web.UI.Page
    {
        DataModel dm = new DataModel();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString.Count != 0)
                {
                    int id = Convert.ToInt32(Request.QueryString["id"]);

                    if (Session["type"].ToString() == "il")
                    {
                        rp_yerler.DataSource = dm.IleGoreAktifYerListele(id);
                        rp_yerler.DataBind();
                    }
                    else if (Session["type"].ToString() == "kategori")
                    {
                        rp_yerler.DataSource = dm.KategoriyeGoreAktifYerListele(id);
                        rp_yerler.DataBind();
                    }
                    else
                    {
                        Response.Redirect("Default.aspx");
                    }
                }
                else
                {
                    Response.Redirect("Default.aspx");
                }
            }
        }
    }
}