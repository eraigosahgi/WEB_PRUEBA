using HGICtrlUtilidades;
using HGICtrlUtilidades.Objetos;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral.Perfiles
{
    public class Ctrl_PermisosPerfil : BaseObject<TblOpcXPerfil>
    {

        #region Constructor
        public Ctrl_PermisosPerfil(ModeloAutenticacion autenticacion) : base(autenticacion)
        {
        }
        #endregion


        #region Consultar
        public object Consultar(string Perfil)
        {
            try
            {
                var datos = (from opciones_por_Perfil in context.TblOpcXPerfil
                             join opciones in context.TblOpciones on opciones_por_Perfil.Opcion equals opciones.IdOpcion
                             where opciones_por_Perfil.Perfil.Equals(Perfil)
                             && opciones.Aplicacion == this.autenticacion.App_Codigo // opción de aplicación relacionada
                             && opciones.Edicion <= this.autenticacion.App_Edicion_Codigo // edición de la aplicación en ejecución
                             //&& !string.IsNullOrEmpty(opciones.StrClaseCss)
                             select new
                             {
                                 Codigo = opciones.IdOpcion,
                                 Dependencia = opciones.OpcionPadre,
                                 opciones.Descripcion,
                                 opciones_por_Perfil.Aplicacion,
                                 opciones_por_Perfil.Activado,
                                 opciones_por_Perfil.Editar,
                                 opciones_por_Perfil.Ingresar,
                                 opciones_por_Perfil.Anular,
                                 opciones_por_Perfil.Imprimir,
                                 opciones_por_Perfil.Gestion,
                                 opciones_por_Perfil.Servicios,
                                 opciones_por_Perfil.Eliminar,

                             }).ToList();

                return (datos.Count() == 0) ? null : datos;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }






        #endregion

        #region ConsultarOpcionesPorDefecto
        /// <summary>
        /// Retorna la lista de opciones y permisos de un perfil especifico
        /// </summary>
        /// <returns></returns>
        public object ConsultarOpcionesPorDefecto(string perfil)
        {
            try
            {
                var datos = (from opciones in context.TblOpciones
                             where opciones.Aplicacion == this.autenticacion.App_Codigo // opción de aplicación relacionada
                             && opciones.Edicion <= this.autenticacion.App_Edicion_Codigo // edición de la aplicación en ejecución
                             select new
                             {
                                 Aplicacion = opciones.Aplicacion,
                                 Codigo = opciones.IdOpcion,
                                 Dependencia = opciones.OpcionPadre,
                                 opciones.Descripcion,
                                 Activado = false,
                                 Editar = false,
                                 Ingresar = false,
                                 Anular = false,
                                 Imprimir = false,
                                 Gestion = false,
                                 Servicios = false,
                                 Eliminar = false,
                             }).ToList();


                foreach (var item in datos)
                {
                    TblOpcXPerfil objeto = new TblOpcXPerfil();
                    objeto.Opcion = item.Codigo;
                    objeto.Aplicacion = item.Aplicacion;
                    objeto.Perfil = perfil;
                    objeto.Activado = item.Activado;
                    objeto.Editar = item.Editar;
                    objeto.Ingresar = item.Ingresar;
                    objeto.Eliminar = item.Eliminar;
                    objeto.Anular = item.Anular;
                    objeto.Imprimir = item.Imprimir;
                    objeto.Gestion = item.Gestion;
                    objeto.Servicios = item.Servicios;

                    Insertar(objeto);
                }

                return datos;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }
        #endregion

        #region Insertar
        /// <summary>
        /// Agrega las opciones de permiso del Perfil.
        /// </summary>
        /// <param name="opciones_Perfil"></param>
        /// <returns></returns>
		public List<TblOpcXPerfil> GestionarOpciones(List<TblOpcXPerfil> opciones_Perfil, string codigo_Perfil)
        {
            try
            {

                List<TblOpcXPerfil> opciones_grabar = new List<TblOpcXPerfil>();

                foreach (TblOpcXPerfil item in opciones_Perfil)
                {
                    try
                    {
                        Actualizar(item);
                    }
                    catch (Exception)
                    {

                    }
                }

                return opciones_Perfil;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }




        /// <summary>
        /// Inserta un nuevo registro en TblOpcXPerfil
        /// </summary>
        /// <param name="opciones_Perfil">TblOpcXPerfil</param>
        /// <returns>TblOpcXPerfil</returns>
        public TblOpcXPerfil Insertar(TblOpcXPerfil opciones_Perfil)
        {
            try
            {
                opciones_Perfil = this.Add(opciones_Perfil);

                return opciones_Perfil;
            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (opciones_Perfil != null)
                    mensaje_adicional = string.Format("Código '{0}'", opciones_Perfil.Perfil);

                ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_AGREGAR, mensaje_adicional);
            }
            return opciones_Perfil;
        }


        #endregion

        #region Actualizar
        /// <summary>
        /// Actualiza el registro en la base de datos
        /// </summary>
        /// <param name="opcion_Perfil"></param>
        /// <returns></returns>
        public TblOpcXPerfil Actualizar(TblOpcXPerfil opcion_Perfil)
        {
            try
            {
                opcion_Perfil = this.Edit(opcion_Perfil);

                return opcion_Perfil;
            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (opcion_Perfil != null)
                    mensaje_adicional = string.Format("Código '{0}'", opcion_Perfil.Perfil);

                ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
            }
            return opcion_Perfil;
        }

        #endregion

        #region Eliminar

        /// <summary>
        /// Elimina el registro de la base de datos.
        /// </summary>
        /// <param name="opcion_Perfil"></param>
        /// <returns></returns>
        public bool Eliminar(TblOpcXPerfil opcion_Perfil)
        {
            try
            {
                this.Delete(opcion_Perfil);

                return true;
            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (opcion_Perfil != null)
                    mensaje_adicional = string.Format("Código '{0}'", opcion_Perfil.Perfil);

                ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_ELIMINAR, mensaje_adicional);
            }
            return true;
        }

        #endregion



    }
}
