using DevExpress.XtraReports.Native;
using HGIData.ControllerSql;
using HGIData.Modelo;
using HGIData.Objetos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlFormatos
{
	public partial class SerializeReport : IDataSerializer
	{
		private void ColumnasConDocumento(ref DataSet ds, ref DataColumn principal, string nombre_obj, TblFormatosNet datos_formato, ConDocumentos datos = null)
		{

			//datos = new ConDocumentos();
			//datos.CodigoEmpresa = 1;
			//datos.Comprobante = "11111";
			//datos.Documento = 1112;
			//datos.UsuarioNombre = "ana";

			try
			{
				DataTable DtPrincipal = new DataTable(nombre_obj);
				DtPrincipal.TableName = nombre_obj;

				List<string> lista_excepciones = new List<string>()
					{
						"Detalles", "Tercero", "Sucursal", "CentroCosto", "ActivoContable", "PlanContable", "Empresa", "ComprobanteDocumento"
					};


				foreach (PropertyInfo info in typeof(ConDocumentos).GetProperties())
				{
					if (!lista_excepciones.Contains(info.Name))
					{
						DtPrincipal.Columns.Add(info.Name.ToString());
					}
				}

				//DataRow row = DtPrincipal.NewRow();
				//row["CodigoEmpresa"] = datos.CodigoEmpresa;
				//row["Comprobante"] = datos.Comprobante;
				//row["Documento"] = datos.Documento;
				//row["UsuarioNombre"] = datos.UsuarioNombre;

				//DtPrincipal.Rows.Add(row);
				
				//Agrega la tabla principal al dataset
				ds.Tables.Add(DtPrincipal);
				principal = ds.Tables[nombre_obj].Columns["Comprobante"];
				DataMember = nombre_obj;

				//Agrega la relación con Empresa
				DataTable DatosEmpresa = new DataTable("Empresa");
				DatosEmpresa.TableName = "Empresa";
				foreach (PropertyInfo info in typeof(Empresa).GetProperties())
				{
					DatosEmpresa.Columns.Add(info.Name.ToString());
				}

				ds.Tables.Add(DatosEmpresa);

				DataColumn empresa = ds.Tables["Empresa"].Columns["Id"];
				DataRelation relation_empresa = new DataRelation("Empresa", principal, empresa);
				relation_empresa.Nested = true;
				ds.Tables["Empresa"].ParentRelations.Add(relation_empresa);

				/*
				Empresa data_empresa = new Empresa();
				data_empresa.Id = 1;
				data_empresa.Nit = "1152708377";
				data_empresa.Nombre = "Ana T";
				DatosEmpresa.Rows.Add(data_empresa);
				*/

				//Agrega la relación con ComprobanteDocumento
				DataTable DatosComprobante = new DataTable("ComprobanteDocumento");
				DatosComprobante.TableName = "ComprobanteDocumento";
				foreach (PropertyInfo info in typeof(ComprobanteDoc).GetProperties())
				{
					DatosComprobante.Columns.Add(info.Name.ToString());
				}

				ds.Tables.Add(DatosComprobante);

				DataColumn comprobante = ds.Tables["ComprobanteDocumento"].Columns["Id"];
				DataRelation relation_comprobante = new DataRelation("ComprobanteDocumento", principal, comprobante);
				relation_comprobante.Nested = true;
				ds.Tables["ComprobanteDocumento"].ParentRelations.Add(relation_comprobante);


				//Agrega la relación con ConDetalleDocumento
				DataTable DatosDetalle = new DataTable("Detalles");
				DatosDetalle.TableName = "Detalles";
				foreach (PropertyInfo info in typeof(ConDetalleDocumento).GetProperties())
				{
					if (!lista_excepciones.Contains(info.Name))
						DatosDetalle.Columns.Add(info.Name.ToString());
				}

				ds.Tables.Add(DatosDetalle);

				DataColumn detalles = ds.Tables["Detalles"].Columns["Id"];
				DataRelation relation_detalles = new DataRelation("Detalles", principal, detalles);
				relation_detalles.Nested = true;
				ds.Tables["Detalles"].ParentRelations.Add(relation_detalles);


				//Agrega la relación con Tercero
				DataTable DatosTercero = new DataTable("Tercero");
				DatosTercero.TableName = "Tercero";
				foreach (PropertyInfo info in typeof(Tercero).GetProperties())
				{
					DatosTercero.Columns.Add(info.Name.ToString());
				}

				ds.Tables.Add(DatosTercero);

				DataColumn tercero = ds.Tables["Tercero"].Columns["IdentificacionTercero"];
				DataRelation relation_tercero = new DataRelation("Tercero", detalles, tercero);
				relation_tercero.Nested = true;
				ds.Tables["Tercero"].ParentRelations.Add(relation_tercero);


				//Agrega la relación con Sucursal
				DataTable DatosSucursal = new DataTable("Sucursal");
				DatosSucursal.TableName = "Sucursal";
				foreach (PropertyInfo info in typeof(Sucursal).GetProperties())
				{
					DatosSucursal.Columns.Add(info.Name.ToString());
				}

				ds.Tables.Add(DatosSucursal);

				DataColumn sucursal = ds.Tables["Sucursal"].Columns["Id"];
				DataRelation relation_sucursal = new DataRelation("Sucursal", detalles, sucursal);
				relation_sucursal.Nested = true;
				ds.Tables["Sucursal"].ParentRelations.Add(relation_sucursal);


				//Agrega la relación con CentroCosto
				DataTable DatosCentroCosto = new DataTable("CentroCosto");
				DatosCentroCosto.TableName = "CentroCosto";
				foreach (PropertyInfo info in typeof(CentroCosto).GetProperties())
				{
					DatosCentroCosto.Columns.Add(info.Name.ToString());
				}

				ds.Tables.Add(DatosCentroCosto);

				DataColumn centroCosto = ds.Tables["CentroCosto"].Columns["Id"];
				DataRelation relation_centro_costo = new DataRelation("CentroCosto", detalles, centroCosto);
				relation_centro_costo.Nested = true;
				ds.Tables["CentroCosto"].ParentRelations.Add(relation_centro_costo);


				//Agrega la relación con ActivoContable
				DataTable DatosActivoContable = new DataTable("ActivoContable");
				DatosActivoContable.TableName = "ActivoContable";
				foreach (PropertyInfo info in typeof(ActivoContable).GetProperties())
				{
					DatosActivoContable.Columns.Add(info.Name.ToString());
				}

				ds.Tables.Add(DatosActivoContable);

				DataColumn activoContable = ds.Tables["ActivoContable"].Columns["Id"];
				DataRelation relation_activo_contable = new DataRelation("ActivoContable", detalles, activoContable);
				relation_activo_contable.Nested = true;
				ds.Tables["ActivoContable"].ParentRelations.Add(relation_activo_contable);
			}
			catch (Exception excepcion)
			{
				throw excepcion;
			}
		}
	}
}
