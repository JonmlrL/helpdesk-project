using HelpDesk.Commands.Interface;
using HelpDesk.CustomExceptions;
using HelpDesk.Mappers;
using HelpDesk.Services.Database.Interface;
using System;
using System.Web.UI.WebControls;

namespace HelpDesk.Commands.Implementation.Stock.Commands
{
    public class FillDeviceDropdownStockCommand : ICommand<string>
    {
        private readonly IDatabase _database;
        private string command = string.Empty;
        private readonly DropDownList _list;
        private readonly string _field;

        public FillDeviceDropdownStockCommand(IDatabase database, DropDownList list, string field)
        {
            _database = database;
            _list = list;
            _field = field;
        }


        public void Execute(string entity)
        {
            try
            {
                command = "select * from TIPOEQUIPO where LOWER(Nombre) <> LOWER('Tablet') and LOWER(Nombre) <> LOWER('Monitor') and LOWER(Nombre) <> LOWER('Teléfono') and LOWER(Nombre) <> LOWER('Desktop') and LOWER(Nombre) <> LOWER('laptop') ";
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