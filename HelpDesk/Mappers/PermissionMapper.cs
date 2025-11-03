using HelpDesk.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;

namespace HelpDesk.Mappers
{
    public static class PermissionMapper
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
        public static List<PermisoEntity> TableToList(DataSet table)
        {
            var deviceTypeList = table.Tables[0].AsEnumerable()
                                          .Select(dataRow => new PermisoEntity
                                          {
                                              Id = dataRow.Field<int>("IdPermiso"),
                                              Descripcion = dataRow.Field<string>("DescripP"),
                                              Sistema = new SistemaEntity {
                                                  Id = dataRow.Field<int>("IdSistema"),
                                                  Descripcion = dataRow.Field<string>("DescripS"),
                                              }

                                          }).ToList();
            return deviceTypeList;
        }


        public static PermisoEntity TextToEntity(string descripcion)
        {
            return new PermisoEntity()
            {
                Descripcion = descripcion,
                Sistema = new SistemaEntity
                {
                    Descripcion = "HelpDesk",
                }
            };
        }

        public static void ListToDropDown(DataSet table, DropDownList list)
        {
            var permisoList = TableToList(table);
            var index = 0;
            list.Items.Clear();
            foreach (var permiso in permisoList)
            {
                ListItem item;
                index += 1;
                item = new ListItem(permiso.Descripcion, index.ToString());
                list.Items.Add(item);
            }
        }
    }
}