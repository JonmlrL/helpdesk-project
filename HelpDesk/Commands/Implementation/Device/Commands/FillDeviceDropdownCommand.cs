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
    public class FillDeviceDropdownCommand : ICommand<string>
    {
        private readonly IDatabase _database;
        private string command = string.Empty;
        private readonly CheckBoxList _list;
        private readonly string _field;

        public FillDeviceDropdownCommand(IDatabase database, CheckBoxList list, string field)
        {
            _database = database;
            _list = list;
            _field = field;
        }


        public void Execute(string entity)
        {
            try
            {
                command = "select * from equipo e, TIPOEQUIPO where Id = TipoEquipo and e.estado = " + (int)EstatusEquipo.Disponible+"";
                var result = _database.select(command, "Equipo");
                if(result.Tables[0].Rows.Count > 0)
                {
                    _list.DataSource = DeviceMapper.TableToListUnit(result);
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