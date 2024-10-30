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

namespace HGICtrlCrm.Servicio
{
    public class Ctrl_ContactosReferencia : BaseObject<TblContactosReferencia>
    {
        #region Constructores    
        public Ctrl_ContactosReferencia(ModeloAutenticacion autenticacion) : base(autenticacion) { }
        #endregion

        #region Insertar
        /// <summary>
        /// Agrega un nuevo registro en TblUsuariosCaja
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
		public TblContactosReferencia Insertar(TblContactosReferencia objeto)
        {
            TblContactosReferencia objeto_retorno = null;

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

        #region Actualizar
        /// <summary>
        /// Actualiza un registro existente en TblUsuariosCaja
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
		public TblContactosReferencia Actualizar(TblContactosReferencia objeto)
        {
            TblContactosReferencia objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                if (objeto.DatFecha1 == null)
                    objeto.DatFecha1 = Cl_Fecha.GetFecha();

                if (objeto.DatFecha2 == null)
                    objeto.DatFecha2 = Cl_Fecha.GetFecha();

                if (objeto.IntChequeo1 == null)
                    objeto.IntChequeo1 = 0;

                if (objeto.IntChequeo2 == null)
                    objeto.IntChequeo2 = 0;

                if (objeto.IntValor1 == null)
                    objeto.IntValor1 = 0;

                if (objeto.IntValor2 == null)
                    objeto.IntValor2 = 0;

                if (objeto.StrObservaciones == null)
                    objeto.StrObservaciones = "";

                //Se crea lista de parametros
                List<SqlParameter> sql_parametros = new List<SqlParameter>()
                {
                    new SqlParameter("@IdSeguridad", objeto.IdSeguridad),
                    new SqlParameter("@StrTercero", objeto.StrTercero),
                    new SqlParameter("@StrContacto", objeto.StrContacto),
                    new SqlParameter("@StrReferencia", objeto.StrReferencia),
                    new SqlParameter("@DatFecha1", objeto.DatFecha1),
                    new SqlParameter("@DatFecha2", objeto.DatFecha2),
                    new SqlParameter("@IntChequeo1", objeto.IntChequeo1),
                    new SqlParameter("@IntChequeo2", objeto.IntChequeo2),
                    new SqlParameter("@IntValor1", objeto.IntValor1),
                    new SqlParameter("@IntValor2", objeto.IntValor2),
                    new SqlParameter("@StrObservaciones", objeto.StrObservaciones),

                };

                string sql_script = string.Format("UPDATE TblContactosReferencia set ")
                + "StrTercero = @StrTercero, "
                + "StrContacto = @StrContacto, "
                + "StrReferencia = @StrReferencia, "
                + "DatFecha1 = @DatFecha1, "
                + "DatFecha2 = @DatFecha2, "
                + "IntChequeo1 = @IntChequeo1, "
                + "IntChequeo2 = @IntChequeo2, "
                + "IntValor1 = @IntValor1, "
                + "IntValor2 = @IntValor2, "
                + "StrObservaciones = @StrObservaciones "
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
        public TblContactosReferencia Eliminar(Guid StrIdSeguridad)
        {
            TblContactosReferencia objeto_retorno = null;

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
		/// Obtiene lista de referencias del tercero
		/// </summary>
		/// <param name="loadOptions"></param>
		/// <returns>Lista de referencias</returns>
		public LoadResult ObtenerLista(DataSourceLoadOptions loadOptions, string codigo_tercero, string codigo_referencia)
        {
            try
            {
                LoadResult resultado = new LoadResult();
                context.Configuration.LazyLoadingEnabled = false;

                List<ContactosTercero> listaContactosTercero = (from c in context.TblContactos
                                                                join r in context.TblContactosReferencia on c.StrTercero equals r.StrTercero
                                                                where c.StrTercero.Equals(codigo_tercero) && r.StrReferencia.Equals(codigo_referencia)

                                                                select new ContactosTercero
                                                                {
                                                                    //StrIdContacto = ContactosTercero.StrIdContacto,
                                                                    StrTercero = r.StrTercero,
                                                                    //StrTercero = contacto.StrTercero,
                                                                    StrApellidos = c.StrApellidos,
                                                                    StrNombres = c.StrNombres,
                                                                    //DatFechaNac = contactos.DatFechaNac,
                                                                    //StrCargo = contactos.StrCargo,
                                                                    //StrProfesion = contactos.StrProfesion,
                                                                    //StrParentesco = contactos.StrParentesco,
                                                                    //StrMail = contactos.StrMail,
                                                                    //StrTelefono = contactos.StrTelefono,
                                                                    //StrExtension = contactos.StrExtension,
                                                                    //StrCelular = contactos.StrCelular,
                                                                    //DatFechaAct = contactos.DatFechaAct,
                                                                    //IntPerfil = contactos.IntPerfil,
                                                                    //StrDireccion = contactos.StrDireccion,
                                                                    //StrCiudad = contactos.StrCiudad,
                                                                    tipo = "Lista de contactos",
                                                                    IdSeguridad = c.IdSeguridad,


                                                                }).Distinct().ToList();

                // Realizar consulta
                resultado = DataSourceLoader.Load(listaContactosTercero, loadOptions);

                // Devolver resultado
                return resultado;
            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }
        }

        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>datos</returns>
        public List<TblContactosReferencia> Consultar()
        {
            var datos = (from item in context.TblContactosReferencia
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// Obtiene datos por código
        /// </summary>
        /// <param name="codigo">cÃ³digo</param>
        /// <returns>datos</returns>
        public TblContactosReferencia Consultar(string codigo)
        {
            if (string.IsNullOrEmpty(codigo))
                throw new ApplicationException("No se encontró el código.");

            var datos = (from item in context.TblContactosReferencia
                         where item.StrReferencia.Equals(codigo)
                         select item).FirstOrDefault();

            return datos;
        }

        /// <summary>
        /// Consultar Directores de Proyecto
        /// </summary>
        /// <param name="PTercero">Tercero</param>
        /// <param name="PReferencia">Referencia</param>
        /// <returns></returns>
        public List<TblContactosReferencia> GetDirectoresProyecto(string PTercero, string PReferencia)
        {
            context.Configuration.LazyLoadingEnabled = false;
            var resultado = (from contacto in context.TblContactosReferencia.Include("TblContactos")
                             where contacto.StrTercero.Equals(PTercero)
                                   && contacto.StrReferencia.Equals(PReferencia)
                                   && contacto.IntChequeo2 > 0
                             orderby contacto.IntChequeo2, contacto.StrContacto
                             select contacto).ToList();
            return resultado;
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
                    resultado = DataSourceLoader.Load(context.TblContactosReferencia, loadOptions);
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
        public TblContactosReferencia Consultar(Guid codigo)
        {
            if (codigo == null)
                throw new ApplicationException("No se encontrÃ³ el cÃ³digo.");

            var datos = (from item in context.TblContactosReferencia
                         where item.IdSeguridad == codigo
                         select item).FirstOrDefault();

            return datos;
        }
        #endregion Consultar
    }

    public class ContactosTercero
    {
        public string StrTercero { get; set; }
        public string StrApellidos { get; set; }
        public string StrNombres { get; set; }
        public string tipo { get; set; }
        public Guid IdSeguridad { get; set; }
    }
}
