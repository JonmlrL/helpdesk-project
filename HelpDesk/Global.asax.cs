using HelpDesk.Config;
using HelpDesk.Services.Database.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Optimization;
using System.Web.Routing;
using System.Web.Security;
using System.Web.SessionState;

namespace HelpDesk
{
    public class Global : HttpApplication
    {
        void Application_Start(object sender, EventArgs e)
        {
            // Código que se ejecuta al iniciar la aplicación
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
            DependencyConfig.RegisterDependencies();


            var database = DependencyConfig.Resolve<IDatabase>();
            var command = "select valor from parametro where nombre = 'Ruta Archivo' and IdSistema = 2";
            var resultRuta = database.select(command, "parametro");
            Application["Ruta"] = resultRuta.Tables[0].Rows[0].ItemArray[0].ToString();

        }
    }
}