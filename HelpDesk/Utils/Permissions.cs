using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI.HtmlControls;

namespace HelpDesk.Utils
{
    public static class Permissions
    {
        public static void ResolvePermissions(HtmlGenericControl sistem, HtmlGenericControl device, string permissions, HtmlGenericControl request)
        {
            if (!permissions.Contains("sistema"))
                sistem.Style["display"] = "none";
            if (!permissions.Contains("sistema"))
                device.Style["display"] = "none";
            if (!permissions.Contains("asignaciones"))
                request.Style["display"] = "none";
        }
    }
}