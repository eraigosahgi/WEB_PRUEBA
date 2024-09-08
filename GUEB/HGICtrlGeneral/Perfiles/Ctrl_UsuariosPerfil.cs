using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral.Perfiles
{
    public class Ctrl_UsuariosPerfil : BaseObject<TblUsuariosXPerfil>
    {

        #region Constructor
        public Ctrl_UsuariosPerfil(ModeloAutenticacion autenticacion) : base(autenticacion)
        {
        }
        #endregion

        #region Consultar

        /// <summary>
        /// Obtiene un perfil de un usuario
        /// </summary>
        /// <param name="usuario"></param>
        /// <param name="perfil"></param>
        /// <returns></returns>
        public TblUsuariosXPerfil ConsultarPerfilUsuario(string usuario, string perfil)
        {
            var datos = (from item in context.TblUsuariosXPerfil
                         where item.Usuario.Equals(usuario)
                         && item.Perfil.Equals(perfil)
                         select item).FirstOrDefault();

            return datos;
        }




        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>objetos</returns>
        public List<TblUsuariosXPerfil> Consultar()
        {
            var datos = (from item in context.TblUsuariosXPerfil
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// Obtiene datos por código
        /// </summary>
        /// <param name="codigo">código</param>
        /// <returns>objeto</returns>
        public List<TblUsuariosXPerfil> Consultar_Perfil(string codigo)
        {
            if (string.IsNullOrEmpty(codigo))
                throw new ApplicationException("No se encontró el código.");

            var datos = (from item in context.TblUsuariosXPerfil
                         where item.Perfil.Equals(codigo)
                         select item).ToList();

            return datos;
        }


        public List<TblUsuariosXPerfil> Consultar_Usuario(string codigo)
        {
            if (string.IsNullOrEmpty(codigo))
                throw new ApplicationException("No se encontró el código.");

            var datos = (from item in context.TblUsuariosXPerfil
                         where item.Usuario.Equals(codigo)
                         select item).ToList();

            return datos;
        }


        #region ConsultarIdSeguridad
        /// <summary>
        /// Obtiene datos por código
        /// </summary>
        /// <param name="codigo">código</param>
        /// <returns>objeto</returns>
        public TblUsuariosXPerfil Consultar(string identificacion)
        {
            if (string.IsNullOrEmpty(identificacion))
                throw new ApplicationException("No se encontró el código.");

            Guid Id_seguridad = new Guid();
            try
            {
                Id_seguridad = new Guid(identificacion);
            }
            catch (Exception)
            {
            }

            var datos = (from item in context.TblUsuariosXPerfil
                         where item.Perfil.Equals(identificacion) ||
                               item.IdSeguridad == Id_seguridad
                         select item).FirstOrDefault();

            return datos;
        }



        #endregion

        #endregion Consular

        #region Insertar
        /// <summary>
        /// Crear
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblUsuariosXPerfil Insertar(TblUsuariosXPerfil objeto)
        {
            TblUsuariosXPerfil objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");


                objeto_retorno = this.Add(objeto);
            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (objeto != null)
                    mensaje_adicional = string.Format("Código '{0}'", objeto.Usuario);

                ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
            }

            return objeto_retorno;
        }

        #endregion Insertar

        #region InsertarPerfil
        /// <summary>
        /// Crear
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblUsuariosXPerfil InsertarPerfil(TblUsuariosXPerfil objeto)
        {
            TblUsuariosXPerfil objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");


                objeto_retorno = this.Add(objeto);
            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (objeto != null)
                    mensaje_adicional = string.Format("Código '{0}'", objeto.Perfil);

                ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
            }

            return objeto_retorno;
        }

        #endregion Insertar

        #region Actualizar
        /// <summary>
        /// Actualizar
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <param name="codigo">código actual</param>
        /// <returns>objeto</returns>
        public TblUsuariosXPerfil Actualizar(Guid IdSeguridad, TblUsuariosXPerfil objeto)
        {
            TblUsuariosXPerfil objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = Consultar(objeto.IdSeguridad.ToString());

                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");

                this.Delete(objeto_retorno);

                objeto_retorno = this.Add(objeto);

            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (objeto != null)
                    mensaje_adicional = string.Format("Código '{0}'", objeto.Perfil);

                ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
            }

            return objeto_retorno;
        }

        #endregion Actualizar

        #region Eliminar
        /// <summary>
        /// Eliminar
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblUsuariosXPerfil Eliminar(TblUsuariosXPerfil objeto)
        {
            TblUsuariosXPerfil objeto_retorno = null;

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
                    mensaje_adicional = string.Format("Código '{0}'", objeto.Perfil);

                ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
            }

            return objeto_retorno;
        }

        #endregion Eliminar

    }
}
