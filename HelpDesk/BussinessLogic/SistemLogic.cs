using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Mappers;
using HelpDesk.Services.Database.Interface;
using System;

namespace HelpDesk.BussinessLogic
{
    public class SistemLogic
    {
        private readonly IDatabase _database;
        private string command = string.Empty;

        public SistemLogic(IDatabase database)
        {
            _database = database;
        }

        public int GetCod(SistemaEntity entity)
        {
            try
            {
                command = "select * from sistema where Descripcion = '" + entity.Descripcion + "'";
                var result = _database.select(command, "sistema");

                var entityList = SistemMapper.TableToList(result);

                return entityList[0].Id;
            }
            catch (Exception)
            {
                throw new CustomException("Disculpe ha ocurrido un error conectando con el servidor, intente más tarde");
            }
        }

        public void ValidateEliminar(SistemaEntity entity)
        {
            try
            {
                command = "select * from Permiso where IdSistema = " + entity.Id + "";
                var resultPermiso = _database.select(command, "Permiso");

                command = "select * from SOLICITUDSISTEMA_FISICO where IdSistema = " + entity.Id + "";
                var resultSolicitud = _database.select(command, "SOLICITUDSISTEMA_FISICO");

                command = "select * from PARAMETRO where IdSistema = " + entity.Id + "";
                var resultParametros = _database.select(command, "SOLICITUDSISTEMA_FISICO");

                if (resultPermiso.Tables[0].Rows.Count > 0 || resultSolicitud.Tables[0].Rows.Count > 0 || resultParametros.Tables[0].Rows.Count > 0)
                {
                    throw new CustomException("Disculpe no se puede eliminar el sistema ya que existen registros de este sistema");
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