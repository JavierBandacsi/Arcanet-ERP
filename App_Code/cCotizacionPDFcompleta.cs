using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace despacho
{
    public class cCotizacionPDFcompleta
    {
        //Clases base referencia
        cSolicitudes cSol = new cSolicitudes();
        cDetallesSolicitud cDS = new cDetallesSolicitud();
        cTPU cTpu = new cTPU();
        //variables
        private string cadena;
        private bool rev = true;

        //propiedades
        public string path { get; set; }
        public int idSolicitud { get; set; }
        public string folio { get; set; }
        public string nombreDoc { get; set; }
        public string extencion { get; set; }
        public string sObservaciones { get; set; }

        //string cmoneda;

        //Constructor
        public cCotizacionPDFcompleta()
        {
            cadena = ConfigurationManager.ConnectionStrings["cnx"].ConnectionString;
        }
        public string generarPdf()
        {

            string pathLetter = path + @"fonts\";
            string nombrePDF = nombreDoc;
            string imagen;

            //indicamos el tamaño de la hoja del pdf
            Document document = new Document(PageSize.LETTER);
            PdfWriter pdf;
            //Declaracion de las Fuentes y propiedades utilizadas
            Font fontDatos = new Font(FontFactory.GetFont(pathLetter + "arial.ttf", 12, BaseColor.BLACK));
            Font fontDatos1 = new Font(FontFactory.GetFont(FontFactory.TIMES_BOLD, 12, BaseColor.BLACK));
            Font fontDatos2 = new Font(FontFactory.GetFont(pathLetter + "arial.ttf", 12, BaseColor.BLACK));
            Font fontDatos3 = new Font(FontFactory.GetFont(pathLetter + "arial.ttf", 8, Font.BOLD, BaseColor.WHITE));
            Font fontDatos4 = new Font(FontFactory.GetFont(pathLetter + "arial.ttf", 8, Font.BOLD, BaseColor.WHITE));
            Font fontDatosCot = new Font(FontFactory.GetFont(pathLetter + "arial.ttf", 12, Font.BOLD, BaseColor.BLACK));
            Font fontColObservaciones = new Font(FontFactory.GetFont(pathLetter + "arial.ttf", 9, Font.BOLD, BaseColor.BLACK));
            Font fontObservacines = new Font(FontFactory.GetFont(pathLetter + "arial.ttf", 10, BaseColor.BLACK));
            Font fontObs = new Font(FontFactory.GetFont(pathLetter + "arial.ttf", 7, BaseColor.BLACK));
            Font fontTitulo = new Font(FontFactory.GetFont(pathLetter + "arial.ttf", 7, BaseColor.BLACK));
            Font fontTitulo1 = new Font(FontFactory.GetFont(pathLetter + "arial.ttf", 16, BaseColor.WHITE));
            Font fontTitulo2 = new Font(FontFactory.GetFont(pathLetter + "arial.ttf", 14, BaseColor.WHITE));
            Font fontTitulo0 = new Font(FontFactory.GetFont(pathLetter + "arial.ttf", 11, BaseColor.WHITE));
            Font fontTitulo01 = new Font(FontFactory.GetFont(pathLetter + "arial.ttf", 11, BaseColor.BLACK));
            Font stylo32 = new Font(FontFactory.GetFont(pathLetter + "arial.ttf", 28, Font.BOLD, BaseColor.RED));
            Font stylo31 = new Font(FontFactory.GetFont(FontFactory.TIMES_BOLD, 12, BaseColor.RED));
            Font fontTituloPequeno = new Font(FontFactory.GetFont(pathLetter + "arial.ttf", 12, BaseColor.BLACK));

            Font fontDatosE = new Font(FontFactory.GetFont(pathLetter + "arial.ttf", 12, Font.BOLD, BaseColor.WHITE));
            //Color de fondo de las columnas de la tabla
            BaseColor ColorHeaders = new BaseColor(0, 204, 51, 100);
            BaseColor colorEnc = new BaseColor(0, 0, 255, 0);
            BaseColor color1 = new BaseColor(255, 255, 255);
            BaseColor color2 = new BaseColor(236, 236, 236);
            BaseColor colorC = new BaseColor(220, 220, 220);

            try
            {
                DataTable dtSolicitud = cSol.obtenerDTByID2(idSolicitud);
                //Obtener el detalle de la solicitud dtSolicitudDetalle.Rows[0][""].ToString()
                DataTable dtSolicitudDetalle = cDS.obtenerDetallesSolicitudNueva(idSolicitud);
                DataTable dtDetallesPartida = cTpu.ObtenerDetallesPartida(idSolicitud);

                folio = dtSolicitud.Rows[0]["folio"].ToString();
                sObservaciones = dtSolicitud.Rows[0]["observacionesCot"].ToString();
                nombrePDF = nombreDoc  + folio + extencion;
                //varificar si existe la carptea si no crearla
                if (!Directory.Exists(path + "\\Cotizacion"))
                {
                    Directory.CreateDirectory(path + "\\Cotizacion");
                }

                //verificamos si existe el archivo
                if (File.Exists(path + "\\Cotizacion\\" + nombrePDF))
                {
                    //si existe lo borramos y creamos uno nuevo
                    File.Delete(nombrePDF);
                    pdf = PdfWriter.GetInstance(document, new FileStream(path + "\\Cotizacion\\" + nombrePDF, FileMode.Create, FileAccess.Write, FileShare.None));
                }
                else
                {
                    //si no existe solo lo creamos
                    pdf = PdfWriter.GetInstance(document, new FileStream(path + "\\Cotizacion\\" + nombrePDF, FileMode.Create, FileAccess.Write, FileShare.None));
                }

                //---------------------------------------------------------------------------------------------------------------------------
                // Imagen del logo
                imagen = path + "\\img\\logo_pdf.png";

                Image imagenLogo = Image.GetInstance(@imagen);
                imagenLogo.ScaleAbsolute(140, 70);

                //abrimos el documento
                document.Open();

                //encabezado --------------------------------------------------------------------------------------------------------------------------

                PdfPTable tablaEncabezado = new PdfPTable(3);
                tablaEncabezado.WidthPercentage = 105;

                PdfPTable tablaEmpresa = new PdfPTable(1); //Tabla de la empresa
                PdfPTable tablaFolio = new PdfPTable(2); //Tabla del folio
                tablaFolio.WidthPercentage = 100; //Ancho de la tabla
                tablaEmpresa.WidthPercentage = 100;  //Ancho de la tabla

                //'-----------------------------------------------------------------------
                //'celdas de la tabla folio---------------------------------------
                PdfPCell cellCotizacion = new PdfPCell(new Phrase("Fecha:", fontDatos1)); //Celda para guardar el texto factura
                                                                                          //      '-----------------------------------------------------------------------

                PdfPCell cellCotizacion1 = new PdfPCell(new Phrase(Convert.ToDateTime(dtSolicitud.Rows[0]["fecha"].ToString()).ToString("dd/MM/yyyy"), fontObservacines)); //Celda para guardar el texto Fecha
                                                                                                                                                                           //        'celdas de la tabla empresa---------------------------------------
                PdfPCell cellEmpresa = new PdfPCell(new Phrase(dtSolicitud.Rows[0]["razon"].ToString(), fontDatosCot)); //'celda pra guardar el nombre de la empresa
                string sucDireccion = "Dirección. " + dtSolicitud.Rows[0]["sCalle"].ToString() + " #" + dtSolicitud.Rows[0]["sNumero"].ToString();
                if (!dtSolicitud.Rows[0]["sInterior"].ToString().Equals(""))
                    sucDireccion += " int. " + dtSolicitud.Rows[0]["sInterior"].ToString();
                sucDireccion += ", " + dtSolicitud.Rows[0]["sColonia"].ToString() + " C.P. " + dtSolicitud.Rows[0]["sCp"].ToString();
                PdfPCell cellDireccion = new PdfPCell(new Phrase(sucDireccion, fontDatos2)); //'celda para guardar la direccion de la empresa
                // PdfPCell cellDireccion2 = new PdfPCell(new Phrase("R.F.C." + rfcEmpresa, fontColObservaciones)); //'celda para guardar la direccion de la empresa
                cellCotizacion.HorizontalAlignment = Rectangle.ALIGN_RIGHT;// 'Mostra bordes seleccionados

                cellCotizacion.Border = Rectangle.NO_BORDER;// 'Mostra bordes seleccionados

                cellCotizacion1.Border = Rectangle.NO_BORDER;// 'Mostra bordes seleccionados

                //'------------------------------------------------------------------------------
                //'Propiedades de las celdas de la tabla empresa------------------------------------
                //cellCot.BorderColor = new BaseColor(200, 200, 128);
                cellEmpresa.HorizontalAlignment = Rectangle.ALIGN_CENTER; //'Aliniar
                cellEmpresa.Border = Rectangle.NO_BORDER; //'ocultar borldes
                cellDireccion.HorizontalAlignment = Rectangle.ALIGN_CENTER; //'Aliniar
                cellDireccion.Border = Rectangle.NO_BORDER; //'ocultar borldes

                int[] anchoDatosTB = { 50, 50 };// 'Tamaños de celdas de la tabla encabezado

                tablaFolio.SetWidths(anchoDatosTB); //'Ajusta el tamaño de cada columna

                tablaFolio.AddCell(cellCotizacion);// 'Agrega COLUMNA      
                tablaFolio.AddCell(cellCotizacion1);// 'Agrega COLUMNA
                                                    //tablaFolio.AddCell(cellFolio);// 'Agrega COLUMNA    
                                                    //tablaFolio.AddCell(cellFolio1);// 'Agrega COLUMNA 
                                                    //tablaFolio.AddCell(cellFolio2);// 'Agrega COLUMNA    
                                                    //PdfPTable tablaFolio1 = new PdfPTable(1); //Tabla del folio
                                                    //tablaFolio1.WidthPercentage = 100; //Ancho de la tabla 
                                                    //'------------------------------------------------------------------------------
                                                    //'Propiedades de la tabla empresa------------------------------------

                tablaEmpresa.AddCell(cellEmpresa);// 'Agrega COLUMNA
                tablaEmpresa.AddCell(cellDireccion);// 'Agrega COLUMNA
                                                    // tablaEmpresa.AddCell(cellDireccion2);// 'Agrega COLUMNA

                PdfPCell cell = new PdfPCell(imagenLogo); // 'celda para guardar el logo tipo
                PdfPCell cell2 = new PdfPCell(tablaEmpresa); //'celda para guardar la empresa
                PdfPCell cell3 = new PdfPCell(tablaFolio); //'celda paa guardar la tabla folio
                                                           //PdfPCell cell4 = new PdfPCell(tablaFolio1); //'celda paa guardar la tabla folio

                cell.Border = Rectangle.NO_BORDER; //'ocultar borldes
                cell2.Border = Rectangle.NO_BORDER; //'ocultar borldes
                cell3.Border = Rectangle.NO_BORDER; //'ocultar borldes
                                                    //cell4.Border = Rectangle.NO_BORDER; //'ocultar borldes
                int[] anchoDatos = { 25, 55, 20 };// 'Tamaños de celdas de la tabla encabezado

                tablaEncabezado.SetWidths(anchoDatos); //'Ajusta el tamaño de cada columna
                tablaEncabezado.AddCell(cell); //'Agrega COLUMNA
                tablaEncabezado.AddCell(cell2); //'Agrega COLUMNA
                tablaEncabezado.AddCell(cell3); //'Agrega COLUMNA
                                                //tablaEncabezado.AddCell(cell4); //'Agrega COLUMNA

                //'Propiedades del documento
                document.Add(tablaEncabezado);// ' Agrega la tabla al documento

                //tabla detalles del cliente---------------------------------------------------
                //tABLE CON LOS DETALLES DE CLIENTE
                string dias = "";
                DateTime oldDate = DateTime.Now;
                DateTime newDate = DateTime.Now;
                // Difference in days, hours, and minutes.
                TimeSpan ts = newDate - oldDate;

                // Difference in days.
                if (oldDate == newDate)
                {
                    dias = "1";
                }
                else
                {
                    dias = ts.Days.ToString();
                }

                string dia;
                if (ts.Days > 1)
                {
                    dia = ts.Days.ToString();
                }
                else
                {
                    dia = "1";
                }
                dias = dia;

                //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

                string cDireccion = dtSolicitud.Rows[0]["calle"].ToString() + " #" + dtSolicitud.Rows[0]["numero"].ToString();
                if (!dtSolicitud.Rows[0]["interior"].ToString().Equals(""))
                    cDireccion += " int. " + dtSolicitud.Rows[0]["interior"].ToString();
                cDireccion += ", " + dtSolicitud.Rows[0]["colonia"].ToString() + " C.P. " + dtSolicitud.Rows[0]["cp"].ToString();

                string pDireccion = dtSolicitud.Rows[0]["calleP"].ToString() + " #" + dtSolicitud.Rows[0]["numP"].ToString();
                if (!dtSolicitud.Rows[0]["intP"].ToString().Equals(""))
                    pDireccion += " int. " + dtSolicitud.Rows[0]["intP"].ToString();
                pDireccion += ", " + dtSolicitud.Rows[0]["colP"].ToString() + " C.P. " + dtSolicitud.Rows[0]["cpP"].ToString();

                string requisitor = dtSolicitud.Rows[0]["requisitor"].ToString();

                //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

                PdfPTable tablaGral = new PdfPTable(2);
                tablaGral.WidthPercentage = 100;// 'Ancho de la tabla
                tablaGral.DefaultCell.FixedHeight = 80f;
                PdfPTable tablaCustomer = new PdfPTable(1);
                tablaCustomer.WidthPercentage = 100;// 'Ancho de la tabla
                tablaCustomer.DefaultCell.FixedHeight = 80f;
                PdfPTable tablaProject = new PdfPTable(1);
                tablaProject.WidthPercentage = 100;// 'Ancho de la tabla
                tablaProject.DefaultCell.FixedHeight = 80f;

                //celdas de la tabla de articulos-------------------------------------------------
                PdfPCell cellCustomer = new PdfPCell(new Phrase("C  O  T  I  Z  A  C  I  Ó  N", fontTitulo1)); //Celda para guardar el texto Cliente
                PdfPCell cellProject = new PdfPCell(new Phrase("FOLIO: " + dtSolicitud.Rows[0]["folio"].ToString(), fontTitulo1)); //Celda para guardar el texto Proyecto

                //------------------------------------------------------------------------------------
                //Propiedades de las celdas de la tabla de articulos------------------------------------
                cellCustomer.BackgroundColor = new BaseColor(0, 102, 204); //Color del borde
                cellCustomer.Border = 12; //Mostrar bordes seleccionados
                cellCustomer.HorizontalAlignment = Rectangle.ALIGN_CENTER; //Aliniar
                cellCustomer.BorderColor = new BaseColor(0, 0, 0); //Color del borde
                cellCustomer.FixedHeight = 20f;

                cellProject.BackgroundColor = new BaseColor(0, 102, 204); //Color del borde
                cellProject.Border = 12; //Mostrar bordes seleccionados
                cellProject.HorizontalAlignment = Rectangle.ALIGN_RIGHT; //Aliniar
                cellProject.BorderColor = new BaseColor(0, 0, 0); //Color del borde
                cellCustomer.FixedHeight = 20f;

                BaseColor colorB = color1;

                int[] anchoGral = { 50, 50 };// 'Tamaños de las celdas de la tabla Gral
                int[] anchoCustomer = { 100 };// 'Tamaños de las celdas de la tabla Customer
                int[] anchoProject = { 100 };// 'Tamaños de las celdas de la tabla Project

                //------------------------------------------------------------------------------------
                //Propiedades de la tabla de articulos---------------------------------------------------
                tablaGral.SetWidths(anchoGral); //Ajusta el tamaño de cada columna        
                tablaGral.AddCell(cellCustomer); //Agrega COLUMNA
                tablaGral.AddCell(cellProject); //Agrega COLUMNA

                tablaCustomer.SetWidths(anchoCustomer); //Ajusta el tamaño de cada columna        
                //tablaCustomer.AddCell(cellCustomer); //Agrega COLUMNA

                tablaProject.SetWidths(anchoProject); //Ajusta el tamaño de cada columna        
                //tablaProject.AddCell(cellProject); //Agrega COLUMNA


                //celdas de la tabla de Customers Columna1-------------------------------------------------
                PdfPCell cellCustomerF1 = new PdfPCell(new Phrase("Cliente: \n" + dtSolicitud.Rows[0]["cliente"].ToString() + "\n" + "\n" +
                    "Proyecto: \n" + dtSolicitud.Rows[0]["proyecto"].ToString() + "\n", fontDatos));
                //celdas de la tabla de Customers Columna1-------------------------------------------------
                PdfPCell cellProjectF1 = new PdfPCell(new Phrase("Dirección de entrega: \n" + pDireccion + "\n" +
                    "Requisitor:  \n" + requisitor + "\n", fontDatos));

                //Propiedades de las celdas de la tabla articulos
                cellCustomerF1.HorizontalAlignment = Rectangle.ALIGN_LEFT;
                cellCustomerF1.Border = Rectangle.NO_BORDER;
                cellCustomerF1.BorderColor = new BaseColor(0, 0, 0); //Color del borde
                cellCustomerF1.BackgroundColor = colorB;
                cellCustomerF1.FixedHeight = 20f;

                cellProjectF1.HorizontalAlignment = Rectangle.ALIGN_LEFT;
                cellProjectF1.Border = Rectangle.NO_BORDER;
                cellProjectF1.BorderColor = new BaseColor(0, 0, 0); //Color del borde
                cellProjectF1.BackgroundColor = colorB;


                //Inserta los valores en la factura---------------------------------------------------                   
                tablaCustomer.AddCell(cellCustomerF1); //Agrega COLUMNA

                tablaProject.AddCell(cellProjectF1); //Agrega COLUMNA

                tablaGral.AddCell(tablaCustomer);

                tablaGral.AddCell(tablaProject);

                tablaGral.SpacingBefore = 20;
                document.Add(tablaGral);// Agrega la tabla al documento

                //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

                PdfPTable tablaArticulos = new PdfPTable(6);
                tablaArticulos.WidthPercentage = 100; // Ancho de la tabla
                tablaArticulos.DefaultCell.FixedHeight = 80f;


                //celdas de la tabla de articulos-------------------------------------------------
                PdfPCell cellCodigo = new PdfPCell(new Phrase("N°", fontDatos3)); //Celda para guardar el texto CÓDIGO
                PdfPCell cellDescripcion = new PdfPCell(new Phrase("Concepto", fontDatos3)); //Celda para guardar el texto DESCRIPCION
                PdfPCell cellCantidad = new PdfPCell(new Phrase("Unidad", fontDatos3)); //Celda para guardar el texto CANTIDAD
                PdfPCell cellRevenimiento = new PdfPCell(new Phrase("Cant", fontDatos3)); //Celda para guardar el texto Revenimiento         
                PdfPCell cellPrecioF = new PdfPCell(new Phrase("PrecioUnitario", fontDatos4)); //Celda para guardar el texto PRECIO CON FACTOR
                PdfPCell cellSubtotalX = new PdfPCell(new Phrase("Importe", fontDatos3)); //Celda para guardar el texto SUBTOTAL

                //--------------------------------------------------------------------------------------
                //celdas de la tabla de articulos------------------------------------------------ -
                PdfPCell cellCodigoVacia = new PdfPCell(new Phrase(" ")); //Celda vacia para dar espacio
                PdfPCell cellDescripcionVacia = new PdfPCell(new Phrase(" ")); //Celda vacia para dar espacio
                PdfPCell cellCantidadVacia = new PdfPCell(new Phrase(" ")); //Celda vacia para dar espacio
                PdfPCell cellRevenimientoVacia = new PdfPCell(new Phrase(" ")); //Celda vacia para dar espacio
                PdfPCell cellPrecioFVacia = new PdfPCell(new Phrase(" ")); //Celda vacia para dar espacio
                PdfPCell cellSubtotalVacia = new PdfPCell(new Phrase(" ")); //Celda vacia para dar espacio

                PdfPCell cellCodigoVacia1 = new PdfPCell(new Phrase(" ")); //Celda vacia para dar espacio
                PdfPCell cellDescripcionVacia1 = new PdfPCell(new Phrase(" ")); //Celda vacia para dar espacio
                PdfPCell cellCantidadVacia1 = new PdfPCell(new Phrase(" ")); //Celda vacia para dar espacio
                PdfPCell cellRevenimientoVacia1 = new PdfPCell(new Phrase(" ")); //Celda vacia para dar espacio
                PdfPCell cellPrecioFVacia1 = new PdfPCell(new Phrase(" ")); //Celda vacia para dar espacio
                PdfPCell cellSubtotalVacia1 = new PdfPCell(new Phrase(" ")); //Celda vacia para dar espacio

                PdfPCell cellCodigoVacia2 = new PdfPCell(new Phrase(" ")); //Celda vacia para dar espacio
                PdfPCell cellDescripcionVacia2 = new PdfPCell(new Phrase(" ")); //Celda vacia para dar espacio
                PdfPCell cellCantidadVacia2 = new PdfPCell(new Phrase(" ")); //Celda vacia para dar espacio
                PdfPCell cellRevenimientoVacia2 = new PdfPCell(new Phrase(" ")); //Celda vacia para dar espacio
                PdfPCell cellPrecioFVacia2 = new PdfPCell(new Phrase(" ")); //Celda vacia para dar espacio
                PdfPCell cellSubtotalVacia2 = new PdfPCell(new Phrase(" ")); //Celda vacia para dar espacio

                //------------------------------------------------------------------------------------
                //Propiedades de las celdas de la tabla de articulos------------------------------------

                cellCodigo.BackgroundColor = new BaseColor(0, 0, 0); //Color del borde
                cellCodigo.Border = Rectangle.NO_BORDER; //Mostrar bordes seleccionados
                cellCodigo.HorizontalAlignment = Rectangle.ALIGN_CENTER; //Aliniar
                cellCodigo.BorderColor = new BaseColor(0, 0, 0); //Color del borde
                cellCodigo.FixedHeight = 20f;

                cellDescripcion.BackgroundColor = new BaseColor(0, 0, 0); //Color del borde
                cellDescripcion.Border = Rectangle.NO_BORDER; //Mostrar bordes seleccionados
                cellDescripcion.HorizontalAlignment = Rectangle.ALIGN_CENTER; //Aliniar
                cellDescripcion.BorderColor = new BaseColor(0, 0, 0); //Color del borde

                cellCantidad.BackgroundColor = new BaseColor(0, 0, 0); //Color del borde
                cellCantidad.Border = Rectangle.NO_BORDER; //Mostrar bordes seleccionados
                cellCantidad.HorizontalAlignment = Rectangle.ALIGN_CENTER; //Aliniar
                cellCantidad.BorderColor = new BaseColor(0, 0, 0); //Color del borde


                cellRevenimiento.BackgroundColor = new BaseColor(0, 0, 0); //Color del borde
                cellRevenimiento.Border = Rectangle.NO_BORDER; //Mostrar bordes seleccionados
                cellRevenimiento.HorizontalAlignment = Rectangle.ALIGN_CENTER; //Aliniar
                cellRevenimiento.BorderColor = new BaseColor(0, 0, 0); //Color del borde

                cellPrecioF.BackgroundColor = new BaseColor(0, 0, 0); //Color del borde
                cellPrecioF.Border = Rectangle.NO_BORDER; //Mostrar bordes seleccionados
                cellPrecioF.HorizontalAlignment = Rectangle.ALIGN_CENTER; //Aliniar
                cellPrecioF.BorderColor = new BaseColor(0, 0, 0); //Color del borde

                cellSubtotalX.BackgroundColor = new BaseColor(0, 0, 0); //Color del borde
                cellSubtotalX.Border = Rectangle.NO_BORDER; //Mostrar bordes seleccionados
                cellSubtotalX.HorizontalAlignment = Rectangle.ALIGN_CENTER; //Aliniar
                cellSubtotalX.BorderColor = new BaseColor(0, 0, 0); //Color del borde

                cellCodigoVacia1.Border = Rectangle.TOP_BORDER;
                cellDescripcionVacia1.Border = Rectangle.TOP_BORDER;
                cellCantidadVacia1.Border = Rectangle.TOP_BORDER;
                cellRevenimientoVacia1.Border = Rectangle.TOP_BORDER;
                cellPrecioFVacia1.Border = Rectangle.TOP_BORDER;
                cellSubtotalVacia1.Border = Rectangle.TOP_BORDER;


                cellCodigoVacia2.Border = Rectangle.TOP_BORDER;
                cellDescripcionVacia2.Border = Rectangle.TOP_BORDER;
                cellCantidadVacia2.Border = Rectangle.TOP_BORDER;
                cellRevenimientoVacia2.Border = Rectangle.TOP_BORDER;
                cellPrecioFVacia2.Border = Rectangle.TOP_BORDER;
                cellSubtotalVacia2.Border = Rectangle.TOP_BORDER;

                // Ajustar el tamaño de las celdas de la tabla de artículos (ancho uniforme para todas las columnas)
                int[] anchoArticulos = { 6, 50, 10, 6, 14, 14 }; // Tamaños de las celdas de la tabla artículos
                tablaArticulos.SetWidths(anchoArticulos); // Ajusta el tamaño de cada columna  

                // Añadir siempre las 6 columnas a la tabla
                tablaArticulos.AddCell(cellCodigo); // Agrega COLUMNA
                tablaArticulos.AddCell(cellDescripcion); // Agrega COLUMNA
                tablaArticulos.AddCell(cellCantidad); // Agrega COLUMNA
                tablaArticulos.AddCell(cellRevenimiento); // Agrega COLUMNA
                tablaArticulos.AddCell(cellPrecioF); // Agrega COLUMNA
                tablaArticulos.AddCell(cellSubtotalX); // Agrega COLUMNA

                int i = 0;
                double iva = 0, subtotal = 0, subtotal1 = 0, cantidad = 0;
                int cont = 1, dRows = 8;
                colorB = color2;

                for (i = 0; i < dtSolicitudDetalle.Rows.Count; i++)
                {
                    // Alternar color de fondo de las celdas para diferenciar filas
                    colorB = (colorB == color1) ? color2 : color1;

                    // Crear las celdas para la partida actual
                    PdfPCell cellCodigo2 = new PdfPCell(new Phrase(dtSolicitudDetalle.Rows[i]["NumeroPartida"].ToString(), fontTitulo));
                    PdfPCell cellDescripcion2 = new PdfPCell(new Phrase(dtSolicitudDetalle.Rows[i]["NombrePartida"].ToString(), fontTitulo));
                    PdfPCell cellCantidad2 = new PdfPCell(new Phrase(dtSolicitudDetalle.Rows[i]["unidad"].ToString(), fontTitulo));
                    PdfPCell cellRevenimiento2 = new PdfPCell(new Phrase(dtSolicitudDetalle.Rows[i]["cantidad"].ToString(), fontTitulo));
                    cantidad = double.Parse(dtSolicitudDetalle.Rows[i]["cantidad"].ToString());
                    PdfPCell cellPrecioF2 = new PdfPCell(new Phrase(decimal.Parse(dtSolicitudDetalle.Rows[i]["subtotal"].ToString()).ToString("#,##0.00"), fontTitulo));
                    subtotal1 = double.Parse(dtSolicitudDetalle.Rows[i]["subtotal"].ToString()) * double.Parse(dtSolicitudDetalle.Rows[i]["cantidad"].ToString());
                    PdfPCell cellSubtotalX2 = new PdfPCell(new Phrase(subtotal1.ToString("N2"), fontTitulo));
                    subtotal = subtotal + subtotal1;

                    // Configurar las propiedades de las celdas
                    cellCodigo2.HorizontalAlignment = Rectangle.ALIGN_CENTER;
                    cellCodigo2.BackgroundColor = colorC;
                    cellCodigo2.FixedHeight = 20f;
                    cellCodigo2.Border = 12;
                    cellCodigo2.BorderColor = new BaseColor(0, 0, 0);

                    cellDescripcion2.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    cellDescripcion2.BackgroundColor = colorC;
                    cellDescripcion2.Border = 12;
                    cellDescripcion2.BorderColor = new BaseColor(0, 0, 0);

                    cellCantidad2.HorizontalAlignment = Rectangle.ALIGN_CENTER;
                    cellCantidad2.BackgroundColor = colorC;
                    cellCantidad2.Border = 12;
                    cellCantidad2.BorderColor = new BaseColor(0, 0, 0);

                    cellRevenimiento2.HorizontalAlignment = Rectangle.ALIGN_CENTER;
                    cellRevenimiento2.BackgroundColor = colorC;
                    cellRevenimiento2.Border = 12;
                    cellRevenimiento2.BorderColor = new BaseColor(0, 0, 0);

                    cellPrecioF2.HorizontalAlignment = Rectangle.ALIGN_CENTER;
                    cellPrecioF2.BackgroundColor = colorC;
                    cellPrecioF2.Border = 12;
                    cellPrecioF2.BorderColor = new BaseColor(0, 0, 0);

                    cellSubtotalX2.HorizontalAlignment = Rectangle.ALIGN_CENTER;
                    cellSubtotalX2.BackgroundColor = colorC;
                    cellSubtotalX2.Border = 12;
                    cellSubtotalX2.BorderColor = new BaseColor(0, 0, 0);

                    // Agregar las celdas de la partida a la tabla
                    tablaArticulos.AddCell(cellCodigo2);
                    tablaArticulos.AddCell(cellDescripcion2);
                    tablaArticulos.AddCell(cellCantidad2);
                    tablaArticulos.AddCell(cellRevenimiento2);
                    tablaArticulos.AddCell(cellPrecioF2);
                    tablaArticulos.AddCell(cellSubtotalX2);

                    // Filtrar las tareas relacionadas con la partida actual
                    string numeroPartida = dtSolicitudDetalle.Rows[i]["NumeroPartida"].ToString();
                    var tareasPartida = dtDetallesPartida.AsEnumerable().Where(row => row["NumeroPartida"].ToString() == numeroPartida);

                    // Alternar color para las tareas
                    bool toggleColor = true; // Variable para alternar colores

                    foreach (var tarea in tareasPartida)
                    {
                        BaseColor tareaColor = toggleColor ? color1 : color2; // Alternar entre color1 y color2
                        toggleColor = !toggleColor; // Cambiar el estado para la siguiente tarea

                        PdfPCell PartidaN = new PdfPCell(new Phrase("".ToString(), fontTitulo));
                        PdfPCell tareaDescripcion = new PdfPCell(new Phrase(tarea["descripcion"].ToString(), fontTitulo));
                        PdfPCell tareaUnidad = new PdfPCell(new Phrase(tarea["unidad"].ToString(), fontTitulo));
                        PdfPCell tareaCantidad = new PdfPCell(new Phrase(tarea["cantidad"].ToString(), fontTitulo));
                        PdfPCell PrecioUnitarioTarea = new PdfPCell(new Phrase(tarea["TotalTarea"].ToString(), fontTitulo));
                        PdfPCell tareaTotalTarea = new PdfPCell(new Phrase("".ToString(), fontTitulo));

                        // Configurar propiedades para celdas de tareas
                        PartidaN.HorizontalAlignment = Element.ALIGN_LEFT;
                        PartidaN.BackgroundColor = tareaColor;
                        PartidaN.Border = 12;
                        PartidaN.BorderColor = new BaseColor(0, 0, 0);

                        tareaDescripcion.HorizontalAlignment = Element.ALIGN_LEFT;
                        tareaDescripcion.BackgroundColor = tareaColor;
                        tareaDescripcion.Border = 12;
                        tareaDescripcion.BorderColor = new BaseColor(0, 0, 0);

                        tareaUnidad.HorizontalAlignment = Element.ALIGN_CENTER;
                        tareaUnidad.BackgroundColor = tareaColor;
                        tareaUnidad.Border = 12;
                        tareaUnidad.BorderColor = new BaseColor(0, 0, 0);

                        tareaCantidad.HorizontalAlignment = Element.ALIGN_CENTER;
                        tareaCantidad.BackgroundColor = tareaColor;
                        tareaCantidad.Border = 12;
                        tareaCantidad.BorderColor = new BaseColor(0, 0, 0);

                        PrecioUnitarioTarea.HorizontalAlignment = Element.ALIGN_CENTER;
                        PrecioUnitarioTarea.BackgroundColor = tareaColor;
                        PrecioUnitarioTarea.Border = 12;
                        PrecioUnitarioTarea.BorderColor = new BaseColor(0, 0, 0);

                        tareaTotalTarea.HorizontalAlignment = Element.ALIGN_CENTER;
                        tareaTotalTarea.BackgroundColor = tareaColor;
                        tareaTotalTarea.Border = 12;
                        tareaTotalTarea.BorderColor = new BaseColor(0, 0, 0);

                        // Agregar las celdas de tareas a la tabla
                        tablaArticulos.AddCell(PartidaN); // Celda vacía para mantener la estructura
                        tablaArticulos.AddCell(tareaDescripcion);
                        tablaArticulos.AddCell(tareaUnidad);
                        tablaArticulos.AddCell(tareaCantidad);
                        tablaArticulos.AddCell(PrecioUnitarioTarea);
                        tablaArticulos.AddCell(tareaTotalTarea);
                    }
                }

                tablaArticulos.SpacingBefore = 20;
                document.Add(tablaArticulos);// Agrega la tabla al documento

                //-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

                double total = 0;
                iva = iva * subtotal;
                total = subtotal * cantidad;

                PdfPTable tablaTotalLetra = new PdfPTable(1);

                tablaTotalLetra.WidthPercentage = 100; //'Ancho de la tablas

                //celdas de la tabla fecha-------------------------------------------------------        
                PdfPCell Cellimp = new PdfPCell(new Phrase("IMPORTE CON LETRA", fontDatos3)); //Celda para guardar el texto CANTIDAD
                PdfPCell cellimp2 = new PdfPCell(new Phrase(enLetras(total.ToString("#,##0.00")), fontTitulo)); //celda pra guardar la fecha de facturacion        

                Cellimp.HorizontalAlignment = Rectangle.ALIGN_CENTER; //Aliniar
                                                                      //Cellimp.Border = Rectangle.NO_BORDER;
                Cellimp.BackgroundColor = new BaseColor(0, 102, 204); //Color del borde
                cellimp2.HorizontalAlignment = Rectangle.ALIGN_LEFT; //Mostrar los bordes seleccionados
                                                                     //cellimp2.Border = Rectangle.NO_BORDER;
                                                                     //Propiedades de la tabla SELLO---------------------------------------------------        
                tablaTotalLetra.AddCell(Cellimp); //Agrega COLUMNA
                tablaTotalLetra.AddCell(cellimp2); //Agrega COLUMNA

                tablaTotalLetra.SpacingBefore = 10;
                document.Add(tablaTotalLetra); // Agrega la tabla al documento

                //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

                Regex regHtml = new Regex("<[^>]*>");
                string observaciones = sObservaciones;
                string s = regHtml.Replace(observaciones, "").Replace("&", "").Replace("acute;", "").Replace("ntilde;", "ñ");

                observaciones = s;
                observaciones = "";
                //observaciones = observaciones + "\n" + TrasSeg + observacionesCot + "\n";

                PdfPCell cellImporteLetra = new PdfPCell(new Phrase("Observaciones:\n" + observaciones, fontObs)); //Celda para guardar el texto IMPORTE CON LETRA
                //PdfPCell cellSubtotal = new PdfPCell(new Phrase("Subtotal $:", fontDatos)); //Celda para guardar el texto SUB-TOTAL
                PdfPCell cellSubtotal = new PdfPCell(new Phrase("", fontDatos)); //Celda para guardar el texto SUB-TOTAL
                //PdfPCell cellSubtotal2 = new PdfPCell(new Phrase(subtotal.ToString("#,##0.00"), fontTitulo01));
                PdfPCell cellSubtotal2 = new PdfPCell(new Phrase("", fontTitulo01));
                PdfPCell cellretencion = new PdfPCell(new Phrase("Total $:", fontTitulo2)); //Celda para guardar el texto RETENCION
                PdfPCell cellretencion2 = new PdfPCell(new Phrase((total).ToString("#,##0.00"), fontTitulo0)); //Celda para guardar la retencion
                PdfPCell colV = new PdfPCell(new Phrase(" ", fontTitulo)); //Celda para guardar el texto IMPORTE CON LETRA
                                                                           //  PdfPCell colV2 = new PdfPCell(new Phrase(" ", fontTitulo)); //Celda para guardar el texto IMPORTE CON LETRA

                //Propuedades de la celdas de la tabla totales----------------------------------------
                cellImporteLetra.HorizontalAlignment = Rectangle.ALIGN_LEFT; //Aliniar
                cellImporteLetra.Rowspan = 4;
                cellImporteLetra.Border = Rectangle.NO_BORDER;
                //cellImporteLetra.BackgroundColor = new BaseColor(243, 108, 63); //Color del borde
                cellSubtotal.HorizontalAlignment = Rectangle.ALIGN_RIGHT; //Aliniar
                cellSubtotal.FixedHeight = 20f;
                cellSubtotal.Border = Rectangle.NO_BORDER;
                cellSubtotal2.HorizontalAlignment = Rectangle.ALIGN_RIGHT; //Aliniar
                cellSubtotal2.Border = Rectangle.NO_BORDER;


                cellretencion.HorizontalAlignment = Rectangle.ALIGN_RIGHT; //Aliniar
                cellretencion.Border = Rectangle.NO_BORDER;
                cellretencion.FixedHeight = 23f;
                cellretencion.BackgroundColor = new BaseColor(0, 0, 0); //Color del borde
                cellretencion2.HorizontalAlignment = Rectangle.ALIGN_RIGHT; //Aliniar
                cellretencion2.Border = Rectangle.NO_BORDER;
                cellretencion2.FixedHeight = 23f;
                cellretencion2.BackgroundColor = new BaseColor(0, 0, 0); //Color del borde
                colV.Border = Rectangle.NO_BORDER;

                colV.Colspan = 2;

                int[] anchoTotales = { 85, 16, 16 }; //'Tamaños de las celdas de la tabla totales

                PdfPTable tablaTotales = new PdfPTable(3);

                tablaTotales.WidthPercentage = 100; //'Ancho de la tablas
                tablaTotales.SetWidths(anchoTotales); //Ajusta el tamaño de cada columna
                tablaTotales.AddCell(cellImporteLetra); //Agrega COLUMNA
                                                        //tablaTotales.AddCell(celltotalLetra); //Agrega COLUMNA
                                                        //tablaTotales.AddCell(cellSubtotal); //Agrega COLUMNA
                                                        //tablaTotales.AddCell(cellSubtotal2); //Agrega COLUMNA
                                                        //    tablaTotales.AddCell(celliva); //Agrega COLUMNA
                                                        //    tablaTotales.AddCell(celliva2); //Agrega COLUMNA
                tablaTotales.AddCell(cellretencion); //Agrega COLUMNA
                tablaTotales.AddCell(cellretencion2); //Agrega COLUMNA
                                                      //tablaTotales.AddCell(colV);
                tablaTotales.SpacingBefore = 10;

                document.Add(tablaTotales); //Agregar la tabla al documento

                //informacion del contacto
                PdfPTable tablaContacto = new PdfPTable(2); // Cambiado a 2 columnas

                // Celda para conn1 (vendedor) a la derecha
                PdfPCell cellPagContN1 = new PdfPCell(new Phrase("Atentamente: " + dtSolicitud.Rows[0]["vendedor"].ToString(), fontTitulo01));
                cellPagContN1.HorizontalAlignment = Rectangle.ALIGN_RIGHT;
                cellPagContN1.Border = Rectangle.NO_BORDER;

                // Celda para w1 (nota) a la izquierda
                PdfPCell cellPagContW1 = new PdfPCell(new Phrase("Nota: Para ofrecerles un mejor servicio al momento de solicitar alguna cotización favor\nde enviar la información a la siguiente direccion: manovermx@gmail.com \n" + "\n", fontTitulo01));
                cellPagContW1.HorizontalAlignment = Rectangle.ALIGN_LEFT;
                cellPagContW1.Border = Rectangle.NO_BORDER;

                // Celda vacía para balancear la fila superior derecha
                PdfPCell cellVacia = new PdfPCell(new Phrase(" "));
                cellVacia.Border = Rectangle.NO_BORDER;

                // Celda para e1 debajo de w1
                PdfPCell cellPagContE1 = new PdfPCell(new Phrase("Vigencia de la cotización: 30 días hábiles. \n Los precios mostrados en esta cotizacion no incluyen IVA ", stylo31));
                cellPagContE1.HorizontalAlignment = Rectangle.ALIGN_RIGHT; // Alineación izquierda, debajo de w1
                cellPagContE1.Border = Rectangle.NO_BORDER;

                // Configuración de la tabla
                int[] anchoC = { 50, 50 }; // 50% para cada columna
                tablaContacto.WidthPercentage = 100; // Ancho de la tabla al 100%
                tablaContacto.SetWidths(anchoC); // Ajusta el tamaño de cada columna

                // Agregar celdas a la tabla
                tablaContacto.AddCell(cellPagContW1); // w1 a la izquierda
                tablaContacto.AddCell(cellPagContN1); // conn1 a la derecha
                tablaContacto.AddCell(cellPagContE1); // e1 debajo de w1
                tablaContacto.AddCell(cellVacia); // celda vacía para balancear la fila

                // Configurar espacio antes de la tabla y agregar al documento
                tablaContacto.SpacingBefore = 30;
                document.Add(tablaContacto); // Agregar tabla al documento


                PdfPTable tablaF = new PdfPTable(2);
                //tablaFoot.TotalWidth = document.PageSize.Width - document.LeftMargin - document.RightMargin;



                int[] anchoF = { 69, 31 };
                tablaF.WidthPercentage = 120; //'Ancho de la tablas
                tablaF.SetWidths(anchoF); //Ajusta el tamaño de cada columna
                tablaF.SpacingBefore = 30;
                document.Add(tablaF);//cerramos el documento

                //verificamos que el documento no esté abierto
                if (document.IsOpen())
                {
                    //si está abierto lo cerramos
                    document.Close();
                    // document.Dispose();
                }
                return "";
            }
            catch (Exception ex)
            {
                //si hubo un error, cerramos el archivo
                if (document.IsOpen())
                {
                    document.Close();
                    //document.Dispose();

                    return ex.Message.ToString();
                }

                return ex.Message.ToString();
            }
            finally
            {
                pdf = null;
                document = null;
            }
        }

        public string enLetras(string num)
        {
            string res = "";
            int entero;
            int decimales;
            double nro;

            try
            {
                nro = Convert.ToDouble(num);
            }
            catch
            {
                return "";
            }

            entero = Convert.ToInt32(Math.Truncate((nro)));
            decimales = Convert.ToInt32(Math.Round((nro - entero) * 100, 2));

            // Convertir la parte entera a texto
            res = toText(Convert.ToDouble(entero));

            // Agregar los centavos si existen
            if (decimales > 0)
            {
                res = res + " " + decimales.ToString() + "/100";
            }
            else
            {
                res = res + " 00/100";
            }

            return res;
        }
        private string toText(double value)
        {
            string Num2Text = "";

            value = Math.Truncate(value);

            if (value == 0) Num2Text = "CERO";
            else if (value == 1) Num2Text = "UNO";
            else if (value == 2) Num2Text = "DOS";
            else if (value == 3) Num2Text = "TRES";
            else if (value == 4) Num2Text = "CUATRO";
            else if (value == 5) Num2Text = "CINCO";
            else if (value == 6) Num2Text = "SEIS";
            else if (value == 7) Num2Text = "SIETE";
            else if (value == 8) Num2Text = "OCHO";
            else if (value == 9) Num2Text = "NUEVE";
            else if (value == 10) Num2Text = "DIEZ";
            else if (value == 11) Num2Text = "ONCE";
            else if (value == 12) Num2Text = "DOCE";
            else if (value == 13) Num2Text = "TRECE";
            else if (value == 14) Num2Text = "CATORCE";
            else if (value == 15) Num2Text = "QUINCE";
            else if (value < 20) Num2Text = "DIECI" + toText(value - 10);
            else if (value == 20) Num2Text = "VEINTE";
            else if (value < 30) Num2Text = "VEINTI" + toText(value - 20);
            else if (value == 30) Num2Text = "TREINTA";
            else if (value == 40) Num2Text = "CUARENTA";
            else if (value == 50) Num2Text = "CINCUENTA";
            else if (value == 60) Num2Text = "SESENTA";
            else if (value == 70) Num2Text = "SETENTA";
            else if (value == 80) Num2Text = "OCHENTA";
            else if (value == 90) Num2Text = "NOVENTA";
            else if (value < 100) Num2Text = toText(Math.Truncate(value / 10) * 10) + " Y " + toText(value % 10);
            else if (value == 100) Num2Text = "CIEN";
            else if (value < 200) Num2Text = "CIENTO" + toText(value - 100);
            else if ((value == 200) || (value == 300) || (value == 400) || (value == 600) || (value == 800)) Num2Text = toText(Math.Truncate(value / 100)) + "CIENTOS";
            else if (value == 500) Num2Text = "QUINIENTOS";
            else if (value == 700) Num2Text = "SETECIENTOS";
            else if (value == 900) Num2Text = "NOVECIENTOS";
            else if (value < 1000) Num2Text = toText(Math.Truncate(value / 100) * 100) + " " + toText(value % 100);
            else if (value == 1000) Num2Text = "MIL";
            else if (value < 2000) Num2Text = "MIL " + toText(value % 1000);
            else if (value < 1000000)
            {
                Num2Text = toText(Math.Truncate(value / 1000)) + " MIL";
                if ((value % 1000) > 0) Num2Text = Num2Text + " " + toText(value % 1000);
            }
            else if (value == 1000000) Num2Text = "UN MILLON";
            else if (value < 2000000) Num2Text = "UN MILLON " + toText(value % 1000000);
            else if (value < 1000000000000)
            {
                Num2Text = toText(Math.Truncate(value / 1000000)) + " MILLONES ";
                if ((value - Math.Truncate(value / 1000000) * 1000000) > 0) Num2Text = Num2Text + " " + toText(value - Math.Truncate(value / 1000000) * 1000000);
            }
            else if (value == 1000000000000) Num2Text = "UN BILLON";
            else if (value < 2000000000000) Num2Text = "UN BILLON " + toText(value - Math.Truncate(value / 1000000000000) * 1000000000000);
            else
            {
                Num2Text = toText(Math.Truncate(value / 1000000000000)) + " BILLONES";
                if ((value - Math.Truncate(value / 1000000000000) * 1000000000000) > 0) Num2Text = Num2Text + " " + toText(value - Math.Truncate(value / 1000000000000) * 1000000000000);
            }
            return Num2Text;
        }
    }
}