using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlNomina.Configuracion
{
	public class Ctrl_Conceptos : BaseObject<TblConceptosNom>
	{
		public class LiqConcepto
		{
			public string CodigoConceptoPpal { get; set; }
			public string CodigoConcepto { get; set; }
			public string DescripcionConcepto { get; set; }
		}


		#region Constructores

		public Ctrl_Conceptos(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion

		#region Insertar

		public TblConceptosNom Insertar(TblConceptosNom objeto)
		{
			TblConceptosNom objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto = Completar(objeto);

				objeto_retorno = this.Add(objeto);
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto.StrIdConcepto);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}

		#endregion

		#region Actualizar

		/// <summary>
		/// Actualiza un registro en base de datos
		/// </summary>
		/// <param name="objeto"></param>
		/// <returns></returns>
		public TblConceptosNom Actualizar(TblConceptosNom objeto)
		{
			TblConceptosNom objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto_retorno = Consultar(objeto.StrIdConcepto);

				if (objeto_retorno == null)
					throw new ApplicationException("Registro No encontrado.");

				objeto_retorno = this.Edit(objeto_retorno);
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto.StrIdConcepto);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}

		#endregion

		#region Eliminar

		/// <summary>
		/// Elimina un registro de TblConceptosNom
		/// </summary>
		/// <param name="objeto"></param>
		/// <returns></returns>
		public TblConceptosNom Eliminar(Guid IdSeguridad)
		{
			TblConceptosNom objeto_retorno = null;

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

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_ELIMINAR, mensaje_adicional);
			}

			return objeto_retorno;
		}

		#endregion

		#region Consultar

		/// <summary>
		/// Obtiene la lista de conceptos
		/// </summary>
		/// <returns></returns>
		public List<TblConceptosNom> Consultar()
		{
			try
			{
				var datos = (from item in context.TblConceptosNom
							 select item).ToList();

				return datos;
			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}
		}

		/// <summary>
		/// Obtiene los conceptos por código
		/// </summary>
		/// <param name="StrIdConcepto"></param>
		/// <returns></returns>
		public TblConceptosNom Consultar(string StrIdConcepto)
		{
			try
			{
				var datos = (from item in context.TblConceptosNom
							 where item.StrIdConcepto.Equals(StrIdConcepto)
							 select item).FirstOrDefault();

				return datos;
			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}
		}

		/// <summary>
		/// Obtiene los conceptos por código
		/// </summary>
		/// <param name="StrIdConcepto"></param>
		/// <returns></returns>
		public TblConceptosNom Consultar(Guid IdSeguridad)
		{
			try
			{
				if (IdSeguridad == null || IdSeguridad == Guid.Empty)
					throw new ApplicationException("No se encontró el id.");

				var datos = (from item in context.TblConceptosNom
							 where item.IdSeguridad == IdSeguridad
							 select item).FirstOrDefault();

				return datos;
			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}
		}

		public List<List<LiqConcepto>> ConsultarListas(string StrConceptoPPal)
		{
			try
			{
				List<List<LiqConcepto>> listas_retorno = new List<List<LiqConcepto>>();

				//Obtener Lista Destino
				List<LiqConcepto> lista_destino = (from item in context.TblLiqConceptos
												   join concepto_ppal in context.TblConceptosNom on item.StrConceptoLiq equals concepto_ppal.StrIdConcepto
												   where item.StrConceptoPPal.Equals(StrConceptoPPal)
												   select new LiqConcepto
												   {
													   CodigoConceptoPpal = item.StrConceptoPPal,
													   CodigoConcepto = item.StrConceptoLiq,
													   DescripcionConcepto = concepto_ppal.StrDescripcion,
												   }).ToList();

				if (lista_destino != null)
					listas_retorno.Add(lista_destino);

				List<LiqConcepto> lista_conceptos = (from item in context.TblConceptosNom
													 select new LiqConcepto
													 {
														 CodigoConceptoPpal = StrConceptoPPal,
														 CodigoConcepto = item.StrIdConcepto,
														 DescripcionConcepto = item.StrDescripcion,
													 }).ToList();

				List<LiqConcepto> lista_origen = lista_conceptos.Where(p => lista_destino.All(p2 => p2.CodigoConcepto != p.CodigoConcepto)).ToList();
				

				if (lista_origen != null)
					listas_retorno.Add(lista_origen);

				return listas_retorno;

			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}
		}


		#endregion

		#region Completar

		private TblConceptosNom Completar(TblConceptosNom objeto)
		{
			return objeto;
		}

		#endregion

	}
}
