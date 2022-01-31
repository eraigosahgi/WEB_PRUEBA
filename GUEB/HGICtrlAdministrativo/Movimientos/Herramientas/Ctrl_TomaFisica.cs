using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace HGICtrlAdministrativo.Movimientos.Herramientas
{
    public class Ctrl_TomaFisica : BaseObject<TblFisico>
    {

        #region Constructores
        private ModeloAutenticacion auth;

        public Ctrl_TomaFisica(ModeloAutenticacion autenticacion) : base(autenticacion)
        {
        }
        #endregion

        #region Consultar
        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>objetos</returns>
        public List<TblFisico> Consultar()
        {
            var datos = (from item in context.TblFisico
                         select item).ToList();

            return datos;
        }

        #region ConsultarBodega

        public List<TblFisico> ConsultarBodega(string codigo_bodega, short anyo, short periodo)
        {
            if (anyo == 0)
                throw new ApplicationException("No se encontró el año.");
            if (periodo == 0)
                throw new ApplicationException("No se encontró el periodo.");

            var datos = (from item in context.TblFisico.Include("TblProductos")
                         where item.IntAno == anyo
                         && item.IntPeriodo == periodo
                         && item.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
                         where item.IntBodega.Equals(codigo_bodega)
                         select item).ToList();

            return datos;
        }

        #endregion

        #region Consultar_Codigo_Producto
        /// <summary>
        /// Obtiene datos por código
        /// </summary>
        /// <param name="codigo">código</param>
        /// <returns>objeto</returns>
        public TblFisico Consultar(string codigo)
        {
            if (string.IsNullOrEmpty(codigo))
                throw new ApplicationException("No se encontró el código.");

            var datos = (from item in context.TblFisico
                         where item.StrProducto.Equals(codigo)
                         select item).FirstOrDefault();


            return datos;
        }
        #endregion

        #region Consulta_IdSeguridad
        /// <summary>
        /// Obtiene datos por código
        /// </summary>
        /// <param name="codigo">código</param>
        /// <returns>objeto</returns>
        public TblFisico ConsultarIdSeguridad(Guid IdSeguridad)
        {

            var datos = (from item in context.TblFisico.Include("TblProductos")
                         where item.IdSeguridad == IdSeguridad
                         select item).FirstOrDefault();


            return datos;
        }
        #endregion

        #endregion

        #region Insertar
        /// <summary>
        /// Crear
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblFisico Insertar(TblFisico objeto)
        {
            TblFisico objeto_retorno = null;

            objeto_retorno = Convertir(objeto);

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno.IntBodega = objeto.IntBodega;
                objeto_retorno.IntCantidad = objeto.IntCantidad;
                objeto_retorno.StrProducto = objeto.StrProducto;
                objeto_retorno.IntFisico = objeto.IntFisico;
                objeto_retorno.StrObservaciones = objeto.StrObservaciones;
                objeto_retorno.IntImprimir = objeto.IntImprimir;

                objeto_retorno = this.Add(objeto);

            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (objeto != null)
                    mensaje_adicional = string.Format("Código '{0}-{1}'", objeto.IntAno, objeto.IntPeriodo);

                ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
            }

            return objeto_retorno;
        }
        #endregion

        #region Actualizar
        /// <summary>
        /// Actualizar
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <param name="codigo">código actual</param>
        /// <returns>objeto</returns>
        public TblFisico Actualizar(TblFisico objeto)
        {
            TblFisico objeto_retorno = null;

            objeto_retorno = Convertir(objeto);

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = ConsultarIdSeguridad(objeto.IdSeguridad);

                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");

                objeto_retorno.StrProducto = objeto.StrProducto;
                objeto_retorno.IntCantidad = objeto.IntCantidad;
                objeto_retorno.IntFisico = objeto.IntFisico;
                objeto_retorno.StrObservaciones = objeto.StrObservaciones;
                objeto_retorno.IntImprimir = objeto.IntImprimir;

                objeto_retorno = this.Edit(objeto_retorno);


            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (objeto != null)
                    mensaje_adicional = string.Format("Código '{0}-{1}'", objeto.IntAno, objeto.IntPeriodo);

                ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
            }

            return objeto_retorno;
        }

        #endregion 

        #region Eliminación_Individual
        /// <summary>
        /// Elimina un registro de TblFisico
        /// </summary>
        /// <param name="objeto"></param>
        /// <returns></returns>
        public TblFisico Eliminacion_Individual(Guid IdSeguridad)
        {
            TblFisico objeto_retorno = null;

            try
            {
                if (IdSeguridad == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = ConsultarIdSeguridad(IdSeguridad);

                if (objeto_retorno == null)
                    throw new ApplicationException("No se encontraron datos.");


                this.Delete(objeto_retorno);

            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (IdSeguridad != null)
                    mensaje_adicional = string.Format("Código '{0}'", objeto_retorno);

                ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_ELIMINAR, mensaje_adicional);
            }

            return objeto_retorno;
        }

        #endregion

        #region Eliminar
        /// <summary>
        /// Eliminar
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblFisico Eliminar(TblFisico objeto)
        {
            TblFisico objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                this.Delete(objeto);
                objeto_retorno = objeto;
            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (objeto != null)
                    mensaje_adicional = string.Format("Código '{0}'", objeto.IntBodega);

                ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
            }

            return objeto_retorno;
        }

        #endregion

        #region Convertir
        public TblFisico Convertir(TblFisico objeto)
        {
            TblFisico objeto_retorno = new TblFisico();

            objeto_retorno = objeto;

            try
            {

                objeto_retorno.StrLote = "0";
                objeto_retorno.StrTalla = "0";
                objeto_retorno.StrColor = "0";
                objeto_retorno.IntEmpresa = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
                objeto_retorno.StrUbicacion = "0";
                objeto.IntAno = this.autenticacion.App_Parametros.UsuarioAnyo;
                objeto.IntPeriodo = this.autenticacion.App_Parametros.UsuarioPeriodo;

            }

            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (objeto != null)
                    mensaje_adicional = string.Format("Código '{0}'", objeto.IntBodega);

                ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
            }

            return objeto_retorno;

        }
        #endregion

        #region ValidarExistencia
        public static bool ValidarExistencia(string ruta)
        {
            if (File.Exists(ruta))
                return true;
            else
                return false;
        }

        #endregion

        #region GuardarArchivo
        public string GuardarArchivo(string tabla, string File, System.Guid IdSeguridad)
        {
            try
            {

                string url_archivos = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaFisicaArchivosImportar");


                string ruta = string.Format("{0}\\{1}.xlsx", url_archivos, tabla);
               
                //Validamos que 
                if (!string.IsNullOrEmpty(tabla))
                {
                    var archivo_base64 = File.Split(',')[1];
                    byte[] bytes = Convert.FromBase64String(archivo_base64);



                    //Eliminar el archivo
                    if (ValidarExistencia(ruta))
                    {
                        //borra el archivo indicado
                        FileInfo file = new FileInfo(ruta);
                        file.Delete();
                    }

                    System.IO.FileStream stream = new FileStream(ruta, FileMode.CreateNew);
                    System.IO.BinaryWriter writer = new BinaryWriter(stream);
                    writer.Write(bytes, 0, bytes.Length);
                    writer.Close();

                }
                else
                {
                    //Generamos excepción si no tenemos datos en el archivo
                    throw new ApplicationException(string.Format("Error al guardar el certificado: {0}", "El archivo no contiene información"));
                }


                return ruta;

            }
            catch (Exception e)
            {
                string error = e.Message;
                //Generamos excepción si no tenemos datos en el archivo
                //throw new ApplicationException(string.Format("Error al guardar el certificado: {0}", "El archivo no contiene información"));

                //throw new ApplicationException(string.Format("El proceso no puede obtener acceso al archivo {0} porque está siendo utilizado en otro proceso."));

                throw new ApplicationException(e.Message);


            }

        }

        #endregion



    }
}
