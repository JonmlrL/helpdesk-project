using HelpDesk.Entities;
using HelpDesk.Enums;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace HelpDesk.Mappers
{
    public static class DeviceMapper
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
        public static List<EquipoEntity> TableToList(DataSet table)
        {
            var list = table.Tables[0].AsEnumerable()
                                          .Select(dataRow => new EquipoEntity
                                          {
                                              Serial = dataRow.Field<string>("Serial"),
                                              Comentarios = dataRow.Field<string>("Comentarios"),
                                              Estatus = (EstatusEquipo)dataRow.Field<int>("Estado"),
                                              Modelo = dataRow.Field<string>("Modelo"),
                                              TipoEquipo = new TipoEquipoEntity()
                                              {
                                                  Id = dataRow.Field<int>("TipoEquipo"),
                                                  Nombre = dataRow.Field<string>("Nombre"),
                                                  Marca = dataRow.Field<string>("Marca"),

                                              }
                                          }).ToList();
            return list;
        }

        public static List<EquipoEntity> TableToListUnit(DataSet table)
        {
            var list = table.Tables[0].AsEnumerable()
                                          .Select(dataRow => new EquipoEntity
                                          {
                                              Serial = dataRow.Field<string>("Serial")+"," + dataRow.Field<string>("Nombre")+" "+  dataRow.Field<string>("Marca"),
                                          }).ToList();
            return list;
        }


        public static EquipoEntity TextToEntity(string serial, string user, string comentario, string nombre, string modelo)
        {
            var equipo = nombre.Split(',');

            return new EquipoEntity()
            {
                Serial = serial,
                Comentarios = comentario,
                Estatus = EstatusEquipo.Disponible,
                Modelo = modelo,
                TipoEquipo = new TipoEquipoEntity()
                {
                    Id = 0,
                    Nombre = equipo[0],
                    Marca = equipo[1],

                },
                User = new UserEntity()
                {
                    Username = user,
                }
            };
        }
    }
}