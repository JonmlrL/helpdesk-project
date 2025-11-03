using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Mappers;
using HelpDesk.Services.Database.Interface;
using System;

namespace HelpDesk.BussinessLogic
{
    public class DeviceLogic
    {
        private readonly IDatabase _database;
        private string command = string.Empty;

        public DeviceLogic(IDatabase database)
        {
            _database = database;
        }

        public void ValidateAdd(EquipoEntity entity)
        {
            try
            {
                command = "select * from equipo where serial = '"+entity.Serial+"'";

                var result = _database.select(command, "equipo");

                if (result.Tables[0].Rows.Count > 0)
                {
                    throw new CustomException("Disculpe ya existe un equipo con ese serial asignado");
                }
            }
            catch (CustomException ex)
            {
                throw new CustomException(ex._errorMessage);
            }
            catch (Exception)
            {
                throw new CustomException("Disculpe ha ocurrido un error conectando con el servidor, intente más tarde");
            }
        }

        public void ValidateChangeEstatus(EquipoEntity entity)
        {
            try
            {
                command = "select * from asignacion where serial = '"+entity.Serial+"' and estatus = 1";

                var result = _database.select(command, "asignacion");

                if (result.Tables[0].Rows.Count > 0)
                {
                    throw new CustomException("Disculpe existe una asignación activa de ese equipo");
                }
            }
            catch (CustomException ex)
            {
                throw new CustomException(ex._errorMessage);
            }
            catch (Exception)
            {
                throw new CustomException("Disculpe ha ocurrido un error conectando con el servidor, intente más tarde");
            }
        }
    }
}