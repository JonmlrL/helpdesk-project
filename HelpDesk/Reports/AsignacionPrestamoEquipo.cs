using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Utils;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HelpDesk.Reports
{
    public static class AsignacionPrestamoEquipo
    {
        public static byte[] GeneratePDF(SolicitudEquipoEntity solicitud, string name)
        {

            try
            {
                PdfPTable table = new PdfPTable(4);

                var fontTitle = new Font(Font.FontFamily.TIMES_ROMAN, 9, Font.BOLD, BaseColor.BLACK);
                var fontContent = new Font(Font.FontFamily.TIMES_ROMAN, 9, Font.NORMAL, BaseColor.WHITE);
                var fontContentUnderlineBlack = new Font(Font.FontFamily.TIMES_ROMAN, 9, Font.UNDERLINE, BaseColor.BLACK);
                var fontContentUnderlineBlue = new Font(Font.FontFamily.TIMES_ROMAN, 9, Font.BOLD, new BaseColor(0, 0, 140));
                var fontTitleTable = new Font(Font.FontFamily.TIMES_ROMAN, 9, Font.NORMAL, new BaseColor(0, 0, 140));

                table.WidthPercentage = 90;
                PdfPCell fechaSolicitud = new PdfPCell(new Phrase("Fecha de la Solicitud", fontTitleTable));
                fechaSolicitud.BackgroundColor = new BaseColor(192, 192, 192);
                table.AddCell(fechaSolicitud);

                PdfPCell fechaSolicitudValue = new PdfPCell(new Phrase(solicitud.FechaSolicitud.ToShortDateString(), fontTitle));
                table.AddCell(fechaSolicitudValue);

                PdfPCell area = new PdfPCell(new Phrase("Área Solicitante", fontTitleTable));
                area.BackgroundColor = new BaseColor(192, 192, 192);
                table.AddCell(area);

                PdfPCell areaValue = new PdfPCell(new Phrase("HOLA", fontTitle));
                table.AddCell(areaValue);

                PdfPTable table2 = new PdfPTable(2);
                table2.WidthPercentage = 90;
                PdfPCell userType = new PdfPCell(new Phrase("Datos del Usuario", fontTitleTable));
                userType.BackgroundColor = new BaseColor(192, 192, 192);
                table2.AddCell(userType);

                PdfPCell userTypeValue = new PdfPCell(new Phrase("NUEVO USUARIO", fontTitle));
                userTypeValue.BackgroundColor = new BaseColor(192, 192, 192);
                table2.AddCell(userType);


                PdfPTable table3 = new PdfPTable(4);
                table3.DefaultCell.Border = 0;
                table3.WidthPercentage = 90;
                PdfPCell nombre = new PdfPCell(new Phrase("Nombres:", fontContentUnderlineBlack));
                table3.AddCell(nombre);

                var username = solicitud.Asignacion.User.Username.Split('.');
                PdfPCell nameValue = new PdfPCell(new Phrase(username[0], fontContentUnderlineBlue));
                table3.AddCell(nameValue);

                PdfPCell apellido = new PdfPCell(new Phrase("Apellidos:", fontContentUnderlineBlack));
                table3.AddCell(apellido);

                PdfPCell apellidoValue = new PdfPCell(new Phrase(username[1], fontContentUnderlineBlue));
                table3.AddCell(apellidoValue);

                PdfPTable table4 = new PdfPTable(3);
                /*table4.DefaultCell.Border = 0;
                table4.WidthPercentage = 90;
                PdfPCell ingreso = new PdfPCell(new Phrase("Fecha Ingreso:", fontContentUnderlineBlack));
                table4.AddCell(ingreso);

                PdfPCell cedula = new PdfPCell(new Phrase("Cédula:", fontContentUnderlineBlack));
                table4.AddCell(cedula);

                PdfPCell codigo = new PdfPCell(new Phrase("Código:", fontContentUnderlineBlack));
                table4.AddCell(codigo);

                PdfPCell cargo = new PdfPCell(new Phrase("Cargo:", fontContentUnderlineBlack));
                table4.AddCell(cargo);

                PdfPCell dept = new PdfPCell(new Phrase("Dept./Área:", fontContentUnderlineBlack));
                table4.AddCell(dept);

                PdfPCell ingresoValue = new PdfPCell(new Phrase("12/6/2023", fontTitle));
                table4.AddCell(ingresoValue);*/


                return Documents.CreatePDF(name, table, table2, table3, table4);
            }
            catch (Exception)
            {
                throw new CustomException("Ha ocurrido un error generando el archivo por favor intente más tarde");
            }
        }
    }
}