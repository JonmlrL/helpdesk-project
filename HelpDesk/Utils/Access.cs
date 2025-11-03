using HelpDesk.Mappers;
using HelpDesk.Services.Database.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HelpDesk.Utils
{
    public class Access
    {
        private readonly IDatabase database;
        private string command = string.Empty;
        private List<string> errores = new List<string>();

        public Access(IDatabase _database)
        {
            database = _database;
        }

        /// <summary>
        ///   arregla en un string todos los accesos ddel usuario
        /// </summary>
        /// <remarks>
        ///         - username: nombre de usuario de la persona que realizo login
        /// </remarks>
        /// <returns>
        ///     ## Success
        ///         Retorna los permisos
        ///     ## Failed
        ///         
        /// </returns>
        /// 
        public string SetAccess(string username)
        {
            command = "select p.Descripcion as permiso, t.descripcion as tipo, a.acceso  from usuario u, TIPOUSUARIO t, Permiso p, Acceso a " +
           "where LOWER(u.Username) = LOWER('" + username + "') and u.IdTipoUsuario = t.Id " +
           "and t.Id = a.IdTipoUsuario " +
           "and a.IdPermiso = p.Id " +
           "and p.IdSistema = 2 and a.acceso = 1 ";
            var result = database.select(command, "usuario");
            var listaccesos = AccessMapper.TableToList(result);
            foreach (var error in listaccesos)
            {
                errores.Add(error.Permiso.Descripcion);
            }
            return String.Join(", ", errores);
        }
    }
}