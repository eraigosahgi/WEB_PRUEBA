using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral
{
    public class Ctrl_Contactos : BaseObject<TblContactos>
    {
        #region Contructores

        public Ctrl_Contactos(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Insertar
        /// <summary>
        /// Agrega un nuevo registro en TblUsuariosCaja
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
		public TblContactos Insertar(TblContactos objeto)
        {
            TblContactos objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                if (objeto.IntPerfil == null)
                    objeto.IntPerfil = 0;

                objeto_retorno = this.Add(objeto);
            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
        }
        #endregion

        #region Actualizar
        /// <summary>
        /// Actualiza un registro existente en TblUsuariosCaja
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
		public TblContactos Actualizar(TblContactos objeto)
        {
            TblContactos objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                if (objeto.StrApellidos == null)
                    objeto.StrApellidos = "";

                if (objeto.StrNombres == null)
                    objeto.StrNombres = "";

                if(objeto.DatFechaNac == null)
                    objeto.DatFechaNac = Cl_Fecha.GetFecha();

                if (objeto.StrCargo == null)
                    objeto.StrCargo = "";

                if (objeto.StrProfesion == null)
                    objeto.StrProfesion = "0";

                if (objeto.StrParentesco == null)
                    objeto.StrParentesco = "0";

                if (objeto.StrMail == null)
                    objeto.StrMail = "";

                if (objeto.StrTelefono == null)
                    objeto.StrTelefono = "";

                if (objeto.StrExtension == null)
                    objeto.StrExtension = "";

                if (objeto.StrCelular == null)
                    objeto.StrCelular = "";
                
                if (objeto.DatFechaAct == null)
                    objeto.DatFechaAct = Cl_Fecha.GetFecha();

                if (objeto.IntPerfil == null)
                    objeto.IntPerfil = 0;

                if (objeto.StrDireccion == null)
                    objeto.StrDireccion = "";

                if (objeto.StrCiudad == null)
                    objeto.StrCiudad = "";

                //Se crea lista de parametros
                List<SqlParameter> sql_parametros = new List<SqlParameter>()
                {
                    new SqlParameter("@IdSeguridad", objeto.IdSeguridad),
                    new SqlParameter("@StrIdContacto", objeto.StrIdContacto),
                    new SqlParameter("@StrTercero", objeto.StrTercero),
                    new SqlParameter("@StrApellidos", objeto.StrApellidos),
                    new SqlParameter("@StrNombres", objeto.StrNombres),
                    new SqlParameter("@DatFechaNac", objeto.DatFechaNac),
                    new SqlParameter("@StrCargo", objeto.StrCargo),
                    new SqlParameter("@StrProfesion", objeto.StrProfesion),
                    new SqlParameter("@StrParentesco", objeto.StrParentesco),
                    new SqlParameter("@StrMail", objeto.StrMail),
                    new SqlParameter("@StrTelefono", objeto.StrTelefono),
                    new SqlParameter("@StrExtension", objeto.StrExtension),
                    new SqlParameter("@StrCelular", objeto.StrCelular),
                    new SqlParameter("@DatFechaAct", objeto.DatFechaAct),
                    new SqlParameter("@IntPerfil", objeto.IntPerfil),
                    new SqlParameter("@StrDireccion", objeto.StrDireccion),
                    new SqlParameter("@StrCiudad", objeto.StrCiudad),

                };

                string sql_script = string.Format("UPDATE TblContactos set ")
                + "StrIdContacto = @StrIdContacto, "
                + "StrTercero = @StrTercero, "
                + "StrApellidos = @StrApellidos, "
                + "StrNombres = @StrNombres, "
                + "DatFechaNac = @DatFechaNac, "
                + "StrCargo = @StrCargo, "
                + "StrProfesion = @StrProfesion, "
                + "StrParentesco = @StrParentesco, "
                + "StrMail = @StrMail, "
                + "StrTelefono = @StrTelefono, "
                + "StrExtension = @StrExtension, "
                + "StrCelular = @StrCelular, "
                + "DatFechaAct = @DatFechaAct, "
                + "IntPerfil = @IntPerfil, "
                + "StrDireccion = @StrDireccion, "
                + "StrCiudad = @StrCiudad "
                + "WHERE IdSeguridad = @IdSeguridad";

                var datos = context.Database.ExecuteSqlCommand(sql_script, sql_parametros.ToArray());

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
        /// Elimina un registro en TblUsuariosCaja
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblContactos Eliminar(Guid StrIdSeguridad)
        {
            TblContactos objeto_retorno = null;

            try
            {
                objeto_retorno = Consultar(StrIdSeguridad);

                if (objeto_retorno == null)
                    throw new ApplicationException("No se encontraron datos.");

                this.Delete(objeto_retorno);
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
        public List<TblContactos> Consultar()
        {
            var datos = (from item in context.TblContactos
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// Obtiene datos por código
        /// </summary>
        /// <param name="codigo">cÃ³digo</param>
        /// <returns>datos</returns>
        public TblContactos Consultar(string codigo)
        {
            if (string.IsNullOrEmpty(codigo))
                throw new ApplicationException("No se encontró el código.");

            var datos = (from item in context.TblContactos
                         where item.StrIdContacto.Equals(codigo)
                         select item).FirstOrDefault();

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
                    resultado = DataSourceLoader.Load(context.TblContactos, loadOptions);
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
        public TblContactos Consultar(Guid codigo)
        {
            if (codigo == null)
                throw new ApplicationException("No se encontrÃ³ el cÃ³digo.");

            var datos = (from item in context.TblContactos
                         where item.IdSeguridad == codigo
                         select item).FirstOrDefault();

            return datos;
        }

        #endregion

        #region Servicios Web
        /// <summary>
        /// Obtiene la lista de los contactos por tercero
        /// </summary>
        /// <param name="id_tercero">id_tercero</param>
        /// <returns>Lista de los contactos por tercero</returns>
        public List<TblContactos> ConsultarLista(string id_tercero)
        {
            var contactos = (from contacto in context.TblContactos
                             where (contacto.StrTercero.Equals(id_tercero) || id_tercero.Equals("*"))
                             select contacto).ToList();

            return contactos;
        }

        #endregion 

    }
}
