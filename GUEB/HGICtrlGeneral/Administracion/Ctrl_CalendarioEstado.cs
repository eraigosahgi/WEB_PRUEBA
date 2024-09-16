using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral.Administracion
{
	public class Ctrl_CalendarioEstado : BaseObject<TblCalendarioEstado>
	{
		#region Constructores
		public Ctrl_CalendarioEstado(ModeloAutenticacion autenticacion) : base(autenticacion) { }
		#endregion



		public TblCalendarioEstado Consultar(short anyo, short periodo, int empresa, int aplicativo)
		{
			if (anyo == null)
				throw new ApplicationException("No se encontró el año.");

			if (periodo == null)
				throw new ApplicationException("No se encontró el periodo.");

			var datos = (from item in context.TblCalendarioEstado
						 where item.IntAno == anyo
							&& item.IntPeriodo == periodo
							&& item.IntEmpresa == empresa
							&& item.IntAplicativo == aplicativo
						 select item).FirstOrDefault();
			return datos;
		}





		#region Insertar

		/// <summary>
		/// Crear
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblCalendarioEstado Insertar(TblCalendarioEstado objeto)
		{
			TblCalendarioEstado objeto_retorno = null;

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
					mensaje_adicional = string.Format("Código '{0}-{1}'", objeto.IntAno, objeto.IntPeriodo);

				throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
			}

			return objeto_retorno;
		}

		#endregion



		/// <summary>
		/// Actualizar
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <param name="codigo">código actual</param>
		/// <returns>objeto</returns>
		public TblCalendarioEstado Actualizar(TblCalendarioEstado objeto)
		{
			TblCalendarioEstado objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto_retorno = Consultar(objeto.IntAno, objeto.IntPeriodo, objeto.IntEmpresa, objeto.IntAplicativo);

				if (objeto_retorno == null)
					throw new ApplicationException("Registro No encontrado.");

				objeto_retorno.IntAno = objeto.IntAno;
				objeto_retorno.IntPeriodo = objeto.IntPeriodo;
				objeto_retorno.IntEmpresa = objeto.IntEmpresa;
				objeto_retorno.IntCerrado = objeto.IntCerrado;

				objeto_retorno = this.Edit(objeto_retorno);
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}-{1}'", objeto.IntAno, objeto.IntPeriodo);

				throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
			}

			return objeto_retorno;
		}




		public TblCalendarioEstado CerrarCalendario(TblCalendarioEstado objeto)
		{
			TblCalendarioEstado objeto_retorno = null;
			try
			{
				objeto_retorno = Consultar(objeto.IntAno, objeto.IntPeriodo, objeto.IntEmpresa, objeto.IntAplicativo);

				if (objeto_retorno == null)
					objeto_retorno = Insertar(objeto);
				else
					objeto_retorno = Actualizar(objeto);
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}-{1}'", objeto.IntAno, objeto.IntPeriodo);

				throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
			}

			return objeto_retorno;
		}



	}
}
