using HGICtrlFormatos.Informes;
using HGICtrlGeneral;
using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlFormatos
{
	public class Ctrl_Planillas : BaseObject<TblPlantillas>
	{
		#region Constructores
		public Ctrl_Planillas(ModeloAutenticacion autenticacion) : base(autenticacion) { }
		#endregion

		#region Consultar

		public List<TblPlantillas> Consultar()
		{
			try
			{
				var datos = (from item in context.TblPlantillas
							 select item).ToList();

				return datos;
			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}
		}

		public List<TblPlantillas> Consultar(string informe)
		{
			try
			{
				var datos = (from item in context.TblPlantillas
							 where item.Informe.Equals(informe)
							 && item.Aplicacion == this.autenticacion.App_Codigo
							 && item.Usuario.Equals(this.autenticacion.App_Usuario)
							 select item).ToList();

				return datos;
			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}
		}

		public TblPlantillas Consultar(string informe, string plantilla)
		{
			try
			{
				var datos = (from item in context.TblPlantillas
							 where item.Informe.Equals(informe)
							 && item.Aplicacion == this.autenticacion.App_Codigo
							 && item.Usuario.Equals(this.autenticacion.App_Usuario)
							 && item.Plantilla.Equals(plantilla)
							 select item).FirstOrDefault();

				return datos;
			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}
		}

		public TblPlantillas Consultar(string informe, Guid plantilla)
		{
			try
			{
				var datos = (from item in context.TblPlantillas
							 where item.Informe.Equals(informe)
							 && item.Aplicacion == this.autenticacion.App_Codigo
							 && item.Usuario.Equals(this.autenticacion.App_Usuario)
							 && item.IdSeguridad == plantilla
							 select item).FirstOrDefault();

				return datos;
			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}
		}

		public TblPlantillas Consultar(string informe, string plantilla, string usuario)
		{
			try
			{
				var datos = (from item in context.TblPlantillas
							 where item.Informe.Equals(informe)
							 && item.Aplicacion == this.autenticacion.App_Codigo
							 && item.Usuario.Equals(usuario)
							 && item.Plantilla.Equals(plantilla)
							 select item).FirstOrDefault();

				return datos;
			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}
		}

		#endregion

		#region Insertar

		public TblPlantillas Insertar(CondicionReporte condicion_reporte)
		{
			TblPlantillas objeto_retorno = new TblPlantillas();

			try
			{
				objeto_retorno.Informe = condicion_reporte.Informe;
				objeto_retorno.Usuario = this.autenticacion.App_Usuario;
				objeto_retorno.Aplicacion = this.autenticacion.App_Codigo;
				objeto_retorno.Plantilla = condicion_reporte.TblPlantilla_Plantilla;

				try
				{
					this.Delete(objeto_retorno);
				}
				catch (Exception)
				{
				}

				objeto_retorno = Convertir(objeto_retorno, condicion_reporte);

				objeto_retorno = this.Add(objeto_retorno);
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto_retorno != null)
					mensaje_adicional = string.Format("Código '{0}'", condicion_reporte.TblPlantilla_Plantilla);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}

		#endregion

		#region Eliminar
		public TblPlantillas Eliminar(string informe, string plantilla)
		{
			TblPlantillas objeto_retorno = null;

			try
			{
				objeto_retorno = Consultar(informe, plantilla);

				if (objeto_retorno == null)
					throw new ApplicationException("No se encontraron datos.");

				this.Delete(objeto_retorno);

			}
			catch (Exception e)
			{
				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_ELIMINAR, string.Empty);
			}

			return objeto_retorno;
		}
		#endregion

		#region CopiarPlantilla

		public TblPlantillas CopiarPlantilla(string informe, string plantilla, string usuario_copia)
		{
			try
			{
				//Obtiene la plantilla del usuario actual
				TblPlantillas datos_plantilla = Consultar(informe, Guid.Parse(plantilla));

				if (datos_plantilla == null)
					throw new ApplicationException("No se encontraron datos para la plantilla que desea copiar.");

				//Valida si la plantilla a copiar ya existe para el usuario solicitado.
				TblPlantillas datos_plantilla_usuario = Consultar(informe, plantilla, usuario_copia);

				if (datos_plantilla_usuario != null)
					this.Delete(datos_plantilla_usuario);

				context.Detach(datos_plantilla);

				TblPlantillas datos_plantilla_copia = new TblPlantillas();
				datos_plantilla_copia = datos_plantilla;
				datos_plantilla_copia.IdSeguridad = Guid.NewGuid();
				datos_plantilla_copia.Usuario = usuario_copia;
				this.Add(datos_plantilla_copia);

				return datos_plantilla;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		#endregion

		#region Convertir

		public TblPlantillas Convertir(TblPlantillas objeto_retorno, CondicionReporte condicion_reporte)
		{
			try
			{
				objeto_retorno.IdSeguridad = Guid.NewGuid();
				objeto_retorno.Titulo = condicion_reporte.Titulo_Informe;

				try
				{
					Ctrl_Empresas ctrl_empresa = new Ctrl_Empresas(autenticacion);
					TblEmpresas datos_empresa = ctrl_empresa.Consultar(autenticacion.App_Parametros.UsuarioCodigoEmpresa);

					if (datos_empresa != null)
					{
						objeto_retorno.IntFuenteTam = datos_empresa.StrFuenteTamano;
						objeto_retorno.StrFuenteNom = datos_empresa.StrFuenteNombre;
					}
				}
				catch (Exception)
				{
				}

				//************************************ LISTAS ************************************
				objeto_retorno.Muestra1 = condicion_reporte.AGrupoRep[0].Muestra;
				objeto_retorno.StrCampo1 = condicion_reporte.AGrupoRep[0].Campo;
				objeto_retorno.StrTexto1 = condicion_reporte.AGrupoRep[0].Texto;
				objeto_retorno.IntSp1 = Convert.ToInt16(condicion_reporte.AGrupoRep[0].Sp);
				objeto_retorno.IntRepite1 = Convert.ToInt16(condicion_reporte.AGrupoRep[0].Repite);
				objeto_retorno.IntBorde1 = condicion_reporte.AGrupoRep[0].Borde;
				objeto_retorno.StrOrden1 = condicion_reporte.AGrupoRep[0].OrdenC;
				objeto_retorno.IntOrden1 = Convert.ToInt16(condicion_reporte.AGrupoRep[0].OrdenAsc);
				objeto_retorno.IntAlto1 = condicion_reporte.AGrupoRep[0].Alto;

				objeto_retorno.Muestra2 = condicion_reporte.AGrupoRep[1].Muestra;
				objeto_retorno.StrCampo2 = condicion_reporte.AGrupoRep[1].Campo;
				objeto_retorno.StrTexto2 = condicion_reporte.AGrupoRep[1].Texto;
				objeto_retorno.IntSp2 = Convert.ToInt16(condicion_reporte.AGrupoRep[1].Sp);
				objeto_retorno.IntRepite2 = Convert.ToInt16(condicion_reporte.AGrupoRep[1].Repite);
				objeto_retorno.IntBorde2 = condicion_reporte.AGrupoRep[1].Borde;
				objeto_retorno.StrOrden2 = condicion_reporte.AGrupoRep[1].OrdenC;
				objeto_retorno.IntOrden2 = Convert.ToInt16(condicion_reporte.AGrupoRep[1].OrdenAsc);
				objeto_retorno.IntAlto2 = condicion_reporte.AGrupoRep[1].Alto;

				objeto_retorno.Muestra3 = condicion_reporte.AGrupoRep[2].Muestra;
				objeto_retorno.StrCampo3 = condicion_reporte.AGrupoRep[2].Campo;
				objeto_retorno.StrTexto3 = condicion_reporte.AGrupoRep[2].Texto;
				objeto_retorno.IntSp3 = Convert.ToInt16(condicion_reporte.AGrupoRep[2].Sp);
				objeto_retorno.IntRepite3 = Convert.ToInt16(condicion_reporte.AGrupoRep[2].Repite);
				objeto_retorno.IntBorde3 = condicion_reporte.AGrupoRep[2].Borde;
				objeto_retorno.StrOrden3 = condicion_reporte.AGrupoRep[2].OrdenC;
				objeto_retorno.IntOrden3 = Convert.ToInt16(condicion_reporte.AGrupoRep[2].OrdenAsc);
				objeto_retorno.IntAlto3 = condicion_reporte.AGrupoRep[2].Alto;

				objeto_retorno.Muestra4 = condicion_reporte.AGrupoRep[3].Muestra;
				objeto_retorno.StrCampo4 = condicion_reporte.AGrupoRep[3].Campo;
				objeto_retorno.StrTexto4 = condicion_reporte.AGrupoRep[3].Texto;
				objeto_retorno.IntSp4 = Convert.ToInt16(condicion_reporte.AGrupoRep[3].Sp);
				objeto_retorno.IntRepite4 = Convert.ToInt16(condicion_reporte.AGrupoRep[3].Repite);
				objeto_retorno.IntBorde4 = condicion_reporte.AGrupoRep[3].Borde;
				objeto_retorno.StrOrden4 = condicion_reporte.AGrupoRep[3].OrdenC;
				objeto_retorno.IntOrden4 = Convert.ToInt16(condicion_reporte.AGrupoRep[3].OrdenAsc);
				objeto_retorno.IntAlto4 = condicion_reporte.AGrupoRep[3].Alto;

				objeto_retorno.Muestra5 = condicion_reporte.AGrupoRep[4].Muestra;
				objeto_retorno.StrCampo5 = condicion_reporte.AGrupoRep[4].Campo;
				objeto_retorno.StrTexto5 = condicion_reporte.AGrupoRep[4].Texto;
				objeto_retorno.IntSp5 = Convert.ToInt16(condicion_reporte.AGrupoRep[4].Sp);
				objeto_retorno.IntRepite5 = Convert.ToInt16(condicion_reporte.AGrupoRep[4].Repite);
				objeto_retorno.IntBorde5 = condicion_reporte.AGrupoRep[4].Borde;
				objeto_retorno.StrOrden5 = condicion_reporte.AGrupoRep[4].OrdenC;
				objeto_retorno.IntOrden5 = Convert.ToInt16(condicion_reporte.AGrupoRep[4].OrdenAsc);
				objeto_retorno.IntAlto5 = condicion_reporte.AGrupoRep[4].Alto;

				objeto_retorno.Muestra6 = condicion_reporte.AGrupoRep[5].Muestra;
				objeto_retorno.StrCampo6 = condicion_reporte.AGrupoRep[5].Campo;
				objeto_retorno.StrTexto6 = condicion_reporte.AGrupoRep[5].Texto;
				objeto_retorno.IntSp6 = Convert.ToInt16(condicion_reporte.AGrupoRep[5].Sp);
				objeto_retorno.IntRepite6 = Convert.ToInt16(condicion_reporte.AGrupoRep[5].Repite);
				objeto_retorno.IntBorde6 = condicion_reporte.AGrupoRep[5].Borde;
				objeto_retorno.StrOrden6 = condicion_reporte.AGrupoRep[5].OrdenC;
				objeto_retorno.IntOrden6 = Convert.ToInt16(condicion_reporte.AGrupoRep[5].OrdenAsc);
				objeto_retorno.IntAlto6 = condicion_reporte.AGrupoRep[5].Alto;

				objeto_retorno.Muestra7 = condicion_reporte.AGrupoRep[6].Muestra;
				objeto_retorno.StrCampo7 = condicion_reporte.AGrupoRep[6].Campo;
				objeto_retorno.StrTexto7 = condicion_reporte.AGrupoRep[6].Texto;
				objeto_retorno.IntSp7 = Convert.ToInt16(condicion_reporte.AGrupoRep[6].Sp);
				objeto_retorno.IntRepite7 = Convert.ToInt16(condicion_reporte.AGrupoRep[6].Repite);
				objeto_retorno.IntBorde7 = condicion_reporte.AGrupoRep[6].Borde;
				objeto_retorno.StrOrden7 = condicion_reporte.AGrupoRep[6].OrdenC;
				objeto_retorno.IntOrden7 = Convert.ToInt16(condicion_reporte.AGrupoRep[6].OrdenAsc);
				objeto_retorno.IntAlto7 = condicion_reporte.AGrupoRep[6].Alto;

				//************************************ COMBOS ************************************
				objeto_retorno.StrCol1 = condicion_reporte.Combo1;
				objeto_retorno.StrCol2 = condicion_reporte.Combo2;
				objeto_retorno.StrCol3 = condicion_reporte.Combo3;
				objeto_retorno.StrCol4 = condicion_reporte.Combo4;
				objeto_retorno.StrCol5 = condicion_reporte.Combo5;
				objeto_retorno.StrCol6 = condicion_reporte.Combo6;
				objeto_retorno.StrCol7 = condicion_reporte.Combo7;
				objeto_retorno.StrCol8 = condicion_reporte.Combo8;
				objeto_retorno.StrCol9 = condicion_reporte.Combo9;

				//************************************ ANCHO COMBOS ************************************
				objeto_retorno.IntAnchoCol1 = condicion_reporte.AnchoCombo1;
				objeto_retorno.IntAnchoCol2 = condicion_reporte.AnchoCombo2;
				objeto_retorno.IntAnchoCol3 = condicion_reporte.AnchoCombo3;
				objeto_retorno.IntAnchoCol4 = condicion_reporte.AnchoCombo4;
				objeto_retorno.IntAnchoCol5 = condicion_reporte.AnchoCombo5;
				objeto_retorno.IntAnchoCol6 = condicion_reporte.AnchoCombo6;
				objeto_retorno.IntAnchoCol7 = condicion_reporte.AnchoCombo7;
				objeto_retorno.IntAnchoCol8 = condicion_reporte.AnchoCombo8;
				objeto_retorno.IntAnchoCol9 = condicion_reporte.AnchoCombo9;

				//************************************ CHECK ************************************
				objeto_retorno.IntChk1 = Convert.ToInt32(condicion_reporte.Filtro1);
				objeto_retorno.IntChk2 = Convert.ToInt32(condicion_reporte.Filtro2);
				objeto_retorno.IntChk3 = Convert.ToInt32(condicion_reporte.Filtro3);
				objeto_retorno.IntChk4 = Convert.ToInt32(condicion_reporte.Filtro4);

				//************************************ TEXTOS ************************************
				objeto_retorno.StrTxt1 = condicion_reporte.Texto1.ToString();

				return objeto_retorno;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		#endregion

	}
}
