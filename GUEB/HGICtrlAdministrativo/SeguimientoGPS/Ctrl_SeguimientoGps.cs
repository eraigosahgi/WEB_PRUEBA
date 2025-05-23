using HGICtrlAdministrativo.Movimientos;
using HGICtrlGeneral;
using HGICtrlGeneral.Configuracion;
using HGICtrlGeneral.Terceros;
using HGICtrlGeneral.Usuarios;
using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.HGIServiciosWeb;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlAdministrativo.SeguimientoGPS
{
    public class Ctrl_SeguimientoGps : BaseObject<TblProductos>
    {
        #region Constructores 

        public Ctrl_SeguimientoGps(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Servicios web
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista de tablas TblSeguimientoGps con los datos
        /// para ConsultarListaGps y poder hacer las consultas y validación de los controladores 
        /// que no se pueden hacer en los objetos de SeguimientoGpsConsulta
        /// </summary>
        /// <param name="usuario">usuario</param>
        /// <param name="transaccion">transaccion</param>
        /// <param name="numero_documento">numero_documento</param>
        /// <param name="nit_tercero">nit_tercero</param>
        /// <param name="fecha_inicio">fecha_inicio</param>
        /// <param name="fecha_fin">fecha_fin</param>
        /// <param name="accion">accion</param>
        /// <returns>Lista de tipo TblSeguimientoGps</returns>
        public List<TblSeguimientoGps> ConsultarLista(string usuario, string transaccion, string numero_documento, string nit_tercero, DateTime fecha_inicio, DateTime fecha_fin, string accion)
        {
            try
            {
                char separador = ',';
                List<string> usuarios = Cl_Coleccion.ConvertirLista(usuario, separador);

                short accion_gps = -1;
                short.TryParse(accion, out accion_gps);

                int new_documento = -1;
                int.TryParse(numero_documento, out new_documento);

                List<TblSeguimientoGps> datos = (from item in context.TblSeguimientoGps
                                                 join documento in context.TblDocumentos
                                                     on item.IntDocumento equals documento.IntDocumento

                                                 where (usuarios.Contains(item.StrUsuario) || usuario.Equals("*"))
                                                    && (item.IntTransaccion.Equals(transaccion) || transaccion.Equals("*"))
                                                    && (item.IntDocumento == new_documento || numero_documento.Equals("*"))
                                                    && (documento.StrTercero.Equals(nit_tercero) || nit_tercero.Equals("*"))
                                                    && (item.IntAccion == accion_gps || accion.Equals("*"))
                                                    && (item.DatFechaHora >= fecha_inicio && item.DatFechaHora <= fecha_fin)
                                                 select item)
                                                .GroupBy(x => x.IntIdentificador)
                                                .Select(g => g.FirstOrDefault())
                                                .OrderBy(x => x.DatFechaHora)
                                                .ToList();

                return datos;
            }
            catch (Exception exec)
            {
                throw new ApplicationException(exec.Message);
            }
        }

        /// <summary>
        ///  ******* MÉTODO SERVICIOS WEB *******
        /// Construye y completa el objeto de servicios de SeguimientoGpsConsulta debido a que
        /// en el objeto SeguimientoGpsConsulta en el proyecto de serviciosweb
        /// habían Ctrl y no se puede ahora instanciar Ctrls en los objetos, por lo tanto
        /// hay que hacer construir y convertir esto en los Crl.
        /// </summary>
        /// <param name="objeto_bd">objeto_bd</param>
        /// <returns>El objeto de servicios construido y completo de SeguimientoGpsConsulta</returns>
        public List<SeguimientoGpsConsulta> ConvertirListaGps(List<TblSeguimientoGps> objeto_bd)
        {
            List<SeguimientoGpsConsulta> retorno = new List<SeguimientoGpsConsulta>();

            Ctrl_Terceros ctrl_Terceros = new Ctrl_Terceros(autenticacion);

            foreach (TblSeguimientoGps resultado in objeto_bd)
            {
                if (resultado == null)
                    continue;

                SeguimientoGpsConsulta seguimiento_gps_consulta = new SeguimientoGpsConsulta();
                //Convierte el objeto db a objeto de servicios
                SeguimientoGpsConsulta objeto_convertido = seguimiento_gps_consulta.Convertir(resultado);

                // Llena los datos faltantes en el objeto SeguimientoGpsConsulta
                if (!string.IsNullOrWhiteSpace(resultado.IntTransaccion) && !resultado.IntTransaccion.Equals("0"))
                {
                    if (resultado.IntDocumento.HasValue && resultado.IntDocumento.Value > 0)
                    {
                        TblTerceros _tercero_documento = ctrl_Terceros.ConsultarPorDocumento(autenticacion.App_Parametros.UsuarioCodigoEmpresa,
                            resultado.IntTransaccion, Convert.ToInt32(resultado.IntDocumento.Value));

                        if (_tercero_documento != null)
                        {
                            Tercero tercero = new Tercero();
                            Tercero TerceroDatos = tercero.Convertir(_tercero_documento);

                            objeto_convertido.NitTercero = TerceroDatos.NumeroIdentificacion;
                            objeto_convertido.RazonSocial = TerceroDatos.Nombre;
                            objeto_convertido.Email = TerceroDatos.Email;
                            objeto_convertido.Direccion = TerceroDatos.Direccion;
                            objeto_convertido.Telefono = TerceroDatos.Telefono;
                        }
                    }
                }

                retorno.Add(objeto_convertido);
            }

            return retorno;
        }

        public List<SeguimientoGpsDetallado> ConvertirListaGpsDetallada(List<TblSeguimientoGps> objeto_bd)
        {
            List<SeguimientoGpsDetallado> retorno = new List<SeguimientoGpsDetallado>();

            Tercero tercero_new = new Tercero();
            Ctrl_Terceros ctrl_Terceros = new Ctrl_Terceros(autenticacion);

            Documento documento_new = new Documento();
            Ctrl_Documentos ctrl_Documentos = new Ctrl_Documentos(autenticacion);

            Transaccion trans_new = new Transaccion();
            Ctrl_Transacciones ctrl_Transacciones = new Ctrl_Transacciones(autenticacion);

            Ctrl_Usuarios ctrl_Usuarios = new Ctrl_Usuarios(autenticacion);

            Ctrl_FuncionesBD ctrl_FuncionesBD = new Ctrl_FuncionesBD(autenticacion);

            foreach (TblSeguimientoGps resultado in objeto_bd)
            {
                if (resultado == null)
                    continue;

                SeguimientoGpsDetallado seguimiento_gps_consulta = new SeguimientoGpsDetallado();
                //Convierte el objeto db a objeto de servicios
                SeguimientoGpsDetallado objeto_convertido = seguimiento_gps_consulta.Convertir(resultado);

                objeto_convertido.UsuarioDatos = ctrl_Usuarios.ObtenerUsuarioPorCodigo(resultado.StrUsuario);

                // Llena los datos faltantes en el objeto SeguimientoGpsConsulta
                if (!string.IsNullOrWhiteSpace(resultado.IntTransaccion) && !resultado.IntTransaccion.Equals("0"))
                {
                    objeto_convertido.TransaccionDatos = trans_new.Convertir(ctrl_Transacciones.ConsultarTransaccion(Convert.ToInt32(autenticacion.App_Parametros.UsuarioCodigoEmpresa), resultado.IntTransaccion));

                    if (resultado.IntDocumento.HasValue && resultado.IntDocumento.Value > 0)
                    {
                        

                        TblDocumentos objeto_incompleto = ctrl_Documentos.ObtenerDocumento(Convert.ToInt32(autenticacion.App_Parametros.UsuarioCodigoEmpresa), resultado.IntTransaccion, Convert.ToInt32(resultado.IntDocumento));
                        //objeto_convertido.MontoEscrito = ctrl_FuncionesBD.MontoEscrito((double)retorno.Neto, "PESOS");
                        objeto_convertido.DocumentoDatos = documento_new.Convertir(objeto_incompleto);

                        if (string.IsNullOrWhiteSpace(objeto_convertido.DocumentoDatos.Vinculado) || objeto_convertido.DocumentoDatos.Vinculado.Equals("0"))
                        {
                            TblTerceros _tercero_documento = ctrl_Terceros.ConsultarPorDocumento(autenticacion.App_Parametros.UsuarioCodigoEmpresa,
                            resultado.IntTransaccion, Convert.ToInt32(resultado.IntDocumento.Value));

                            objeto_convertido.TerceroDatos = tercero_new.Convertir(ctrl_Terceros.ConsultarPorDocumento(Convert.ToInt32(autenticacion.App_Parametros.UsuarioCodigoEmpresa), resultado.IntTransaccion, Convert.ToInt32(resultado.IntDocumento)), true, objeto_convertido.DocumentoDatos.Vinculado);
                        }
                        else
                        {
                            objeto_convertido.TerceroDatos = tercero_new.Convertir(ctrl_Terceros.ConsultarPorDocumento(Convert.ToInt32(autenticacion.App_Parametros.UsuarioCodigoEmpresa), resultado.IntTransaccion, Convert.ToInt32(resultado.IntDocumento)), false);
                        }
                    }
                }

                retorno.Add(objeto_convertido);
            }

            return retorno;
        }

        #endregion

    }
}
