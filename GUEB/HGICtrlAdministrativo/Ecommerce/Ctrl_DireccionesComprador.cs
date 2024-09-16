using HGICtrlGeneral.Localizacion;
using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlAdministrativo.Ecommerce
{
	public class Ctrl_DireccionesComprador : BaseObject<TblDireccionesComprador>
	{
		public class DireccionDetallada
		{
			public Guid IdComprador { get; set; }
			public Guid IdSeguridad { get; set; }
			public string StrCiudad { get; set; }
			public string StrDesCiudad { get; set; }
			public string StrDepartamento { get; set; }
			public string StrDesDepartamento { get; set; }
			public string StrDireccion { get; set; }
			public string StrObservaciones { get; set; }
		}

		#region Constructores
		public Ctrl_DireccionesComprador(ModeloAutenticacion autenticacion) : base(autenticacion) { }
		#endregion

		#region Insertar

		public TblDireccionesComprador Insertar(TblDireccionesComprador objeto)
		{
			TblDireccionesComprador objeto_retorno = null;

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

		public TblDireccionesComprador Actualizar(TblDireccionesComprador objeto)
		{
			TblDireccionesComprador objeto_retorno = null;
			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto_retorno = Consultar(objeto.IdSeguridad);

				if (objeto_retorno == null)
					throw new ApplicationException("Registro No encontrado.");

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

		public TblDireccionesComprador Eliminar(Guid IdSeguridad)
		{
			TblDireccionesComprador objeto_retorno = null;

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

		public TblDireccionesComprador Consultar(Guid id_seguridad)
		{
			var datos = (from item in context.TblDireccionesComprador
						 where item.IdSeguridad == id_seguridad
						 select item).FirstOrDefault();

			return datos;
		}

		public List<DireccionDetallada> ConsultarPorComprador(Guid id_comprador)
		{
			var datos = (from item in context.TblDireccionesComprador
						 where item.IdComprador == id_comprador
						 select item).ToList();

			try
			{
				if (datos == null || datos.Count == 0)
				{
					Ctrl_EcommerceComprador ctrl_comprador = new Ctrl_EcommerceComprador(autenticacion);
					TblEcommerceComprador datos_comprador = ctrl_comprador.Consultar(id_comprador);

					if (datos_comprador != null)
					{
						TblDireccionesComprador direccion = new TblDireccionesComprador();
						direccion.IdComprador = datos_comprador.Guid;
						direccion.StrCiudad = datos_comprador.StrCiudad;
						direccion.StrDireccion = datos_comprador.StrDireccion;
						datos.Add(Insertar(direccion));
					}
				}
			}
			catch (Exception)
			{
				throw;
			}

			List<DireccionDetallada> retorno = new List<DireccionDetallada>();

			Ctrl_Ciudades ctrl_ciudades = new Ctrl_Ciudades(autenticacion);
			Ctrl_Departamentos ctrl_departamentos = new Ctrl_Departamentos(autenticacion);

			foreach (var item in datos)
			{
				DireccionDetallada item_direccion = new DireccionDetallada();
				item_direccion.IdComprador = item.IdComprador;
				item_direccion.IdSeguridad = item.IdSeguridad;
				item_direccion.StrCiudad = item.StrCiudad;

				TblCiudades datos_ciudad = ctrl_ciudades.Consultar(item.StrCiudad);

				if (datos_ciudad != null)
				{
					item_direccion.StrDesCiudad = datos_ciudad.StrDescripcion;
					item_direccion.StrDepartamento = datos_ciudad.StrDepartamento;
					TblDepartamento datos_depto = ctrl_departamentos.Consultar(datos_ciudad.StrDepartamento);

					if (datos_depto != null)
						item_direccion.StrDesDepartamento = datos_depto.StrDescripcion;
				}

				item_direccion.StrDireccion = item.StrDireccion;
				item_direccion.StrObservaciones = item.StrObservaciones;

				retorno.Add(item_direccion);
			}

			return retorno;
		}

		#endregion
	}
}
