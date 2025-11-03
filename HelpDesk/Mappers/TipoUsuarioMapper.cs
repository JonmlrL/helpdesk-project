using HelpDesk.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;

namespace HelpDesk.Mappers
{
    public static class TipoUsuarioMapper
    {

        public static List<TipoUsuarioEntity> TableToListTipoUsuario(DataSet table)
        {
            var tipoUsuarioList = table.Tables[0].AsEnumerable()
                                               .Select(dataRow => new TipoUsuarioEntity
                                               {
                                                   ID = dataRow.Field<int>("ID"),
                                                   Descripcion = dataRow.Field<string>("DESCRIPCION"),
                                               }).ToList();
            return tipoUsuarioList;
        }


        public static void ListToDropDown(DataSet table, DropDownList list)
        {
            var tipoUsuarioList = TableToListTipoUsuario(table);
            var index = 0;
            list.Items.Clear();
            foreach (var usuario in tipoUsuarioList)
            {
                ListItem item;
                index += 1;
                item = new ListItem(usuario.Descripcion, index.ToString());
                list.Items.Add(item);
            }
        }
    }
}