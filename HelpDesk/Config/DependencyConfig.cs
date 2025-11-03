using HelpDesk.Services.Database.Implementation;
using HelpDesk.Services.Database.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Unity;

namespace HelpDesk.Config
{
    public static class DependencyConfig
    {
        /// <summary>
        ///   Registra todas las dependencias
        /// </summary>
        /// <remarks>
        ///        
        /// </remarks>
        /// <returns>
        ///     ## Success
        ///         -
        ///     ## Failed
        ///         -
        /// </returns>
        ///
        public static void RegisterDependencies()
        {
            var container = new UnityContainer();

            container.RegisterType<IDatabase, SQLServerDatabase>();

            HttpContext.Current.Application["UnityContainer"] = container;
        }


        /// <summary>
        ///   Resuleve todas las dependencias, donde  el tipo genérico T será el servicio que se quiera obtener
        /// </summary>
        /// <remarks>
        ///        
        /// </remarks>
        /// <returns>
        ///     ## Success
        ///         T, el tipo del servicio que se resolvió
        ///     ## Failed
        ///         -
        /// </returns>
        ///
        public static T Resolve<T>()
        {
            var container = (UnityContainer)HttpContext.Current.Application["UnityContainer"];
            return container.Resolve<T>();
        }
    }
}