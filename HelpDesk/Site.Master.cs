using HelpDesk.Entities;
using HelpDesk.Utils;
using System;
using System.Web.UI;

namespace HelpDesk
{
    public partial class SiteMaster : MasterPage
    {
        private string permissions;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["User"] is null || Session["Permiso"] is null)
            {
                Response.Redirect("~/Default.aspx");
            }

            txtUsername.Text = (string)Session["User"];
            txtTipo.Text = (string)Session["Tipo"];
            permissions = (string)Session["Permiso"];
            Permissions.ResolvePermissions(sistema, equipo, permissions, solicitudes);
        }

        protected void LogOut(object sender, EventArgs e)
        {
            Session["User"] = null;
            Session["Tipo"] = null;
            Session["Permiso"] = null;
            Response.Redirect("~/Default.aspx");
        }
    }
}