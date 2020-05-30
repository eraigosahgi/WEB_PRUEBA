using DevExpress.XtraReports.Native;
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
		private void ColumnasConDocumento(ref DataSet ds, ref DataColumn principal, string nombre_obj)
		{
			try
			{
				DataTable DtPrincipal = new DataTable(nombre_obj);
				DtPrincipal.TableName = nombre_obj;
				foreach (PropertyInfo info in typeof(ConDocumentos).GetProperties())
				{

					List<string> lista_excepciones = new List<string>()
					{
						"Detalles", "Tercero", "Sucursal", "CentroCosto", "ActivoContable", "PlanContable", "Empresa"
					};

					if (!lista_excepciones.Contains(info.Name))
					{
						DtPrincipal.Columns.Add(info.Name.ToString());
					}
				}


				//Agrega la tabla principal al dataset
				ds.Tables.Add(DtPrincipal);
				principal = ds.Tables[nombre_obj].Columns["Comprobante"];
				DataMember = nombre_obj;

				//Agrega la relación con ConDetalleDocumento
				DataTable DatosDetalle = new DataTable("ConDetalleDocumento");
				DatosDetalle.TableName = "ConDetalleDocumento";
				foreach (PropertyInfo info in typeof(ConDetalleDocumento).GetProperties())
				{
					DatosDetalle.Columns.Add(info.Name.ToString());
				}

				ds.Tables.Add(DatosDetalle);

				DataColumn detalles = ds.Tables["ConDetalleDocumento"].Columns["Id"];
				DataRelation relation_detalles = new DataRelation("ConDetalleDocumento", principal, detalles);
				relation_detalles.Nested = true;
				ds.Tables["ConDetalleDocumento"].ParentRelations.Add(relation_detalles);


				//Agrega la relación con Tercero
				DataTable DatosTercero = new DataTable("Tercero");
				DatosTercero.TableName = "Tercero";
				foreach (PropertyInfo info in typeof(Tercero).GetProperties())
				{
					DatosTercero.Columns.Add(info.Name.ToString());
				}

				ds.Tables.Add(DatosTercero);

				DataColumn tercero = ds.Tables["Tercero"].Columns["IdentificacionTercero"];
				DataRelation relation_tercero = new DataRelation("Tercero", principal, tercero);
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
				DataRelation relation_sucursal = new DataRelation("Sucursal", principal, sucursal);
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
				DataRelation relation_centro_costo = new DataRelation("CentroCosto", principal, centroCosto);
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
				DataRelation relation_activo_contable = new DataRelation("ActivoContable", principal, activoContable);
				relation_activo_contable.Nested = true;
				ds.Tables["ActivoContable"].ParentRelations.Add(relation_activo_contable);


				//Agrega la relación con PlanContable
				DataTable DatosPlanContable = new DataTable("PlanContable");
				DatosPlanContable.TableName = "PlanContable";
				foreach (PropertyInfo info in typeof(PlanContable).GetProperties())
				{
					DatosPlanContable.Columns.Add(info.Name.ToString());
				}

				ds.Tables.Add(DatosPlanContable);

				DataColumn planContable = ds.Tables["PlanContable"].Columns["IdCuenta"];
				DataRelation relation_plan_contable = new DataRelation("PlanContable", principal, planContable);
				relation_plan_contable.Nested = true;
				ds.Tables["PlanContable"].ParentRelations.Add(relation_plan_contable);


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
			}
			catch (Exception excepcion)
			{
				throw excepcion;
			}
		}
	}
}
