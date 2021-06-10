using DevExpress.XtraReports.UI;
using HGICtrlGeneral;
using HGICtrlGeneral.Contable;
using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.Modelo;
using HGIData.Objetos;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlContable.Movimientos
{
	public partial class Ctrl_ConDocumentos : BaseObject<TblConDocumentos>
	{

		public ConDocumentos ConvertirFormato(Guid IdSeguridad)
		{
			try
			{
				ConDocumentos objeto_retorno = new ConDocumentos();
				TblConDocumentos datos_doc = this.ConsultarPorCodigo(IdSeguridad);

				if (datos_doc == null)
					throw new ApplicationException("Documento no encontrado.");

				objeto_retorno.Documento = datos_doc.IntDocumento;
				objeto_retorno.Estado = datos_doc.IntEstado;
				objeto_retorno.Fecha = datos_doc.DatFecha;

				objeto_retorno.Usuario = autenticacion.App_Usuario;

				if (autenticacion.App_Parametros != null)
					objeto_retorno.UsuarioNombre = autenticacion.App_Parametros.UsuarioNombre;


				objeto_retorno.Detalles = new List<ConDetalleDocumento>();

				Ctrl_Empresas ctrl_empresa = new Ctrl_Empresas(autenticacion);
				TblEmpresas datos_empresa = ctrl_empresa.Consultar(datos_doc.IntEmpresa);

				if (datos_empresa != null)
				{
					objeto_retorno.Empresa = new Empresa();
					objeto_retorno.Empresa.Id = datos_empresa.IntIdEmpresa;
					objeto_retorno.Empresa.Nit = datos_empresa.StrNit;
					objeto_retorno.Empresa.Dv = datos_empresa.StrDV.Value;
					objeto_retorno.Empresa.Nombre = datos_empresa.StrEmpresa;
					objeto_retorno.Empresa.Telefono = datos_empresa.StrTelefono;
					objeto_retorno.Empresa.Direccion = datos_empresa.StrDireccion;
					objeto_retorno.Empresa.Email = datos_empresa.StrMail;
					objeto_retorno.Empresa.Logo = datos_empresa.Logo;
				}


				if (datos_doc.TblComprobantes != null)
				{
					objeto_retorno.ComprobanteDocumento = new ComprobanteDoc();
					objeto_retorno.ComprobanteDocumento.Id = datos_doc.TblComprobantes.StrIdComprobante;
					objeto_retorno.ComprobanteDocumento.Descripcion = datos_doc.TblComprobantes.StrDescripcion;
				}


				if (datos_doc.TblConDetalleDocumentos != null)
				{
					if (datos_doc.TblConDetalleDocumentos.Count > 0)
					{
						foreach (TblConDetalleDocumentos item in datos_doc.TblConDetalleDocumentos)
						{
							item.ToIEnumarable();

							ConDetalleDocumento detalle_doc = new ConDetalleDocumento();

							detalle_doc.Base = item.IntBase;
							detalle_doc.Credito = item.IntCredito;
							detalle_doc.Debito = item.IntDebito;
							detalle_doc.Detalle = item.StrDetalle;
							detalle_doc.Id = item.IntId;
							detalle_doc.Referencia = item.StrReferencia;
							detalle_doc.CuentaNIIF = item.StrCuentaNIIF;
							detalle_doc.CuentaPCGA = item.StrCuentaPCGA;

							Ctrl_PlanContable ctrl_plan_contable = new Ctrl_PlanContable(autenticacion);

							if (autenticacion.App_Parametros != null)
							{
								//Se llena según el modo contable configurado.
								//0: PCGA - 1:NIIF
								if (autenticacion.App_Parametros.UsuarioModoContable == 0)
								{
									detalle_doc.Cuenta = item.StrCuentaPCGA;

									if (item.TblPlanContablePCGA != null)
										detalle_doc.CuentaDescripcion = item.TblPlanContablePCGA.StrDescripcion;
									else
									{
										PlanContable plan_contable = ctrl_plan_contable.Consultar(item.StrCuentaPCGA, autenticacion.App_Parametros.UsuarioModoContable);
										detalle_doc.CuentaDescripcion = plan_contable.Descripcion;
									}
								}
								if (autenticacion.App_Parametros.UsuarioModoContable == 1)
								{
									detalle_doc.Cuenta = item.StrCuentaNIIF;

									if (item.TblPlanContablePCGA != null)
										detalle_doc.CuentaDescripcion = item.TblPlanContableNIIF.StrDescripcion;
									else
									{
										PlanContable plan_contable = ctrl_plan_contable.Consultar(item.StrCuentaNIIF, autenticacion.App_Parametros.UsuarioModoContable);
										detalle_doc.CuentaDescripcion = plan_contable.Descripcion;
									}
								}
							}


							//detalle_doc.Valor = item.IntValor;

							if (item.TblConActivos != null)
							{
								detalle_doc.ActivoContable = new ActivoContable();
								detalle_doc.ActivoContable.Id = item.TblConActivos.StrIdActivo;
								detalle_doc.ActivoContable.Descripcion = item.TblConActivos.StrDescripcion;
							}


							if (item.TblCCosto != null)
							{
								detalle_doc.CentroCosto = new CentroCosto();
								detalle_doc.CentroCosto.Id = item.TblCCosto.StrIdCCosto;
								detalle_doc.CentroCosto.Descripcion = item.TblCCosto.StrDescripcion;
								detalle_doc.CentroCosto.Estado = item.TblCCosto.IntEstado;
							}

							if (item.TblSubCCosto != null)
							{
								detalle_doc.SubcentroCosto = new SubcentroCosto();
								detalle_doc.SubcentroCosto.Id = item.TblSubCCosto.StrIdSubCCosto;
								detalle_doc.SubcentroCosto.Descripcion = item.TblSubCCosto.StrDescripcion;
								detalle_doc.SubcentroCosto.Estado = item.TblSubCCosto.IntEstado;
							}

							if (item.TblSucursales != null)
							{
								detalle_doc.Sucursal = new Sucursal();
								detalle_doc.Sucursal.Id = item.TblSucursales.StrIdSucursal;
								detalle_doc.Sucursal.Descripcion = item.TblSucursales.StrDescripcion;
								detalle_doc.Sucursal.Estado = item.TblSucursales.IntEstado;
								detalle_doc.Sucursal.Dato1 = item.TblSucursales.IntDato1.Value;
							}

							if (item.TblTerceros != null)
							{
								detalle_doc.Tercero = new Tercero();
								detalle_doc.Tercero.IdentificacionTercero = item.TblTerceros.StrIdTercero;
								detalle_doc.Tercero.TerceroNombre = item.TblTerceros.StrNombre;
							}


							objeto_retorno.Detalles.Add(detalle_doc);

						}
					}
				}


				return objeto_retorno;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

	}
}
