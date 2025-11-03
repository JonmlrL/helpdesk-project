using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Mappers;
using HelpDesk.Services.Database.Interface;
using System;

namespace HelpDesk.BussinessLogic
{
    public class PermissionLogic
    {
        private IDatabase _database;
        private string command = string.Empty;

        public PermissionLogic(IDatabase database)
        {
            _database = database;
        }

        public int GetCod(PermisoEntity entity)
        {
            try
            {
                command = "select p.Id as IdPermiso, p.Descripcion as DescripP, IdSistema, s.Descripcion as DescripS" +
                    " from permiso p, sistema s where p.IdSistema = s.Id and s.Descripcion = 'HelpDesk' " +
                    "and p.Descripcion = '"+entity.Descripcion+"'";

                var result = _database.select(command, "permiso");

                var entityList = PermissionMapper.TableToList(result);

                return entityList[0].Id;
            }
            catch (Exception)
            {
                throw new CustomException("Disculpe ha ocurrido un error conectando con el servidor, intente más tarde");
            }
        }

        public void ValidateEliminar(PermisoEntity entity)
        {
            try
            {
                var cod = GetCod(entity);

                command = "select * from acceso where IdPermiso = "+cod+"";
                var result = _database.select(command, "acceso");

                if (result.Tables[0].Rows.Count > 0)
                {
                    throw new CustomException("Disculpe no se puede eliminar el permiso ya que existen usuarios con accesos asignados a él");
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

        public void ValidateAdd(PermisoEntity entity)
        {
            try
            {
                command = "select * from permiso where LOWER(descripcion) = LOWER('"+entity.Descripcion+"') and IdSistema = " + entity.Sistema.Id;
                var result = _database.select(command, "Permiso");

                if (result.Tables[0].Rows.Count > 0)
                {
                    throw new CustomException("Disculpe el permiso ya se encuentra registrado");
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