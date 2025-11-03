using HelpDesk.Commands.Interface;
using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Enums;
using HelpDesk.Mappers;
using HelpDesk.Services.Database.Interface;
using System;
using System.Web.UI.WebControls;

namespace HelpDesk.Commands.Implementation.Device.Commands
{
    public class FillDeviceListBoxCommand : ICommand<string>
    {
        private readonly IDatabase _database;
        private string command = string.Empty;
        private readonly CheckBoxList _list;
        private readonly string _field;

        public FillDeviceListBoxCommand(IDatabase database, CheckBoxList list, string field)
        {
            _database = database;
            _list = list;
            _field = field;
        }


        public void Execute(string entity)
        {
            try
            {
                command = "select * from TIPOEQUIPO";
                var result = _database.select(command, "TIPOEQUIPO");
                if (result.Tables[0].Rows.Count > 0)
                {
                    _list.DataSource = DeviceTypeMapper.TableToListUnic(result);
                    _list.DataTextField = _field;
                    _list.DataValueField = _field;
                    _list.DataBind();
                }
               
            }
            catch (Exception)
            {
                throw new CustomException("Disculpe ha ocurrido un error conectando con el servidor, intente más tarde");
            }
        }
    }
}