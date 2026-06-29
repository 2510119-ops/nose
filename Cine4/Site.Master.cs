using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Cine4
{
    public partial class SiteMaster : MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                string path = Request.Url.AbsolutePath ?? string.Empty;
                // Hide header/footer on the seat selection page
                if (path.EndsWith("/SeleccionAsientos.aspx", StringComparison.OrdinalIgnoreCase) || path.EndsWith("SeleccionAsientos.aspx", StringComparison.OrdinalIgnoreCase))
                {
                    if (headerContainer != null) headerContainer.Visible = false;
                    if (footerContainer != null) footerContainer.Visible = false;
                }
                else
                {
                    if (headerContainer != null) headerContainer.Visible = true;
                    if (footerContainer != null) footerContainer.Visible = true;
                }
            }
            catch { /* ignore */ }
        }
    }
}