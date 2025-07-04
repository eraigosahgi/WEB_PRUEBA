using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlContable.ActivosFijos
{
	public class Ctrl_Activos : BaseObject<TblConActivos>
	{
		public Ctrl_Activos(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#region Insertar

		/// <summary>
		/// Crear
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblConActivos Insertar(TblConActivos objeto)
		{
			TblConActivos objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto.IdSeguridad = Guid.NewGuid();

				objeto_retorno = this.Add(objeto);
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto.IdSeguridad);

				throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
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
		public TblConActivos Actualizar(TblConActivos objeto)
		{
			TblConActivos objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto_retorno = this.Edit(objeto);

			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto.IdSeguridad);

				throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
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
		public TblConActivos Eliminar(Guid IdSeguridad)
		{
			TblConActivos objeto_retorno = null;

			try
			{
				if (IdSeguridad == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto_retorno = Consultar(IdSeguridad);

				if (objeto_retorno == null)
					throw new ApplicationException("No se encontraron datos.");

				this.Delete(objeto_retorno);

			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (IdSeguridad != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto_retorno);

				throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
			}

			return objeto_retorno;
		}

		#endregion

		#region Consultar


		/// <summary>
		/// Obtiene la lista de Ciudades.
		/// </summary>
		/// <returns></returns>
		public List<TblConActivos> Consultar()
		{
			try
			{
				var datos = (from item in context.TblConActivos
							 where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
							 select item).ToList();

				return datos;
			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}
		}

		/// <summary>
		///  Obtiene los datos del grupo contable por empresa y código
		/// </summary>
		/// <param name="IntIdConGrupo">Código del grupo</param>
		/// <param name="IntEmpresa">Código de la empresa</param>
		/// <returns></returns>
		public TblConActivos Consultar(string StrIdActivo)
		{
			try
			{
				var datos = (from item in context.TblConActivos
							 where item.StrIdActivo.Equals(StrIdActivo)
								   && item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
							 select item).FirstOrDefault();

				return datos;
			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}
		}

		/// <summary>
		/// Obtiene el grupo contable de base de datos por id de seguridad.
		/// </summary>
		/// <param name="idSeguridad"></param>
		/// <returns></returns>
		public TblConActivos Consultar(Guid IdSeguridad)
		{
			try
			{
				if (IdSeguridad == null || IdSeguridad == Guid.Empty)
					throw new ApplicationException("No se encontró el id.");

				var datos = (from item in context.TblConActivos
							 where item.IdSeguridad == IdSeguridad
							 && item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
							 select item).FirstOrDefault();

				return datos;
			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}
		}

        #endregion


        #region Servicios Web
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene el activo fijo de una empresa
        /// </summary>
        /// <param name="empresa">empresa</param>
        /// <param name="comprobante">comprobante</param>
        /// <returns>Activo fijo de una empresa</returns>
        public TblConActivos ConsultarActivos(short empresa, string comprobante)
        {
            try
            {
                var datos = (from item in context.TblConActivos
                             where item.IntEmpresa == empresa 
                                  && (item.StrIdActivo.Equals(comprobante) || comprobante.Equals("*"))
                             select item).FirstOrDefault();

                return datos;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista de activos o uno especifico por código
        /// </summary>
        /// <param name="codigo">codigo</param>
        /// <returns>Lista de TblCategoriasProd</returns>
        public List<TblConActivos> ConsultarCodigo(string empresa, string codigo_activo, string serie_activo, string sucursal)
        {
            try
            {
                short empresa_query = 0;
                short.TryParse(empresa, out empresa_query);

                var _informe = (from activo in context.TblConActivos
                                where (activo.IntEmpresa == empresa_query || empresa.Equals("*"))
                                && (activo.StrIdActivo.Equals(codigo_activo) || codigo_activo.Equals("*"))
                                && (activo.StrSerie.Equals(serie_activo) || serie_activo.Equals("*"))
                                && (activo.StrSucursal.Equals(sucursal) || sucursal.Equals("*"))
                                orderby activo.StrIdActivo
                                select activo).ToList();

                return _informe;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Valida la existencia del documento contable detallado
        /// </summary>
        /// <param name="empresa">empresa</param>
        /// <param name="comprobante">comprobante</param>
        /// <param name="documento">documento</param>
        /// <param name="id">id</param>
        /// <returns>Bool</returns>
        public bool ValidarExistenciaActivoFijo(short empresa, string comprobante)
        {
            if (empresa <= 0)
                throw new ApplicationException("No se encontró la empresa.");

            if (string.IsNullOrEmpty(comprobante))
                throw new ApplicationException("No se encontró el comprobante.");

            var DoConDetalle_validado = ConsultarActivos(empresa, comprobante);

            if (DoConDetalle_validado != null)
                return true;
            else
                throw new ApplicationException("El activo fijo no existe.");
        }

        #endregion


    }
}
