using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Mappers;
using HelpDesk.Services.Database.Interface;
using System;

namespace HelpDesk.BussinessLogic
{
    public class StockLogic
    {
        private readonly IDatabase _database;
        private string command = string.Empty;

        public StockLogic(IDatabase database)
        {
            _database = database;
        }

        public int GetCod(InventarioEntity entity)
        {
            try
            {
                command = "select * from TIPOEQUIPO where " +
                    "Nombre = '" + entity.Equipo.Nombre + "' and Marca = '" + entity.Equipo.Marca + "' ";

                var result = _database.select(command, "TIPOEQUIPO");

                if (result.Tables[0].Rows.Count == 0)
                {
                    throw new CustomException("Disculpe no existe un equipo con esa combinacion de nombre, marca y modelo");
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

        public void ValidateAdd(InventarioEntity entity)
        {
            try
            {
                command = "select * from inventario where IdEquipo = "+entity.Equipo.Id+"";

                var result = _database.select(command, "inventario");

                if (result.Tables[0].Rows.Count > 0)
                {
                    throw new CustomException("Disculpe ya existe el inventario para ese equipo");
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

        public void ValidateDelete(InventarioEntity entity)
        {
            try
            {
                command = "select * from inventario, tipoequipo where IdEquipo = " + entity.Equipo.Id + " and Id=IdEquipo";

                var result = _database.select(command, "inventario");

                if (result.Tables[0].Rows.Count == 0)
                {
                    throw new CustomException("Disculpe no existe un equipo con esa combinacion de nombre, marca y modelo");
                }

                var entityList = StockMapper.TableToList(result);

                if (entityList[0].Cantidad < entity.Cantidad)
                {
                    throw new CustomException("Disculpe está eliminando más items de los que se encuentran registrados");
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