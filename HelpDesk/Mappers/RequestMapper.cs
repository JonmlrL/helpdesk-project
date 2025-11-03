using HelpDesk.Entities;
using HelpDesk.Enums;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;

namespace HelpDesk.Mappers
{
    public class RequestMapper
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
        public static List<SolicitudSistemaEntity> TableToList(DataSet table)
        {
            var list = table.Tables[0].AsEnumerable()
                                          .Select(dataRow => new SolicitudSistemaEntity
                                          {
                                              Id = dataRow.Field<int>("Id"),
                                              Titulo = dataRow.Field<string>("Titulo"),
                                              Detalle = dataRow.Field<string>("Detalle"),
                                              FechaSolicitud = dataRow.Field<DateTime>("FechaSolicitud"),
                                              Usuario = new UserEntity()
                                              {
                                                  Username = dataRow.Field<string>("Username"),
                                                  CodEmpleado = dataRow.Field<string>("CodEmpleado"),
                                              },
                                              Sistema = new SistemaEntity()
                                              {
                                                  Descripcion = dataRow.Field<string>("Descripcion"),
                                              },
                                              Comentarios = dataRow.Field<string>("Comentarios"),
                                              Estatus = (EstatusSolicitud)dataRow.Field<int>("Estado"),
                                          }).ToList();
            return list;
        }

        public static List<SolicitudSistemaEntity> TableToListHardware(DataSet table)
        {
            var list = table.Tables[0].AsEnumerable()
                                          .Select(dataRow => new SolicitudSistemaEntity
                                          {
                                              Id = dataRow.Field<int>("Id"),
                                              Titulo = dataRow.Field<string>("Titulo"),
                                              Detalle = dataRow.Field<string>("Detalle"),
                                              FechaSolicitud = dataRow.Field<DateTime>("FechaSolicitud"),
                                              Usuario = new UserEntity()
                                              {
                                                  Username = dataRow.Field<string>("Username"),
                                                  CodEmpleado = dataRow.Field<string>("CodEmpleado"),
                                              },
                                              Comentarios = dataRow.Field<string>("Comentarios"),
                                              Estatus = (EstatusSolicitud)dataRow.Field<int>("Estado"),
                                          }).ToList();
            return list;
        }

        public static List<SolicitudEquipoEntity> TableToListDevice(DataSet table)
        {
            var list = table.Tables[0].AsEnumerable()
                                          .Select(dataRow => new SolicitudEquipoEntity
                                          {
                                              Id = dataRow.Field<int>("Id"),
                                              Titulo = dataRow.Field<string>("Titulo"),
                                              Detalle = dataRow.Field<string>("Detalle"),
                                              FechaSolicitud = dataRow.Field<DateTime>("FechaSolicitud"),
                                              Usuario = new UserEntity()
                                              {
                                                  Username = dataRow.Field<string>("Username"),
                                                  CodEmpleado = dataRow.Field<string>("CodEmpleado"),
                                              },
                                              Comentarios = dataRow.Field<string>("Comentarios"),
                                              Estatus = (EstatusSolicitud)dataRow.Field<int>("Estado"),
                                              UsuarioAsig = new UserEntity()
                                              {
                                                  Username = dataRow.Field<string>("UserAsig"),
                                              }
                                          }).ToList();
            return list;
        }



        public static SolicitudSistemaEntity TextToEntity(string title, string detalle, string username, string comentarios)
        {
            return new SolicitudSistemaEntity()
            {
                Titulo = title,
                Estatus = EstatusSolicitud.PorAsignar,
                Detalle = detalle,
                Usuario = new UserEntity()
                {
                    Username = username,
                },
                Comentarios = comentarios,
                Tipo = TipoSolicitud.Sistema,
            };
        }

        public static SolicitudEquipoEntity TextToEntityDevice(string title, string detalle, string username, string tipo, List<ListItem> equipo, string userasig)
        {
            string Something = string.Join(",", equipo);
            return new SolicitudEquipoEntity()
            {
                Titulo = title,
                Estatus = EstatusSolicitud.PorAsignar,
                Detalle = detalle,
                Usuario = new UserEntity()
                {
                    Username = username,
                },
                Comentarios = tipo + " "+ Something,
                UsuarioAsig = new UserEntity()
                {
                    Username = userasig,
                },
            };
        }
    }
}