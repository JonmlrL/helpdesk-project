using HelpDesk.Entities;
using HelpDesk.Enums;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace HelpDesk.Mappers
{
    public static class ActivityMapper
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
        public static List<ActividadEntity> TableToList(DataSet table)
        {
            var list = table.Tables[0].AsEnumerable()
                                          .Select(dataRow => new ActividadEntity
                                          {
                                              Fecha = dataRow.Field<DateTime>("Fecha"),
                                              Estatus = (Estatus)dataRow.Field<int>("Estado"),
                                              Descripcion = dataRow.Field<string>("Descripcion"),
                                              Nombre = dataRow.Field<string>("Nombre"),
                                              Usuario = new UserEntity()
                                              {
                                                  Username = dataRow.Field<string>("Username"),
                                              },
                                              Solicitud = new SolicitudEntity()
                                              {
                                                  Id = dataRow.Field<int>("SolicitudSistemaFisico")
                                              },
                                              TiempoCulminacion = dataRow.Field<int>("TiempoEstimado")
                                          }).ToList();
            return list;
        }


        public static ActividadEntity TextToEntity(string descripcion, Estatus estatus, string username,string name, int id, string tiempo)
        {
            return new ActividadEntity()
            {
                Estatus = estatus,
                Nombre = name,
                Usuario = new UserEntity()
                {
                    Username = username,
                },
                Descripcion = descripcion,
                Solicitud = new SolicitudEntity()
                {
                    Id = id
                },
                TiempoCulminacion = Int32.Parse(tiempo)
            };
        }
    }
}