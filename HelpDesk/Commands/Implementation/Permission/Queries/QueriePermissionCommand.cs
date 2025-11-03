using HelpDesk.BussinessLogic;
using HelpDesk.Commands.Interface;
using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Mappers;
using HelpDesk.Services.Database.Interface;
using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;

namespace HelpDesk.Commands.Implementation.Permission.Queries
{
    public class QueriePermissionCommand : ICommandQueries<List<PermisoEntity>>
    {
        private IDatabase _database;
        private string command = string.Empty;

        public QueriePermissionCommand(IDatabase database)
        {
            _database = database;
        }


        List<PermisoEntity> ICommandQueries<List<PermisoEntity>>.Execute()
        {
            try
            {
                command = "select p.Id as IdPermiso, p.Descripcion as DescripP, IdSistema, s.Descripcion as DescripS " +
                    "from permiso p, sistema s where p.IdSistema = s.Id and s.Descripcion = 'HelpDesk' ";
                var result = _database.select(command, "permiso");

                return PermissionMapper.TableToList(result);
            }
            catch(Exception)
            {
                throw new CustomException("Disculpe ha ocurrido un error conectando con el servidor, intente más tarde");
            }
        }
    }
}