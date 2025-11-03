using HelpDesk.Commands.Interface;
using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Mappers;
using HelpDesk.Services.Database.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;

namespace HelpDesk.Commands.Implementation.Access.Commands
{
    public class FillDropdownCommand : ICommand<AccesoEntity>
    {
        private readonly IDatabase _database;
        private string command = string.Empty;
        private readonly DropDownList _listTipo;
        private readonly DropDownList _listPermiso;

        public FillDropdownCommand(IDatabase database, DropDownList listTipo, DropDownList listPermiso)
        {
            _database = database;
            _listTipo = listTipo;
            _listPermiso = listPermiso;
        }


        public void Execute(AccesoEntity entity)
        {
            try
            {
                command = "select * from TipoUsuario";
                var result = _database.select(command, "TipoUsuario");
                _listTipo.DataSource = TipoUsuarioMapper.TableToListTipoUsuario(result);
                _listTipo.DataTextField = "Descripcion";
                _listTipo.DataValueField = "Descripcion";
                _listTipo.DataBind();


                command = "select p.Id as IdPermiso, p.Descripcion as DescripP, IdSistema, s.Descripcion as DescripS " +
                    "from permiso p, sistema s where p.IdSistema = s.Id and s.Descripcion = 'HelpDesk'";
                result = _database.select(command, "permiso");
                _listPermiso.DataSource = PermissionMapper.TableToList(result);
                _listPermiso.DataTextField = "Descripcion";
                _listPermiso.DataValueField = "Descripcion";
                _listPermiso.DataBind();
            }
            catch (Exception)
            {
                throw new CustomException("Disculpe ha ocurrido un error conectando con el servidor, intente más tarde");
            }
        }
    }
}