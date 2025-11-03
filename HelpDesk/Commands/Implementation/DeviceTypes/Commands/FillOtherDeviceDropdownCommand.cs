using HelpDesk.Commands.Interface;
using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Mappers;
using HelpDesk.Services.Database.Interface;
using System;
using System.Web.UI.WebControls;

namespace HelpDesk.Commands.Implementation.DeviceType.Commands
{
    public class FillOtherDeviceDropdownCommand : ICommand<string>
    {
        private readonly IDatabase _database;
        private string command = string.Empty;
        private readonly DropDownList _list;
        private readonly string _field;

        public FillOtherDeviceDropdownCommand(IDatabase database, DropDownList list, string field)
        {
            _database = database;
            _list = list;
            _field = field;
        }


        public void Execute(string entity)
        {
            try
            {
                command = "select * from TIPOEQUIPO where LOWER(Nombre) = LOWER('Tablet') or LOWER(Nombre) = LOWER('Monitor') or LOWER(Nombre) = LOWER('Teléfono')";
                var result = _database.select(command, "TIPOEQUIPO");
                _list.DataSource = DeviceTypeMapper.TableToListUnic(result);
                _list.DataTextField = _field;
                _list.DataValueField = _field;
                _list.DataBind();
            }
            catch (Exception)
            {
                throw new CustomException("Disculpe ha ocurrido un error conectando con el servidor, intente más tarde");
            }
        }
    }
}