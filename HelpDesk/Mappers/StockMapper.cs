using HelpDesk.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace HelpDesk.Mappers
{
    public static class StockMapper
    {
        /// <summary>
        ///     Mapea un DataSet a una lista de empleados activos
        /// </summary>
        /// <remarks>
        ///     ## Parameters
        ///         - table: DataSet con la información
        /// </remarks>
        /// <returns>
        ///     ## Success
        ///         Lista de empleados activos
        ///     ## Failed
        ///         -
        /// </returns>
        /// 
        public static List<InventarioEntity> TableToList(DataSet table)
        {
            var list = table.Tables[0].AsEnumerable()
                                          .Select(dataRow => new InventarioEntity
                                          {
                                              Cantidad = dataRow.Field<int>("Cant"),
                                              Equipo = new TipoEquipoEntity()
                                              {
                                                  Nombre = dataRow.Field<string>("Nombre"),
                                                  Marca = dataRow.Field<string>("Marca"),

                                              }
                                          }).ToList();
            return list;
        }


        public static InventarioEntity TextToEntity(int cantidad, string username, string nombre)
        {
            var equipo = nombre.Split(',');

            return new InventarioEntity()
            {
                Cantidad = cantidad,
                Username = username,
                Equipo = new TipoEquipoEntity()
                {
                    Nombre = equipo[0],
                    Marca = equipo[1]
                }
            };
        }

        public static InventarioEntity TextToEntity(int cantidad, string username, int cod)
        {

            return new InventarioEntity()
            {
                Cantidad = cantidad,
                Username = username,
                Equipo = new TipoEquipoEntity()
                {
                   Id = cod
                }
            };
        }
    }
}