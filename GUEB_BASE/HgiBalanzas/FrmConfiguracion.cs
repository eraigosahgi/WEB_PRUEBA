using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HgiBalanzas
{
    public partial class FrmConfiguracion : Form
    {
        public List<objProducto> lista_de_productos = new List<objProducto>();
        public bool proceso_activo = false;
        public FrmConfiguracion()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Evento load para cargar datos de configuracion
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void FrmConfiguracion_Load(object sender, EventArgs e)
        {
            List<objBalanzas> lista_balanzas = new List<objBalanzas>();

            objBalanzas balanza = new objBalanzas();
            balanza.Id = 0;
            balanza.Descripcion = "seleccione la balanza";
            lista_balanzas.Add(balanza);

            balanza = new objBalanzas();
            balanza.Id = 1;
            balanza.Descripcion = "DIBAL";
            lista_balanzas.Add(balanza);

            balanza = new objBalanzas();
            balanza.Id = 2;
            balanza.Descripcion = "EPELSA";
            lista_balanzas.Add(balanza);

            CboBalanza.DataSource = lista_balanzas;
            CboBalanza.ValueMember = "Id";
            CboBalanza.DisplayMember = "Descripcion";

            ObtenerArchivoDeConfiguracion();

            dtgPruebaArchivos.Columns.Add("Bodega", "Bodega");
            dtgPruebaArchivos.Columns.Add("EAN", "EAN");
            dtgPruebaArchivos.Columns.Add("Vendedor", "Vendedor");
            dtgPruebaArchivos.Columns.Add("Producto", "Producto");
            dtgPruebaArchivos.Columns.Add("Cantidad", "Cantidad");
            ////V 1.8 Se hace ajuste para que permita tener pruductos tipo string y quitar ceros a la izquierda
            ////V 1.9 Se Agrega log al proceso
            ////V 2023.3 Se agrega vendedor
            this.Text = string.Format("Monitor de Balanzas V 2023.3.1");
        }

        /// <summary>
        /// Guardar configuracion de la balanza
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            GuardarConfiguracion();
        }

        /// <summary>
        /// Boton para consultar as bodegas
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnConsultarBodegas_Click(object sender, EventArgs e)
        {
            try
            {
                ConsultarBodegas();
                ConsultarUnidadMedidaUND();
                ConsultarUnidadMedidaGramos();
            }
            catch (Exception ex)
            {

                lblmensaje.Text = string.Format("Error: {0}", ex.Message);
            }
        }

        /// <summary>
        /// Objeto de bodegas con el que se cargan los combobox
        /// </summary>
        public class objBodegas
        {
            public string IntIdBodega { get; set; }
            public string StrBodega { get; set; }
            public string bodega { get; set; }
        }

        /// <summary>
        /// Objeto para el manejo de la unidad de medida
        /// </summary>
        public class objUnidadMedida
        {
            public string StrIdUnidad { get; set; }
            public string StrDescripcion { get; set; }

        }

        /// <summary>
        /// Objeto para el manejo de productos
        /// </summary>
        public class objProducto
        {
            public string StrIdProducto { get; set; }
            public string StrDescripcion { get; set; }
            public string StrUnidad { get; set; }

        }

        /// <summary>
        /// Obtiene la configuracion del archivo json para poblar el formulario
        /// </summary>
        public void ObtenerArchivoDeConfiguracion()
        {

            try
            {
                var ruta = Directory.GetCurrentDirectory();

                ruta += @"\ArchivoDeConfiguracion.json";

                string contenido_archivo;

                try
                {
                    using (var reader = new StreamReader(ruta))
                    {
                        contenido_archivo = reader.ReadToEnd();

                        estructura_configuracion configuracion = JsonConvert.DeserializeObject<estructura_configuracion>(contenido_archivo);

                        TxtTiempo.Text = configuracion.tiempo.ToString();
                        TxtUrlServicio.Text = configuracion.url_servicio;

                        CboBalanza.SelectedValue = configuracion.balanza;
                        TxtRutaArchivos.Text = configuracion.ruta_archivos;
                        TxtEANDesde.Text = configuracion.EAN_desde.ToString();
                        TxtEANHasta.Text = configuracion.EAN_hasta.ToString();

                        TxtProductoDesde.Text = configuracion.producto_desde.ToString();
                        TxtProductoHasta.Text = configuracion.producto_hasta.ToString();

                        TxtCantidadDesde.Text = configuracion.cantidad_desde.ToString();
                        TxtCantidadHasta.Text = configuracion.cantidad_hasta.ToString();

                        TxtVendedorDesde.Text = configuracion.vendedor_desde.ToString();
                        TxtVendedorHasta.Text = configuracion.vendedor_hasta.ToString();

                        try
                        {
                            CboUnidades.SelectedValue = "";
                            CboUNDGramos.SelectedValue = "";
                            CboUnidades.SelectedValue = configuracion.unidad_medida_und.ToString();
                            CboUNDGramos.SelectedValue = configuracion.unidad_medida_gramos.ToString();
                        }
                        catch (Exception)
                        {
                        }



                        CboBodega.SelectedValue = configuracion.bodega;
                        if (!string.IsNullOrEmpty(configuracion.url_servicio))
                        {
                            ConsultarBodegas(configuracion.bodega);
                            ConsultarProductos();
                        }

                        if (!string.IsNullOrEmpty(configuracion.url_servicio))
                        {
                            ConsultarUnidadMedidaUND(configuracion.unidad_medida_und);
                            ConsultarUnidadMedidaGramos(configuracion.unidad_medida_gramos);
                        }



                    }
                }
                catch (Exception ex)
                {
                    lblmensaje.Text = string.Format("Error al intentar obtener los datos del servicio : {0}", ex);
                }
            }
            catch (Exception e)
            {

            }

        }

        /// <summary>
        /// Guarda la configuracion de la balanza
        /// </summary>
        public void GuardarConfiguracion()
        {
            try
            {
                estructura_configuracion configuracion = new estructura_configuracion();
                int tiempo = 5;
                configuracion.tiempo = (string.IsNullOrWhiteSpace(TxtTiempo.Text)) ? tiempo : Convert.ToInt32(TxtTiempo.Text);
                configuracion.url_servicio = TxtUrlServicio.Text;

                try
                {
                    configuracion.bodega = CboBodega.SelectedValue.ToString();
                }
                catch (Exception)
                { }

                configuracion.balanza = Convert.ToInt32(CboBalanza.SelectedValue);
                configuracion.ruta_archivos = TxtRutaArchivos.Text;
                configuracion.EAN_desde = Convert.ToInt32(TxtEANDesde.Text);
                configuracion.EAN_hasta = Convert.ToInt32(TxtEANHasta.Text);

                configuracion.producto_desde = Convert.ToInt32(TxtProductoDesde.Text);
                configuracion.producto_hasta = Convert.ToInt32(TxtProductoHasta.Text);

                configuracion.cantidad_desde = Convert.ToInt32(TxtCantidadDesde.Text);
                configuracion.cantidad_hasta = Convert.ToInt32(TxtCantidadHasta.Text);

                try
                {
                    configuracion.vendedor_desde = Convert.ToInt32(TxtVendedorDesde.Text);
                    configuracion.vendedor_hasta = Convert.ToInt32(TxtVendedorHasta.Text);
                }
                catch (Exception)
                { }

                try
                {
                    configuracion.unidad_medida_und = CboUnidades.SelectedValue.ToString();
                    configuracion.unidad_medida_gramos = CboUNDGramos.SelectedValue.ToString();
                }
                catch (Exception)
                { }

                string contenido = JsonConvert.SerializeObject(configuracion);

                var ruta = Directory.GetCurrentDirectory();

                ruta += @"\ArchivoDeConfiguracion.json";

                FileStream fs = File.Create(ruta);
                fs.Close();

                StreamWriter sw = null;

                sw = new StreamWriter(ruta, true);

                sw.WriteLine(string.Format("{0}", contenido));

                sw.Close();

                MessageBox.Show("Datos guardados con exito");
            }
            catch (Exception ex)
            {
                lblmensaje.Text = string.Format("Error al guardar los datos: {0}", ex.Message);
            }

        }

        /// <summary>
        /// Consulta la lista de productos, para tener en memoria la unidad de medida de cada producto
        /// </summary>
        public void ConsultarProductos()
        {
            try
            {
                if (string.IsNullOrEmpty(TxtUrlServicio.Text))
                {
                    throw new ApplicationException("Debe especificar la ruta URL del Servicio");
                }

                HttpWebRequest request = (HttpWebRequest)HttpWebRequest.Create(string.Format("{0}/api/Productos/Consultar", TxtUrlServicio.Text));

                request.Method = "GET";
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;

                HttpWebResponse response = request.GetResponse() as HttpWebResponse;

                using (StreamReader vtStreamReader = new StreamReader(response.GetResponseStream()))
                {
                    string vcResult = null;
                    vcResult = vtStreamReader.ReadToEnd();
                    MemoryStream vtMemoryStream = new MemoryStream(Encoding.UTF8.GetBytes(vcResult));

                    DataContractJsonSerializer vtDeserializador = new DataContractJsonSerializer(typeof(List<objProducto>));
                    lista_de_productos = (List<objProducto>)vtDeserializador.ReadObject(vtMemoryStream);

                    vtMemoryStream.Close();


                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error: " + ex.Message);
            }
        }

        /// <summary>
        /// Consulta de Bodegas
        /// </summary>
        /// <param name="bodega"></param>
        public void ConsultarBodegas(string bodega = "")
        {
            try
            {
                if (string.IsNullOrEmpty(TxtUrlServicio.Text))
                {
                    throw new ApplicationException("Debe especificar la ruta URL del Servicio");
                }

                HttpWebRequest request = (HttpWebRequest)HttpWebRequest.Create(string.Format("{0}/api/Bodegas/Consultar", TxtUrlServicio.Text));

                request.Method = "GET";
                //request.ContentType = "application/json; charset=utf-8";
                //request.Accept = "application/json; charset=utf-8";

                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;

                HttpWebResponse response = request.GetResponse() as HttpWebResponse;

                using (StreamReader vtStreamReader = new StreamReader(response.GetResponseStream()))
                {
                    string vcResult = null;
                    vcResult = vtStreamReader.ReadToEnd();

                    MemoryStream vtMemoryStream = new MemoryStream(Encoding.UTF8.GetBytes(vcResult));

                    DataContractJsonSerializer vtDeserializador = new DataContractJsonSerializer(typeof(List<objBodegas>));
                    List<objBodegas> lista_bodegas = (List<objBodegas>)vtDeserializador.ReadObject(vtMemoryStream);

                    vtMemoryStream.Close();
                    CboBodega.DataSource = lista_bodegas;
                    CboBodega.ValueMember = "IntIdBodega";
                    CboBodega.DisplayMember = "bodega";

                }

                try
                {
                    if (!string.IsNullOrEmpty(bodega))
                    {
                        CboBodega.SelectedValue = bodega;
                    }
                }
                catch (Exception)
                {

                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error: " + ex.Message);
            }
        }

        public void ConsultarUnidadMedidaUND(string UndMedidaUnidad = "")
        {
            try
            {
                if (string.IsNullOrEmpty(TxtUrlServicio.Text))
                {
                    throw new ApplicationException("Debe especificar la ruta URL del Servicio");
                }

                HttpWebRequest request = (HttpWebRequest)HttpWebRequest.Create(string.Format("{0}/api/UnidadMedida/Consultar", TxtUrlServicio.Text));

                request.Method = "GET";
                //request.ContentType = "application/json; charset=utf-8";
                //request.Accept = "application/json; charset=utf-8";

                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;

                HttpWebResponse response = request.GetResponse() as HttpWebResponse;

                using (StreamReader vtStreamReader = new StreamReader(response.GetResponseStream()))
                {
                    string vcResult = null;
                    vcResult = vtStreamReader.ReadToEnd();
                    MemoryStream vtMemoryStream = new MemoryStream(Encoding.UTF8.GetBytes(vcResult));

                    DataContractJsonSerializer vtDeserializador = new DataContractJsonSerializer(typeof(List<objUnidadMedida>));
                    List<objUnidadMedida> lista_unidad_medida = (List<objUnidadMedida>)vtDeserializador.ReadObject(vtMemoryStream);


                    vtMemoryStream.Close();

                    //Unidades
                    CboUnidades.DataSource = lista_unidad_medida;
                    CboUnidades.ValueMember = "StrIdUnidad";
                    CboUnidades.DisplayMember = "StrDescripcion";

                    try
                    {
                        if (!string.IsNullOrEmpty(UndMedidaUnidad))
                        {
                            CboUnidades.SelectedValue = UndMedidaUnidad;
                        }

                    }
                    catch (Exception)
                    {

                    }

                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error: " + ex.Message);
            }
        }

        public void ConsultarUnidadMedidaGramos(string UndMedidaUnidad = "")
        {
            try
            {
                if (string.IsNullOrEmpty(TxtUrlServicio.Text))
                {
                    throw new ApplicationException("Debe especificar la ruta URL del Servicio");
                }

                HttpWebRequest request = (HttpWebRequest)HttpWebRequest.Create(string.Format("{0}/api/UnidadMedida/Consultar", TxtUrlServicio.Text));

                request.Method = "GET";
                //request.ContentType = "application/json; charset=utf-8";
                //request.Accept = "application/json; charset=utf-8";

                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;

                HttpWebResponse response = request.GetResponse() as HttpWebResponse;

                using (StreamReader vtStreamReader = new StreamReader(response.GetResponseStream()))
                {
                    string vcResult = null;
                    vcResult = vtStreamReader.ReadToEnd();
                    MemoryStream vtMemoryStream = new MemoryStream(Encoding.UTF8.GetBytes(vcResult));

                    DataContractJsonSerializer vtDeserializador = new DataContractJsonSerializer(typeof(List<objUnidadMedida>));
                    List<objUnidadMedida> lista_unidad_medida = (List<objUnidadMedida>)vtDeserializador.ReadObject(vtMemoryStream);


                    vtMemoryStream.Close();

                    //Unidades
                    CboUNDGramos.DataSource = lista_unidad_medida;
                    CboUNDGramos.ValueMember = "StrIdUnidad";
                    CboUNDGramos.DisplayMember = "StrDescripcion";

                    try
                    {
                        if (!string.IsNullOrEmpty(UndMedidaUnidad))
                        {
                            CboUNDGramos.SelectedValue = UndMedidaUnidad;
                        }

                    }
                    catch (Exception)
                    {

                    }

                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error: " + ex.Message);
            }
        }





        private void BtnIniciar_Click(object sender, EventArgs e)
        {
            try
            {

                if (Convert.ToInt32(TxtTiempo.Text) > 0)
                {
                    if (!timerProceso.Enabled)
                    {
                        BtnIniciar.Text = "Detener";
                        timerProceso.Interval = Convert.ToInt32(TxtTiempo.Text) * 1000;
                        timerProceso.Enabled = true;
                        lblmensaje.Text = "Se ha iniciado el proceso";
                    }
                    else
                    {
                        timerProceso.Enabled = false;
                        timerProceso.Interval = Convert.ToInt32(TxtTiempo.Text) * 1000;
                        BtnIniciar.Text = "Iniciar";
                        lblmensaje.Text = "Se ha detenido el proceso";
                    }
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Validar tiempo en segundos");
                timerProceso.Enabled = false;
            }
        }

        /// <summary>
        /// Procesar archivos
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void timerProceso_Tick(object sender, EventArgs e)
        {
            ///DIBAL
            if (CboBalanza.SelectedValue.Equals(1))
            {
                ProcesoBalanzaDIBAL(true);
            }

            ///EPELSA
            if (CboBalanza.SelectedValue.Equals(2))
            {
                ProcesoBalanzaEPELSA(true);
            }

            lblmensaje.Text = string.Format("Procesar el archivo {0} ", DateTime.Now);
        }

        /// <summary>
        /// Proceso de recogida de archivos para enviarlos al servicio de recepcion de registros de la balanza EPELSA
        /// </summary>
        /// <param name="produccion"></param>
        public void ProcesoBalanzaEPELSA(bool produccion = false)
        {

            Almacenar(string.Format("inicio el proceso {0}", GetFecha()));
            dtgPruebaArchivos.DataSource = null;
            dtgPruebaArchivos.Rows.Clear();
            objRegistro registro = new objRegistro();
            try
            {
                var ruta_archivos = TxtRutaArchivos.Text;

                string dia = DateTime.Now.Day.ToString("d2");

                dia = string.Format("*.{0}*", dia);

                string[] archivos = Directory.GetFiles(ruta_archivos, dia);

                List<objRegistro> lista = new List<objRegistro>();
                List<objRegistro> lista_devoluciones = new List<objRegistro>();

                foreach (string ruta in archivos)
                {
                    Almacenar(string.Format("ruta {0}", ruta));
                    var fi = new System.IO.FileInfo(ruta);

                    lista = new List<objRegistro>();
                    lista_devoluciones = new List<objRegistro>();
                    //Vendedor
                    string vendedor = "0";

                    foreach (string linea in System.IO.File.ReadLines(fi.FullName))
                    {
                        try
                        {


                            Almacenar(string.Format("linea {0}", linea));

                            if (linea.Substring(0, 1) == "H")
                            {
                                vendedor = linea.Substring(Convert.ToInt32(TxtVendedorDesde.Text), Convert.ToInt32(TxtVendedorHasta.Text));
                            }

                            //Validamos si la linea contiene en el primer caracter la letra L, entonces podemos estar seguros que la linea es un producto	
                            //Pero aqui vamos a gaurdar todos los productos con devoluciones para luego eliminarlos de la lista general						
                            if (linea.Substring(0, 1) == "L" && linea.Substring(48, 1) == "S")
                            {
                                registro = new objRegistro();
                                registro.id = Convert.ToInt32(linea.Substring(16, 3));
                                registro.IntBodega = CboBodega.SelectedValue.ToString();
                                registro.StrEANDoc = Convert.ToInt32(fi.Name.Substring(Convert.ToInt32(TxtEANDesde.Text), Convert.ToInt32(TxtEANHasta.Text)).ToString()).ToString();

                                ////registro.StrProducto = Convert.ToInt32(linea.Substring(Convert.ToInt32(TxtProductoDesde.Text), Convert.ToInt32(TxtProductoHasta.Text))).ToString();
                                registro.StrProducto = linea.Substring(Convert.ToInt32(TxtProductoDesde.Text), Convert.ToInt32(TxtProductoHasta.Text)).ToString();
                                ///Se coloca el producto como string y luego se eliminan los ceros a la izquierda
                                registro.StrProducto = registro.StrProducto.TrimStart('0');

                                string cantidad = linea.Substring(Convert.ToInt32(TxtCantidadDesde.Text), Convert.ToInt32(TxtCantidadHasta.Text));
                                string cantidad_definitiva = string.Empty;

                                cantidad = cantidad.Replace(".", ",");
                                registro.IntCantidad = Convert.ToDouble(cantidad);
                                registro.StrVendedor = vendedor.TrimStart('0');
                                lista_devoluciones.Add(registro);
                            }



                            //Validamos si la linea contiene en el primer caracter la letra L, entonces podemos estar seguros que la linea es un producto							
                            if (linea.Substring(0, 1) == "L" && linea.Substring(48, 1) == "N")
                            {
                                registro = new objRegistro();
                                registro.id = Convert.ToInt32(linea.Substring(16, 3));
                                registro.IntBodega = CboBodega.SelectedValue.ToString();
                                registro.StrEANDoc = Convert.ToInt32(fi.Name.Substring(Convert.ToInt32(TxtEANDesde.Text), Convert.ToInt32(TxtEANHasta.Text)).ToString()).ToString();

                                //registro.StrProducto = Convert.ToInt32(linea.Substring(Convert.ToInt32(TxtProductoDesde.Text), Convert.ToInt32(TxtProductoHasta.Text))).ToString();
                                registro.StrProducto = linea.Substring(Convert.ToInt32(TxtProductoDesde.Text), Convert.ToInt32(TxtProductoHasta.Text)).ToString();
                                ///Se coloca el producto como string y luego se eliminan los ceros a la izquierda
                                registro.StrProducto = registro.StrProducto.TrimStart('0');

                                string cantidad = linea.Substring(Convert.ToInt32(TxtCantidadDesde.Text), Convert.ToInt32(TxtCantidadHasta.Text));
                                string cantidad_definitiva = string.Empty;

                                cantidad = cantidad.Replace(".", ",");
                                registro.IntCantidad = Convert.ToDouble(cantidad);
                                registro.StrVendedor = vendedor.TrimStart('0');
                                lista.Add(registro);
                            }
                        }
                        catch (Exception ex)
                        {
                            Almacenar(string.Format("Error en foreach (string linea in System.IO.File.ReadLines(fi.FullName)) de ProcesoBalanzaEPELSA {0}", ex.Message));
                            //Almacenar el log de errores del proceso
                        }
                    }

                    //Eliminamos los productos devueltos de la lista de productos vendidos
                    foreach (var item in lista_devoluciones)
                    {
                        var item_eliminado = lista.Where((x => x.id == item.id)).FirstOrDefault();
                        lista.Remove(item_eliminado);
                    }

                    //llenar Data GridView
                    if (!produccion)
                    {
                        foreach (var item in lista)
                        {
                            dtgPruebaArchivos.Rows.Add(item.IntBodega, item.StrEANDoc, item.StrVendedor, item.StrProducto, item.IntCantidad);
                        }
                    }

                    //Si es produccion, entonces envia los datos al servicio
                    //de lo contrario, llena el data grid
                    if (produccion)
                    {
                        Almacenar(string.Format("produccion {0}", produccion));
                        if (GuardarRegistroBalanza(lista))
                        {
                            Almacenar(string.Format("Eliminar Archivo {0}", fi.FullName));
                            //Si se procesa correctamente, se debe eliminar el archivo para que no lo procese de manera infinita
                            File.Delete(fi.FullName);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Almacenar(string.Format("Error en ProcesoBalanzaEPELSA {0}", ex.Message));
                lblmensaje.Text = string.Format("Error al procesar el archivo {0} Fecha{1} Error{2}", registro.StrEANDoc, DateTime.Now, ex.Message);
            }

        }

        /// <summary>
        /// Proceso de recogida de archivos para enviarlos al servicio de recepcion de registros de la balanza DIBAL
        /// </summary>
        /// <param name="produccion"></param>
        public void ProcesoBalanzaDIBAL(bool produccion = false)
        {

            Almacenar(string.Format("inicio el proceso {0}", GetFecha()));
            dtgPruebaArchivos.DataSource = null;
            dtgPruebaArchivos.Rows.Clear();
            objRegistro registro = new objRegistro();
            try
            {
                var ruta_archivos = TxtRutaArchivos.Text;

                string[] archivos = Directory.GetFiles(ruta_archivos, "*.txt");

                List<objRegistro> lista = new List<objRegistro>();


                foreach (string ruta in archivos)
                {
                    Almacenar(string.Format("ruta {0}", ruta));

                    var fi = new System.IO.FileInfo(ruta);

                    lista = new List<objRegistro>();

                    foreach (string linea in System.IO.File.ReadLines(fi.FullName))
                    {
                        try
                        {
                            Almacenar(string.Format("linea {0}", linea));
                            registro = new objRegistro();
                            registro.IntBodega = CboBodega.SelectedValue.ToString();
                            registro.StrEANDoc = Convert.ToInt32(fi.Name.Substring(Convert.ToInt32(TxtEANDesde.Text), Convert.ToInt32(TxtEANHasta.Text)).ToString()).ToString();

                            registro.StrProducto = linea.Substring(Convert.ToInt32(TxtProductoDesde.Text), Convert.ToInt32(TxtProductoHasta.Text)).ToString();
                            ///Se coloca el producto como string y luego se eliminan los ceros a la izquierda
                            registro.StrProducto = registro.StrProducto.TrimStart('0');

                            string cantidad = linea.Substring(Convert.ToInt32(TxtCantidadDesde.Text), Convert.ToInt32(TxtCantidadHasta.Text));

                            double cantidad_t = 0;

                            objProducto producto = lista_de_productos.Where(x => x.StrIdProducto == registro.StrProducto).FirstOrDefault();

                            //Unidad
                            if (producto.StrUnidad == CboUnidades.SelectedValue.ToString())
                            {
                                cantidad_t = Convert.ToDouble(cantidad);
                            }
                            else
                            {
                                cantidad_t = Convert.ToDouble(cantidad) / 1000;
                            }

                            registro.IntCantidad = cantidad_t;

                            //Vendedor
                            string vendedor = "0";
                            registro.StrVendedor = vendedor;
                            try
                            {
                                vendedor = linea.Substring(Convert.ToInt32(TxtVendedorDesde.Text), Convert.ToInt32(TxtVendedorHasta.Text));
                                registro.StrVendedor = vendedor.TrimStart('0');
                            }
                            catch (Exception)
                            { }

                            lista.Add(registro);

                            //llenar Data GridView
                            if (!produccion)
                            {
                                dtgPruebaArchivos.Rows.Add(registro.IntBodega, registro.StrEANDoc, registro.StrVendedor, registro.StrProducto, registro.IntCantidad);
                            }

                        }
                        catch (Exception ex)
                        {
                            Almacenar(string.Format("Error en foreach (string linea in System.IO.File.ReadLines(fi.FullName)) de ProcesoBalanzaDIBAL {0}", ex.Message));
                            //Almacenar el log de errores del proceso
                        }
                    }
                    //Si es produccion, entonces envia los datos al servicio
                    //de lo contrario, llena el data grid
                    if (produccion)
                    {
                        Almacenar(string.Format("produccion {0}", produccion));
                        if (GuardarRegistroBalanza(lista))
                        {
                            Almacenar(string.Format("Eliminar Archivo {0}", fi.FullName));
                            //Si se procesa correctamente, se debe eliminar el archivo para que no lo procese de manera infinita
                            File.Delete(fi.FullName);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Almacenar(string.Format("Error en ProcesoBalanzaDIBAL {0}", ex.Message));
                lblmensaje.Text = string.Format("Error al procesar el archivo {0} Fecha{1} Error{2}", registro.StrEANDoc, DateTime.Now, ex.Message);
            }

        }
        /// <summary>
        /// Envia el contenido del archivo 
        /// </summary>
        /// <param name="registro"></param>
        public bool GuardarRegistroBalanza(List<objRegistro> registro)
        {

            try
            {
                Almacenar(string.Format("TxtUrlServicio.Text {0}", TxtUrlServicio.Text));

                Almacenar(string.Format("registro {0}", registro));

                if (!string.IsNullOrEmpty(TxtUrlServicio.Text) && registro.Count > 0)
                {

                    string strregistro = JsonConvert.SerializeObject(registro);
                    //var data = Encoding.ASCII.GetBytes(strregistro);

                    HttpWebRequest request = (HttpWebRequest)WebRequest.Create(string.Format("{0}/api/Balanzas/GuardarRegistro", TxtUrlServicio.Text));

                    request.Method = "POST";
                    request.ContentType = "application/json; charset=utf-8";
                    request.Accept = "application/json; charset=utf-8";

                    System.Text.UTF8Encoding encoding = new System.Text.UTF8Encoding();
                    byte[] bytes = encoding.GetBytes(strregistro);

                    request.ContentLength = bytes.Length;

                    using (Stream requestStream = request.GetRequestStream())
                    {
                        requestStream.Write(bytes, 0, bytes.Length);
                    }
                    string resp = string.Empty;

                    HttpWebResponse response = request.GetResponse() as HttpWebResponse;

                    Almacenar(string.Format("response {0}", response.StatusCode));

                    if (response.StatusCode == HttpStatusCode.OK)
                    {

                        using (StreamReader vtStreamReader = new StreamReader(response.GetResponseStream()))
                        {

                            string vcResult = null;
                            vcResult = vtStreamReader.ReadToEnd();
                            Almacenar(string.Format("vcResult {0}", vcResult));
                            lblmensaje.Text = string.Format("Archivo procesado {0} Fecha{1}", registro.FirstOrDefault().StrEANDoc, DateTime.Now);

                            return true;
                        }
                    }
                }
                return false;
            }
            catch (Exception ex)
            {
                Almacenar(string.Format("Error en el proceso de envio al servicio {0}", ex.Message));
                lblmensaje.Text = string.Format("Error al procesar el archivo {0} Fecha{1} Error{2}", registro.FirstOrDefault().StrEANDoc, DateTime.Now, ex.Message);
                return false;
            }
        }

        #region Objetos
        /// <summary>
        /// Objeto para la lista de balanzas
        /// </summary>
        public class objBalanzas
        {
            public int Id { get; set; }
            public string Descripcion { get; set; }

        }

        /// <summary>
        /// Estrutura Json para leer datos de configuracion
        /// </summary>
        public class estructura_configuracion
        {
            public int tiempo { get; set; }
            public string url_servicio { get; set; }
            public string bodega { get; set; }
            public int balanza { get; set; }
            public string ruta_archivos { get; set; }
            public int EAN_desde { get; set; }
            public int EAN_hasta { get; set; }
            public int producto_desde { get; set; }
            public int producto_hasta { get; set; }
            public int cantidad_desde { get; set; }
            public int cantidad_hasta { get; set; }
            public int vendedor_desde { get; set; }
            public int vendedor_hasta { get; set; }
            public string unidad_medida_und { get; set; }
            public string unidad_medida_gramos { get; set; }
            public List<objBodegas> lista_transacciones { get; set; }
        }

        public class objRegistro
        {
            public int id { get; set; }
            public string IntBodega { get; set; }
            public string StrEANDoc { get; set; }
            public string StrProducto { get; set; }
            public string StrVendedor { get; set; }
            public double IntCantidad { get; set; }
        }


        #endregion

        private void BtnPrueba_Click(object sender, EventArgs e)
        {
            ///DIBAL
            if (CboBalanza.SelectedValue.Equals(1))
            {
                ProcesoBalanzaDIBAL(false);
            }

            ///EPELSA
            if (CboBalanza.SelectedValue.Equals(2))
            {
                ProcesoBalanzaEPELSA(false);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

            TxtTiempo.Text = "5";
            ///DIBAL
            if (CboBalanza.SelectedValue.Equals(0))
            {
                lblmensaje.Text = "Debe seleccionar la balanza para poder configurar los valores por defecto";
            }
            ///DIBAL
            if (CboBalanza.SelectedValue.Equals(1))
            {
                TxtEANDesde.Text = "0";
                TxtEANHasta.Text = "5";

                TxtProductoDesde.Text = "0";
                TxtProductoHasta.Text = "5";

                TxtCantidadDesde.Text = "5";
                TxtCantidadHasta.Text = "6";


            }

            ///EPELSA
            if (CboBalanza.SelectedValue.Equals(2))
            {
                TxtEANDesde.Text = "2";
                TxtEANHasta.Text = "4";

                TxtProductoDesde.Text = "19";
                TxtProductoHasta.Text = "4";

                TxtCantidadDesde.Text = "31";
                TxtCantidadHasta.Text = "7";
            }

        }

        private void CboBalanza_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (CboBalanza.SelectedValue.Equals(1))
            {

                lblImporteTotal.Visible = true;
                lblimportedesde.Visible = true;
                CboUnidades.Visible = true;
                lblimportehasta.Visible = true;
                CboUNDGramos.Visible = true;
            }

            if (CboBalanza.SelectedValue.Equals(2))
            {
                lblImporteTotal.Visible = false;
                lblimportedesde.Visible = false;
                CboUnidades.Visible = false;
                lblimportehasta.Visible = false;
                CboUNDGramos.Visible = false;
            }

        }

        public void Almacenar(object mensaje)
        {

            if (ChkLog.Checked)
            {
                StreamWriter sw = null;

                try
                {
                    // obtiene la ruta del archivo de auditoria
                    string ruta_log = string.Format(@"{0}\logs\", ObtenerDirectorioRaiz());

                    // asegura la existencia del archivo
                    CrearDirectorio(ruta_log);

                    // ruta completa del archivo de auditoria
                    ruta_log = string.Format("{0}{1}_{2}.txt", ruta_log, "Balanza", GetFecha().ToString(formato_fecha_hginet));

                    // asegura la creación del archivo de auditoría
                    Crear(ruta_log);

                    // valida la existencia del archivo
                    if (!ValidarExistencia(ruta_log))
                        throw new ApplicationException("Error al obtener la ruta del archivo de log.");

                    sw = new StreamWriter(ruta_log, true);

                    sw.WriteLine(string.Format("{0}", mensaje));
                    // sw.Flush(); para borrar lo que ya esta escrito
                    sw.Close();

                }
                catch (Exception excepcion)
                {

                }
            }

        }

        public static string ObtenerDirectorioRaiz()
        {
            return AppDomain.CurrentDomain.BaseDirectory;
        }

        public static string CrearDirectorio(string ruta)
        {
            if (!ruta.EndsWith(@"\"))
                ruta = string.Format(@"{0}\", ruta);

            if (!Directory.Exists(ruta))
                Directory.CreateDirectory(ruta);

            return ruta;
        }

        public static DateTime GetFecha()
        {
            TimeZoneInfo timeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById("SA Pacific Standard Time");
            return TimeZoneInfo.ConvertTime(DateTime.Now, timeZoneInfo);
        }

        public static readonly string formato_fecha_hginet = @"yyyy-MM-dd";

        public static bool Crear(string ruta)
        {
            if (!File.Exists(ruta))
            {
                FileStream fs = File.Create(ruta);
                fs.Close();
            }
            return true;
        }

        public static bool ValidarExistencia(string ruta)
        {
            if (File.Exists(ruta))
                return true;
            else
                return false;
        }
    }
}
