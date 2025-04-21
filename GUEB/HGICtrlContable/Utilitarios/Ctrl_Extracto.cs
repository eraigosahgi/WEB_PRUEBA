using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using HGICtrlUtilidades;
using HGICtrlUtilidades.Funciones;
using HGICtrlUtilidades.ManejoDatos;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


//MODIFICAR EL NAMESPACE DEPENDIENTO DEL PROYECTO
namespace HGICtrlAdministrativo
{
    public class Ctrl_Extracto : BaseObject<TblExtracto>
    {

        #region Constructores 

        public Ctrl_Extracto(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Insertar
        /// <summary>
        /// Agrega un nuevo registro en TblExtracto
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblExtracto Insertar(TblExtracto objeto)
        {
            TblExtracto objeto_retorno = null;

            objeto.IntEmpresa = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
            objeto.IntAno = autenticacion.App_Parametros.UsuarioAnyo;
            objeto.IntPeriodo = autenticacion.App_Parametros.UsuarioPeriodo;

            if (objeto.StrConcepto == null)
            {
                objeto.StrConcepto = "0";
            }

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = this.Add(objeto);
            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
        }
        #endregion

        #region Importar
        /// <summary>
        /// Origen ImpBancolombia
        /// </summary>
        /// <returns></returns>
        public void ImpBancolombia(string banco, string ruta, int decimales, ModeloAutenticacion auth)
        {

            int PosFecha = 0;
            int PosDocumento = 0;
            int PosValor = 0;
            int PosDetalle = 0;
            int PosTipo = 0;
            int PosCD = 0;

            try
            {
                char delimitador = ',';
                List<string> encabezado = new List<string> { "Fecha", "Cuenta", "Consecutivo", "1", "Oficina", "Tipo", "Descripcion", "Documento", "Valor", "Oficina2", "C/D" };
                for (int i = 0; i < encabezado.Count; i++)
                {
                    var caso = encabezado[i];
                    switch (caso)
                    {
                        case "Fecha":
                            PosFecha = i;
                            break;
                        case "Documento":
                            PosDocumento = i;
                            break;
                        case "Valor":
                            PosValor = i;
                            break;
                        case "Descripcion":
                            PosDetalle = i;
                            break;
                        case "Tipo":
                            PosTipo = i;
                            break;
                        case "C/D":
                            PosCD = i;
                            break;
                    }
                }

                var datos = ruta.Split(',');
                byte[] bytes = Convert.FromBase64String(datos[1]);
                MemoryStream ms = new MemoryStream(bytes);
                StreamReader sr = new StreamReader(ms);
                string[] aDatos;

                while ((sr.Peek() >= 0))
                {
                    aDatos = sr.ReadLine().Split(delimitador);
                    DateTime DatFecha = Cl_Fecha.FechaDeTexto(aDatos[PosFecha].ToString(), 1, auth.App_Parametros.UsuarioAnyo);
                    string IntDocumento = (aDatos[PosDocumento]).ToString().Trim();
                    decimal IntValor = Convert.ToDecimal(aDatos[PosValor], CultureInfo.InvariantCulture);
                    IntValor = Math.Round(IntValor, System.Convert.ToInt32(decimales));
                    string StrDetalle = aDatos[PosDetalle].ToString().Trim();
                    string StrConcepto = aDatos[PosTipo].ToString().Trim();

                    TblExtracto objeto = new TblExtracto();

                    if (StrConcepto != "0")
                    {
                        objeto.StrBanco = banco;
                        objeto.StrDocumento = IntDocumento;
                        objeto.StrConcepto = StrConcepto;
                        objeto.IntValor = IntValor;
                        objeto.DatFecha = DatFecha;
                        objeto.StrDetalle = StrDetalle;

                        Insertar(objeto);
                    }
                }

                sr.Close();

            }
            catch (Exception)
            {
                throw new ApplicationException("Formato no compatible");
            }

        }

        /// <summary>
        /// Origen ImpBancolombiaLeg
        /// </summary>
        /// <returns></returns>
        public void ImpBancolombiaLeg(string banco, string ruta, int decimales, ModeloAutenticacion auth)
        {

            int PosFecha = 0;
            int PosDocumento = 0;
            int PosValor = 0;
            int PosDetalle = 0;
            int PosTipo = 0;
            int PosCD = 0;

            try
            {
                char delimitador = ',';
                List<string> encabezado = new List<string> { "Fecha", "Cuenta", "Consecutivo", "1", "Oficina", "Documento", "Descripcion", "Descripcion1", "0", "Valor", "Oficina2", "C/D", "Valor2" };
                for (int i = 0; i < encabezado.Count; i++)
                {
                    var caso = encabezado[i];
                    switch (caso)
                    {
                        case "Fecha":
                            PosFecha = i;
                            break;
                        case "Documento":
                            PosDocumento = i;
                            break;
                        case "Valor":
                            PosValor = i;
                            break;
                        case "Descripcion":
                            PosDetalle = i;
                            break;
                        case "Tipo":
                            PosTipo = i;
                            break;
                        case "C/D":
                            PosCD = i;
                            break;
                    }
                }

                var datos = ruta.Split(',');
                byte[] bytes = Convert.FromBase64String(datos[1]);
                MemoryStream ms = new MemoryStream(bytes);
                StreamReader sr = new StreamReader(ms);
                string[] aDatos;

                while ((sr.Peek() >= 0))
                {
                    aDatos = sr.ReadLine().Split(delimitador);
                    DateTime DatFecha = Cl_Fecha.FechaDeTexto(aDatos[PosFecha].ToString(), 3, auth.App_Parametros.UsuarioAnyo);
                    string IntDocumento = (aDatos[PosDocumento]).ToString().Trim();
                    decimal IntValor = Convert.ToDecimal(aDatos[PosValor], CultureInfo.InvariantCulture);
                    IntValor = Math.Round(IntValor, System.Convert.ToInt32(decimales));
                    string StrDetalle = aDatos[PosDetalle].ToString().Trim();
                    string StrConcepto = aDatos[PosTipo].ToString().Trim();

                    TblExtracto objeto = new TblExtracto();

                    if (IntDocumento != "0")
                    {

                        objeto.StrBanco = banco;
                        objeto.StrDocumento = IntDocumento;
                        objeto.StrConcepto = StrConcepto;
                        objeto.IntValor = IntValor;
                        objeto.DatFecha = DatFecha;
                        objeto.StrDetalle = StrDetalle;

                        Insertar(objeto);
                    }
                }
                sr.Close();
            }
            catch (Exception)
            {
                throw new ApplicationException("Formato no compatible");
            }

        }


        /// <summary>
        /// Origen ImpBancolombiaLeg
        /// </summary>
        /// <returns></returns>
        public void ImpBancolombiaMov(string banco, string ruta, int decimales, ModeloAutenticacion auth)
        {

            int PosFecha = 0;
            int PosDocumento = 0;
            int PosValor = 0;
            int PosDetalle = 0;
            int PosTipo = 0;
            int PosCD = 0;

            try
            {
                char delimitador = ',';
                List<string> encabezado = new List<string> { "Cuenta", "Oficina", "1", "Fecha", "Espacio1", "Valor", "Documento", "Descripcion", "Descripcion1" };
                for (int i = 0; i < encabezado.Count; i++)
                {
                    var caso = encabezado[i];
                    switch (caso)
                    {
                        case "Fecha":
                            PosFecha = i;
                            break;
                        case "Documento":
                            PosDocumento = i;
                            break;
                        case "Valor":
                            PosValor = i;
                            break;
                        case "Descripcion":
                            PosDetalle = i;
                            break;
                        case "Tipo":
                            PosTipo = i;
                            break;
                        case "C/D":
                            PosCD = i;
                            break;
                    }
                }

                var datos = ruta.Split(',');
                byte[] bytes = Convert.FromBase64String(datos[1]);
                MemoryStream ms = new MemoryStream(bytes);
                StreamReader sr = new StreamReader(ms);
                string[] aDatos;

                while ((sr.Peek() >= 0))
                {
                    aDatos = sr.ReadLine().Split(delimitador);
                    DateTime DatFecha = Cl_Fecha.FechaDeTexto(aDatos[PosFecha].ToString(), 1, auth.App_Parametros.UsuarioAnyo);
                    string IntDocumento = (aDatos[PosDocumento]).ToString().Trim();
                    decimal IntValor = Convert.ToDecimal(aDatos[PosValor], CultureInfo.InvariantCulture);
                    IntValor = Math.Round(IntValor, System.Convert.ToInt32(decimales));
                    string StrDetalle = aDatos[PosDetalle].ToString().Trim();

                    TblExtracto objeto = new TblExtracto();

                    if (IntDocumento != "0")
                    {

                        objeto.StrBanco = banco;
                        objeto.StrDocumento = IntDocumento;
                        objeto.IntValor = IntValor;
                        objeto.DatFecha = DatFecha;
                        objeto.StrDetalle = StrDetalle;

                        Insertar(objeto);
                    }

                }

                sr.Close();

            }
            catch (Exception)
            {
                throw new ApplicationException("Formato no compatible");
            }
        }

        /// <summary>
        /// Origen ImpBogota
        /// </summary>
        /// <returns></returns>
        public void ImpBogotaPlano(string banco, string ruta, int decimales, ModeloAutenticacion auth)
        {
            string StrDC;
            int posicion;
            int longitud;
            string fecha;
            decimal IntValor;
            string IntDocumento;
            string StrDetalle;
            DateTime DatFecha;

            try
            {

                var datos = ruta.Split(',');
                byte[] bytes = Convert.FromBase64String(datos[1]);
                MemoryStream ms = new MemoryStream(bytes);
                StreamReader sr = new StreamReader(ms);

                while ((sr.Peek() >= 0))
                {
                    var linea = sr.ReadLine();

                    int IntTipo = 0;

                    posicion = 17;
                    longitud = 8;
                    fecha = linea.Substring(posicion, longitud);
                    DatFecha = Cl_Fecha.FechaDeTexto(fecha, 1, auth.App_Parametros.UsuarioAnyo);

                    posicion = 25;
                    longitud = 10;
                    IntDocumento = linea.Substring(posicion, longitud);

                    posicion = 35;
                    longitud = 15;
                    IntValor = decimal.Parse(linea.Substring(posicion, longitud).Trim());

                    posicion = 52;
                    longitud = 30;
                    StrDetalle = linea.Substring(posicion, longitud).Trim();

                    posicion = 149;
                    longitud = 1;
                    StrDC = linea.Substring(posicion, longitud).Trim();

                    IntTipo = 1;
                    switch (StrDC)
                    {
                        case "D":
                        case "d":
                            {
                                IntValor = IntValor * -1;
                                break;
                            }

                        case "C":
                        case "c":
                            {
                                break;
                            }

                        default:
                            {
                                IntTipo = 0;
                                break;
                            }
                    }

                    TblExtracto objeto = new TblExtracto();

                    if (IntTipo > 0)
                    {

                        objeto.StrBanco = banco;
                        objeto.StrDocumento = IntDocumento;
                        objeto.IntValor = IntValor;
                        objeto.DatFecha = DatFecha;
                        objeto.StrDetalle = StrDetalle;

                        Insertar(objeto);
                    }
                }
                sr.Close();
            }
            catch (Exception)
            {
                throw new ApplicationException("Formato no compatible");
            }
        }

        /// <summary>
        /// Origen ImpCajaSocial
        /// </summary>
        /// <returns></returns>
        public void ImpCajaSocial(string banco, string ruta, int decimales, ModeloAutenticacion auth)
        {
            int PosFecha = 0;
            int PosDocumento = 0;
            int PosValor = 0;
            int PosDetalle = 0;
            int PosTipo = 0;
            int PosCD = 0;

            decimal IntValor = 0;
            string StrTexto, StrDetalle, IntDocumento;
            int IntTipo = 0;
            DateTime? DatFecha = null;

            try
            {
                char delimitador = ',';
                List<string> encabezado = new List<string> { "Cuenta", "Fecha", "Descripcion", "Documento", "Oficina", "Valor", "Oficina2", "C/D" };

                for (int i = 0; i < encabezado.Count; i++)
                {
                    string Campo = encabezado[i];
                    switch (Campo)
                    {
                        case "Fecha":
                            PosFecha = i;
                            break;
                        case "Documento":
                            PosDocumento = i;
                            break;
                        case "Valor":
                            PosValor = i;
                            break;
                        case "Descripcion":
                            PosDetalle = i;
                            break;
                        case "Tipo":
                            PosTipo = i;
                            break;
                        case "C/D":
                            PosCD = i;
                            break;
                    }
                }

                var datos = ruta.Split(',');
                byte[] bytes = Convert.FromBase64String(datos[1]);
                MemoryStream ms = new MemoryStream(bytes);
                StreamReader sr = new StreamReader(ms);
                string[] aDatos;

                while ((sr.Peek() >= 0))
                {
                    aDatos = sr.ReadLine().Split(delimitador);
                    StrTexto = aDatos[PosFecha].Replace("\"", "");
                    if (string.IsNullOrEmpty(StrTexto))
                        IntTipo = 0;
                    else
                    {
                        IntTipo = 1;
                        DatFecha = Cl_Fecha.FechaDeTexto(StrTexto, 2, auth.App_Parametros.UsuarioAnyo);
                    }

                    IntDocumento = aDatos[PosDocumento].Replace("\"", "");
                    IntValor = Convert.ToDecimal(aDatos[PosValor], CultureInfo.InvariantCulture);
                    if ((aDatos[PosCD]).ToString().Trim() == "D")
                    {
                        IntValor = IntValor * -1;
                    }

                    IntValor = Math.Round(IntValor, Convert.ToInt32(decimales));

                    StrDetalle = aDatos[PosDetalle].Replace("\"", "");

                    TblExtracto objeto = new TblExtracto();

                    if (IntTipo > 0)
                    {

                        objeto.StrBanco = banco;
                        objeto.StrDocumento = IntDocumento;
                        objeto.IntValor = IntValor;
                        objeto.DatFecha = DatFecha;
                        objeto.StrDetalle = StrDetalle;

                        Insertar(objeto);
                    }
                }
                sr.Close();
            }
            catch (Exception)
            {
                throw new ApplicationException("Formato no compatible");
            }
        }


        /// <summary>
        /// Origen ImpPopular
        /// </summary>
        /// <returns></returns>
        public void ImpPopular(string banco, string ruta, int decimales, ModeloAutenticacion auth)
        {
            int PosFecha = 0;
            int PosDocumento = 0;
            int PosValor = 0;
            int PosDetalle = 0;
            int PosTipo = 0;
            int PosCD = 0;

            decimal IntValor = 0;
            string StrDetalle, IntDocumento;
            int IntTipo = 0;
            DateTime DatFecha;

            try
            {
                char delimitador = ',';
                List<string> encabezado = new List<string> { "Fecha", "Hora", "FechaTr", "Transaccion", "Causal", "Descripcion", "Documento", "Origen", "Valor", "ValorE", "ValorCh", "C/D" };

                for (int i = 0; i < encabezado.Count; i++)
                {
                    string Campo = encabezado[i];
                    switch (Campo)
                    {
                        case "Fecha":
                            PosFecha = i;
                            break;
                        case "Documento":
                            PosDocumento = i;
                            break;
                        case "Valor":
                            PosValor = i;
                            break;
                        case "Descripcion":
                            PosDetalle = i;
                            break;
                        case "Tipo":
                            PosTipo = i;
                            break;
                        case "C/D":
                            PosCD = i;
                            break;
                    }
                }

                var datos = ruta.Split(',');
                byte[] bytes = Convert.FromBase64String(datos[1]);
                MemoryStream ms = new MemoryStream(bytes);
                StreamReader sr = new StreamReader(ms);
                string[] aDatos;

                while ((sr.Peek() >= 0))
                {
                    aDatos = sr.ReadLine().Split(delimitador);

                    DatFecha = Cl_Fecha.FechaDeTexto(aDatos[PosFecha].ToString(), 1, auth.App_Parametros.UsuarioAnyo);
                    IntDocumento = aDatos[PosDocumento].ToString().Trim();
                    IntValor = Convert.ToDecimal(aDatos[PosValor], CultureInfo.InvariantCulture);

                    if ((aDatos[PosCD]).ToString().Trim() == "D")
                    {
                        IntValor = IntValor * -1;
                    }

                    IntValor = Math.Round(IntValor, Convert.ToInt32(decimales));
                    StrDetalle = aDatos[PosDetalle].ToString().Trim();
                    IntTipo = 1;

                    TblExtracto objeto = new TblExtracto();

                    if (IntTipo > 0)
                    {

                        objeto.StrBanco = banco;
                        objeto.StrDocumento = IntDocumento;
                        objeto.IntValor = IntValor;
                        objeto.DatFecha = DatFecha;
                        objeto.StrDetalle = StrDetalle;

                        Insertar(objeto);
                    }
                }
                sr.Close();

            }
            catch (Exception)
            {
                throw new ApplicationException("Formato no compatible");
            }
        }


        /// <summary>
        /// Origen ImpBbva
        /// </summary>
        /// <returns></returns>
        public void ImpBbva(string banco, string ruta, int decimales, ModeloAutenticacion auth)
        {
            int PosFecha = 0;
            int PosDocumento = 0;
            int PosValor = 0;
            int PosDetalle = 0;
            int PosTipo = 0;
            int PosCD = 0;

            decimal IntValor;
            string IntDocumento;
            string StrDetalle;
            string StrTexto;
            DateTime DatFecha;

            try
            {
                List<string> encabezado = new List<string> { "Tipo", "Banco", "Oficina", "FechaOp", "FechaVal", "Concepto", "ConceptoBbva", "C/D", "valor", "Documento", "Referencia", "Libre" };

                for (int i = 0; i < encabezado.Count; i++)
                {
                    string Campo = encabezado[i];
                    switch (Campo)
                    {
                        case "Fecha":
                            PosFecha = i;
                            break;
                        case "Documento":
                            PosDocumento = i;
                            break;
                        case "Valor":
                            PosValor = i;
                            break;
                        case "Descripcion":
                            PosDetalle = i;
                            break;
                        case "Tipo":
                            PosTipo = i;
                            break;
                        case "C/D":
                            PosCD = i;
                            break;
                    }
                }

                var datos = ruta.Split(',');
                byte[] bytes = Convert.FromBase64String(datos[1]);
                MemoryStream ms = new MemoryStream(bytes);
                StreamReader sr = new StreamReader(ms);

                while ((sr.Peek() >= 0))
                {
                    var linea = sr.ReadLine();

                    PosTipo = 1;
                    int LonTipo = 2;
                    int IntTipo = 0;
                    string StrTipo = linea.Substring(PosTipo, LonTipo);

                    if (StrTipo == "22")
                    {
                        IntTipo = 1;

                        StrTexto = linea.Substring(10, 6);
                        DatFecha = Cl_Fecha.FechaDeTexto(StrTexto, 4, auth.App_Parametros.UsuarioAnyo);

                        StrTexto = linea.Substring(42, 10);
                        IntDocumento = StrTexto;

                        StrTexto = linea.Substring(28, 14);
                        IntValor = Convert.ToDecimal(StrTexto, CultureInfo.InvariantCulture);
                        IntValor = IntValor / 100;
                        IntValor = Math.Round(IntValor, Convert.ToInt32(decimales));

                        StrTexto = linea.Substring(52, 25);
                        StrDetalle = StrTexto;

                        StrTexto = linea.Substring(27, 1);
                        IntTipo = Convert.ToInt32(StrTexto);

                        if (IntTipo == 1)
                        {
                            IntValor = IntValor * -1;
                        }

                        TblExtracto objeto = new TblExtracto();

                        if (IntTipo > 0)
                        {

                            objeto.StrBanco = banco;
                            objeto.StrDocumento = IntDocumento;
                            objeto.IntValor = IntValor;
                            objeto.DatFecha = DatFecha;
                            objeto.StrDetalle = StrDetalle;

                            Insertar(objeto);
                        }
                    }
                }

                sr.Close();
            }
            catch (Exception)
            {
                throw new ApplicationException("Formato no compatible");
            }
        }


        /// <summary>
        /// Origen ImpDavivienda
        /// </summary>
        /// <returns></returns>
        public void ImpDavivienda(string banco, string ruta, int decimales, ModeloAutenticacion auth)
        {
            int PosFecha = 0;
            int PosDocumento = 0;
            int PosValor = 0;
            int PosDetalle = 0;
            int PosTipo = 0;

            decimal IntValor = 0;
            string IntDocumento = string.Empty, StrDetalle = string.Empty, StrConcepto = string.Empty;
            DateTime? DatFecha = null;

            try
            {
                char delimitador = ';';
                List<string> encabezado = new List<string> { "Tipo", "FechaP", "Cuenta", "Fecha", "Hora", "Terminal", "Documento", "ValorCheque", "Valor", "Espacio1", "Oficina", "Motivo", "Referencia1", "Referencia2", "Saldo", "IndExcento", "VrExcento", "Canal", "CausalD", "Jornada" };

                // Encontrar las posiciones de los encabezados
                for (int i = 0; i < encabezado.Count; i++)
                {
                    string Campo = encabezado[i];
                    switch (Campo)
                    {
                        case "Fecha":
                            PosFecha = i;
                            break;
                        case "Documento":
                            PosDocumento = i;
                            break;
                        case "Valor":
                            PosValor = i;
                            break;
                        case "Motivo":
                            PosDetalle = i;
                            break;
                    }
                }

                var datos = ruta.Split(',');
                byte[] bytes = Convert.FromBase64String(datos[1]);
                MemoryStream ms = new MemoryStream(bytes);
                StreamReader sr = new StreamReader(ms);

                string[] aDatos;

                while ((sr.Peek() >= 0))
                {
                    aDatos = sr.ReadLine().Split(delimitador);

                    DatFecha = Cl_Fecha.FechaDeTexto(aDatos[PosFecha], 1, auth.App_Parametros.UsuarioAnyo);
                    IntDocumento = aDatos[PosDocumento].ToString().Trim();
                    decimal valor = Convert.ToDecimal(aDatos[PosValor], CultureInfo.InvariantCulture);
                    IntValor = Math.Round(valor, Convert.ToInt32(decimales));
                    StrDetalle = aDatos[PosDetalle].ToString().Trim();

                    switch (StrDetalle)
                    {
                        case "0001":
                            StrDetalle = "CHEQUE DEVUELTO";
                            break;
                        case "0006":
                            StrDetalle = "TRASLADO DE FONDOS";
                            break;
                        case "0020":
                            StrDetalle = "COBRO EMPRESARIAL";
                            break;
                        case "0028":
                            StrDetalle = "PAGO DE NOMINA";
                            break;
                        case "0064":
                            StrDetalle = "COBRO DEPOSITOS LOCALES";
                            break;
                        case "0065":
                            StrDetalle = "COBRO PROCESO DE NOMINA";
                            break;
                        case "0067":
                            StrDetalle = "COBRO DNR";
                            break;
                        case "0068":
                            StrDetalle = "COBRO CONEXION PANTALLA";
                            break;
                    }

                    StrConcepto = aDatos[PosTipo].ToString().Trim();

                    TblExtracto objeto = new TblExtracto();

                    if (StrConcepto != "9999")
                    {
                        objeto.StrBanco = banco;
                        objeto.StrDocumento = IntDocumento;
                        objeto.IntValor = IntValor;
                        objeto.DatFecha = DatFecha;
                        objeto.StrDetalle = StrDetalle;

                        Insertar(objeto);
                    }
                }
                sr.Close();
            }
            catch (Exception)
            {
                throw new ApplicationException("Formato no compatible");
            }
        }


        /// <summary>
        /// Origen ImpBancolombia
        /// </summary>
        /// <returns></returns>
        public void ImpOccidente(string banco, string ruta, int decimales, ModeloAutenticacion auth)
        {

            int IntTipo = 0;

            try
            {
                char delimitador = ';';
                var datos = ruta.Split(',');
                byte[] bytes = Convert.FromBase64String(datos[1]);
                MemoryStream ms = new MemoryStream(bytes);
                StreamReader sr = new StreamReader(ms);
                string[] aDatos;

                while ((sr.Peek() >= 0))
                {
                    aDatos = sr.ReadLine().Split(delimitador);

                    string Fecha1 = aDatos[3].Replace(".", "");
                    DateTime DatFecha = Cl_Fecha.FechaDeTexto(Fecha1, 3, auth.App_Parametros.UsuarioAnyo);
                    string IntDocumento = (aDatos[16]).ToString().Trim();
                    decimal IntValor = Convert.ToDecimal(aDatos[10], CultureInfo.InvariantCulture);
                    IntValor = Math.Round(IntValor, System.Convert.ToInt32(decimales));
                    string StrDetalle = aDatos[24].ToString().Trim();

                    IntTipo = 1;

                    TblExtracto objeto = new TblExtracto();

                    if (IntTipo > 0)
                    {
                        objeto.StrBanco = banco;
                        objeto.StrDocumento = IntDocumento;
                        objeto.IntValor = IntValor;
                        objeto.DatFecha = DatFecha;
                        objeto.StrDetalle = StrDetalle;

                        Insertar(objeto);
                    }
                }

                sr.Close();

            }
            catch (Exception)
            {
                throw new ApplicationException("Formato no compatible");
            }

        }
        #endregion

        #region Actualizar
        /// <summary>
        /// Actualiza un registro existente en TblExtracto
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblExtracto Actualizar(TblExtracto objeto)
        {
            TblExtracto objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = Consultar(objeto.IdSeguridad);

                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");

                //QUITAR CAMPOS NO DESEADOS
                objeto_retorno.StrDocumento = objeto.StrDocumento;
                objeto_retorno.StrConcepto = objeto.StrConcepto;
                objeto_retorno.IntValor = objeto.IntValor;
                objeto_retorno.DatFecha = objeto.DatFecha;
                objeto_retorno.StrDetalle = objeto.StrDetalle;
                objeto_retorno.IdSeguridad = objeto.IdSeguridad;

                objeto_retorno = this.Edit(objeto_retorno);

            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
        }
        #endregion

        #region Eliminar
        /// <summary>
        /// Elimina un registro en TblExtracto
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblExtracto Eliminar(TblExtracto objeto)
        {
            TblExtracto objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                this.Delete(objeto);
                objeto_retorno = objeto;
            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
        }
        #endregion

        #region Consultar
        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>datos</returns>
        public List<TblExtracto> Consultar()
        {
            var datos = (from item in context.TblExtracto
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tipo"></param>
        /// <param name="banco"></param>
        /// <param name="anyo"></param>
        /// <param name="periodo"></param>
        /// <param name="docref"></param>
        /// <param name="fecha"></param>
        /// <param name="valor"></param>
        /// <returns></returns>
        public string BuscaPagoExtractoExtracto(byte tipo, string banco, short anyo, short periodo, string docref, DateTime fecha, decimal valor)
        {
            string buscaPagoExtractoExtracto = "";


            try
            {
                var query = from tblExtracto in context.TblExtracto
                            where tblExtracto.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
                                  && tblExtracto.IntAno == anyo
                                  && tblExtracto.IntPeriodo == periodo
                                  && tblExtracto.StrBanco == banco
                                  && tblExtracto.IntConciliado == 0
                                  && tblExtracto.IntValor == valor
                            select tblExtracto;

                if (tipo == 1)
                {
                    query = query.Where(item => item.DatFecha == fecha);
                }

                var result = query.FirstOrDefault();

                if (result != null)
                {
                    result.IntConciliado = 1;

                    this.Edit(result);

                    buscaPagoExtractoExtracto = string.IsNullOrEmpty(result.StrDocumento) ? "0" : result.StrDocumento;
                }

            }
            catch (Exception ex)
            {
                throw new ApplicationException(ex.Message);
            }

            return buscaPagoExtractoExtracto;
        }

        public void BuscaExtracto(string banco, short anyo, short periodo)
        {
            string Documento;
            decimal Valor;
            DateTime Fecha;
            string DocumentoExt;
            string Descripcion;
            bool Encontro;

            Ctrl_TmpExtracto _ctrl_tmpextracto = new Ctrl_TmpExtracto(autenticacion);
            Ctrl_ExtractoMov _ctrl_extractomov = new Ctrl_ExtractoMov(autenticacion);

            try
            {
                var extractos = (from tblExtracto in context.TblExtracto
                                 where tblExtracto.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
                                       && tblExtracto.IntAno == anyo
                                       && tblExtracto.IntPeriodo == periodo
                                       && tblExtracto.StrBanco == banco
                                       && tblExtracto.IntConciliado == 0
                                 select tblExtracto).ToList();


                TblExtractoMov objeto_extractomov = new TblExtractoMov();
                TmpExtracto objeto_tmpextracto = new TmpExtracto();

                foreach (var tblExtracto in extractos)
                {
                    Documento = tblExtracto.StrDocumento ?? "0";
                    Valor = tblExtracto.IntValor;
                    Fecha = tblExtracto.DatFecha.Value;
                    DocumentoExt = "";
                    Descripcion = tblExtracto.StrDetalle;

                    Encontro = false;

                    if (Encontro == false)
                    {
                        DocumentoExt = _ctrl_extractomov.BuscaPagoExtractoMov(1, banco, anyo, periodo, Documento, Fecha, Valor);

                        if (!string.IsNullOrEmpty(DocumentoExt))
                        {
                            Encontro = true;
                            tblExtracto.IntConciliado = 1;

                            this.Edit(tblExtracto);

                            objeto_tmpextracto.StrBanco = banco;
                            objeto_tmpextracto.StrDocumentoM = DocumentoExt;
                            objeto_tmpextracto.StrDocumentoE = Documento;
                            objeto_tmpextracto.IntExtracto = Valor;
                            objeto_tmpextracto.IntValor = Valor;
                            objeto_tmpextracto.StrDetalle = "Por Fecha";
                            objeto_tmpextracto.DatFecha = Fecha;
                            objeto_tmpextracto.IntRecibo = 0;
                            objeto_tmpextracto.IntTipoRecibo = "0";
                            objeto_tmpextracto.StrDescripcion = Descripcion;

                            _ctrl_tmpextracto.Insertar(objeto_tmpextracto);
                        }
                    }

                    if (Encontro == false)
                    {
                        DocumentoExt = _ctrl_extractomov.BuscaPagoExtractoMov(2, banco, anyo, periodo, Documento, Fecha, Valor);

                        if (!string.IsNullOrEmpty(DocumentoExt))
                        {
                            Encontro = true;
                            tblExtracto.IntConciliado = 1;

                            this.Edit(tblExtracto);

                            objeto_tmpextracto.StrBanco = banco;
                            objeto_tmpextracto.StrDocumentoM = DocumentoExt;
                            objeto_tmpextracto.StrDocumentoE = Documento;
                            objeto_tmpextracto.IntExtracto = Valor;
                            objeto_tmpextracto.IntValor = Valor;
                            objeto_tmpextracto.StrDetalle = "Por Valor";
                            objeto_tmpextracto.DatFecha = Fecha;
                            objeto_tmpextracto.IntRecibo = 0;
                            objeto_tmpextracto.IntTipoRecibo = "0";
                            objeto_tmpextracto.StrDescripcion = Descripcion;

                            _ctrl_tmpextracto.Insertar(objeto_tmpextracto);
                        }
                    }

                    if (Encontro == false)
                    {
                        objeto_tmpextracto.StrBanco = banco;
                        objeto_tmpextracto.StrDocumentoE = Documento;
                        objeto_tmpextracto.IntExtracto = Valor;
                        objeto_tmpextracto.DatFecha = Fecha;
                        objeto_tmpextracto.IntRecibo = 0;
                        objeto_tmpextracto.StrDescripcion = Descripcion;
                        objeto_tmpextracto.IntTipoRecibo = "0";

                        _ctrl_tmpextracto.Insertar(objeto_tmpextracto);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException(ex.Message);
            }
        }


        /// <summary>
        /// Obtiene todos los datos por banco, empresa y periodo
        /// </summary>
        /// <returns>datos</returns>
        public List<TblExtracto> ConsultarPorBanco(string banco)
        {
            var datos = (from item in context.TblExtracto
                         where item.IntEmpresa.Equals(autenticacion.App_Parametros.UsuarioCodigoEmpresa)
                         && item.StrBanco.Equals(banco)
                         && item.IntAno == autenticacion.App_Parametros.UsuarioAnyo
                         && item.IntPeriodo == autenticacion.App_Parametros.UsuarioPeriodo
                         select item).ToList();

            return datos;
        }


        /// <summary>
        /// Consulta Generica por devexpress de filtros y paginacion
        /// </summary>
        /// <param name="loadOptions"></param>
        /// <returns>resultado</returns>
        public LoadResult Obtener(DataSourceLoadOptions loadOptions)
        {
            try
            {
                LoadResult resultado = new LoadResult();
                context.Configuration.LazyLoadingEnabled = false;
                try
                {
                    resultado = DataSourceLoader.Load(context.TblExtracto, loadOptions);
                    return resultado;
                }
                catch (Exception e)
                {
                    throw new ApplicationException(e.Message, e.InnerException);
                }
            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }
        }

        /// <summary>
        /// Obtiene datos por cÃ³digo
        /// </summary>
        /// <param name="codigo">cÃ³digo</param>
        /// <returns>datos</returns>
        public TblExtracto Consultar(Guid codigo)
        {
            if (codigo == null)
                throw new ApplicationException("No se encontrÃ³ el cÃ³digo.");

            var datos = (from item in context.TblExtracto
                             //MODIFICAR LA PRIMARY KEY SEGUN LA TABLA
                         where item.IdSeguridad == codigo
                         select item).FirstOrDefault();

            return datos;
        }

        #endregion

        //Metodos para la conciliacion bancaria
        #region Conciliar
        /// <summary>
        /// Recalcula las diferencias
        /// </summary>
        /// <returns>datos</returns>
        public void CalcularDiferenciasExtracto(string banco, int origen)
        {
            try
            {

                short anyo = autenticacion.App_Parametros.UsuarioAnyo;
                short periodo = autenticacion.App_Parametros.UsuarioPeriodo;
                string Strsql;
                string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

                // Borrar datos temporales de TmpExtracto y TblExtractoMov
                Strsql = $"DELETE FROM TmpExtracto WHERE StrBanco='{banco}'";
                Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);

                Strsql = $"DELETE FROM TblExtractoMov WHERE StrBanco='{banco}'";
                Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);

                Ctrl_ExtractoMov _ext_mov = new Ctrl_ExtractoMov(autenticacion);

                //Administrativo
                if (origen == 1)
                {
                    _ext_mov.InsertarOrigenAdmin(banco, anyo, periodo);
                }
                else
                {
                    // Insertar valores relacionados con Debitos
                    _ext_mov.InsertarValoresDebitos(banco, anyo, periodo);

                    // Insertar valores relacionados con Créditos
                    _ext_mov.InsertarValoresCreditos(banco, anyo, periodo);
                }

                // Actualizar el extracto
                Strsql = "UPDATE TblExtracto " + Environment.NewLine;
                Strsql += "SET IntConciliado = 0 " + Environment.NewLine;
                Strsql += "WHERE IntAno = " + anyo + " " + Environment.NewLine;
                Strsql += "AND IntPeriodo = " + periodo + " " + Environment.NewLine;
                Strsql += "AND StrBanco = '" + banco + "'" + Environment.NewLine;
                Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);

                // Llamar a funciones de búsqueda de movimientos
                _ext_mov.BuscaMovimiento(origen, 1, banco, anyo, periodo);
                _ext_mov.BuscaMovimiento(origen, 2, banco, anyo, periodo);
                _ext_mov.BuscaMovimiento(origen, 3, banco, anyo, periodo);
                BuscaExtracto(banco, anyo, periodo);

                // Actualizar las diferencias
                Strsql = "UPDATE TmpExtracto " + Environment.NewLine;
                Strsql += "SET IntDiferencia = (IntExtracto - Intvalor) " + Environment.NewLine;
                Strsql += "WHERE StrBanco = '" + banco + "'" + Environment.NewLine;
                Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);


            }
            catch (Exception ex)
            {
                throw new ApplicationException(ex.Message);
            }
        }

        public object SqlConciliacion(string banco, string orden, bool diferencias)
        {
            string strSql = "";
            short anyo = autenticacion.App_Parametros.UsuarioAnyo;
            short periodo = autenticacion.App_Parametros.UsuarioPeriodo;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            strSql = "SELECT IntTipoRecibo" + Environment.NewLine;
            strSql += ", IntRecibo" + Environment.NewLine;
            strSql += ", StrBanco" + Environment.NewLine;
            strSql += ", StrDocumentoM" + Environment.NewLine;
            strSql += ", StrDocumentoE" + Environment.NewLine;
            strSql += ", IntExtracto" + Environment.NewLine;
            strSql += ", IntValor" + Environment.NewLine;
            strSql += ", IntDiferencia" + Environment.NewLine;
            strSql += ", StrDetalle" + Environment.NewLine;
            strSql += ", DatFecha" + Environment.NewLine;
            strSql += ", StrDescripcion" + Environment.NewLine;
            strSql += "FROM TmpExtracto" + Environment.NewLine;
            strSql += "WHERE StrBanco = '" + banco + "'" + Environment.NewLine;

            if (diferencias)
            {
                strSql += "AND IntDiferencia <> 0" + Environment.NewLine;
            }

            switch (orden)
            {
                case "Vr Extracto":
                    strSql += "ORDER BY IntExtracto";
                    break;

                case "Vr Mvto":
                    strSql += "ORDER BY IntValor";
                    break;

                case "Fecha":
                    strSql += "ORDER BY DatFecha";
                    break;
            }

            DataTable dt = new DataTable();
            var CMD = new Cl_EjecutarSQL(1, autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, autenticacion.App_Codigo, autenticacion.App_Usuario);
            dt = CMD.SelectSqlDataSet(strSql, "TB1").Tables["TB1"];

            return dt;
        }
        #endregion

    }
}

