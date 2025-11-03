using HelpDesk.CustomExceptions;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.IO;

namespace HelpDesk.Utils
{
    public static class Documents
    {
        /// <summary>
        ///  Genera un pdf
        /// </summary>
        /// <remarks>
        ///        - fileName: nombre de archivo
        ///        - name: título del archivo
        ///        - table: tabla de la información
        /// </remarks>
        /// <returns>
        ///     ## Success
        ///        -
        ///     ## Failed
        ///          Lanza una excepción personalizada con un mensaje informativo
        /// </returns>
        ///
        public static byte[] CreatePDF(string fileName, PdfPTable table, PdfPTable table2, PdfPTable table3, PdfPTable table4)
        {
            try
            {
                Document document = new Document(PageSize.A4, 20, 20, 20, 20);

                var memoryStream = new MemoryStream(); 

                Image imagen = Image.GetInstance("C:\\HelpDesk\\HelpDesk\\img\\logo.png");
                PdfWriter.GetInstance(document, memoryStream);

                document.Open();

                var parrafo1 = new Paragraph("Asignación/Préstamo de Equipos");
                parrafo1.Alignment = 2; //0-Left, 1 middle,2 Right
                parrafo1.Font.Color = new BaseColor(0, 0, 140);
                parrafo1.Font.SetStyle(Font.UNDERLINE);
                parrafo1.SpacingAfter = 0;
                document.Add(imagen);
                document.Add(parrafo1);
                document.Add(Chunk.NEWLINE);

                var parrafo2 = new Paragraph("FO-TI-002");
                parrafo2.Alignment = 2; //0-Left, 1 middle,2 Right
                parrafo2.Font.Size = 10;
                document.Add(parrafo2);
                document.Add(Chunk.NEWLINE);


                table.TotalWidth = 800F;
                document.Add(table);
                document.Add(Chunk.NEWLINE);
                document.Add(table2);
                document.Add(table3);
                document.Add(table4);

                document.Close();

                return memoryStream.ToArray();
            }
            catch (Exception)
            {
                throw new CustomException("Ha ocurrido un error generando el archivo por favor intente más tarde");
            }
        }
    }
}