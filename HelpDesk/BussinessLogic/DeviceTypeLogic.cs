using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Enums;
using HelpDesk.Mappers;
using HelpDesk.Services.Database.Interface;
using System;

namespace HelpDesk.BussinessLogic
{
    public class DeviceTypeLogic
    {
        private readonly IDatabase _database;
        private string command = string.Empty;

        public DeviceTypeLogic(IDatabase database)
        {
            _database = database;
        }

        public void ValidateAdd(TipoEquipoEntity entity)
        {
            try
            {
                command = "select * from TIPOEQUIPO where LOWER(nombre) = LOWER('"+ entity .Nombre+ "') " +
                    "and LOWER(marca) = LOWER('"+entity.Marca+"')";

                var result = _database.select(command, "TIPOEQUIPO");

                if (result.Tables[0].Rows.Count > 0)
                {
                    throw new CustomException("Disculpe ya existe un tipo de equipo con ese nombre y marca");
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

        public int GetCod(TipoEquipoEntity entity)
        {
            try
            {
                command = "select * from TIPOEQUIPO where " +
                    "LOWER(Nombre) = LOWER('" + entity.Nombre + "') and LOWER(Marca) = LOWER('" + entity.Marca + "') ";

                var result = _database.select(command, "TIPOEQUIPO");

                if (result.Tables[0].Rows.Count == 0)
                {
                    throw new CustomException("Disculpe no existe un equipo con esa combinacion de nombre y marca");
                }

                var entityList = DeviceTypeMapper.TableToList(result);

                return entityList[0].Id;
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


        public void ValidateEliminar(TipoEquipoEntity entity)
        {
            try
            {

                command = "select * from EQUIPO where Estado = "+(int)EstatusEquipo.Desincorporado+" and IdEquipo = "+ entity .Id+ "";
                var resultEquipo = _database.select(command, "EQUIPO");

                command = "select * from Inventario where cant > 0 and IdEquipo = " + entity.Id + "";
                var resultInventario = _database.select(command, "Inventario");

                if (resultEquipo.Tables[0].Rows.Count > 0 || resultInventario.Tables[0].Rows.Count > 0)
                {
                    throw new CustomException("Disculpe no se puede eliminar el tipo de equipo ya que existen equipos de este tipo");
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