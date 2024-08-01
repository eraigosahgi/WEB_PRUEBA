using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static HGIDataMigraciones.Migracion;

namespace HGIDataMigraciones
{
	public class Version20243100
	{
		/// <summary>
		/// Script versión 2024.3
		/// Código Versión: 20243100
		/// </summary>
		/// <returns></returns>
		public static string GetScript_20243100(ObjAutenticacion auth)
		{
			string sql = @"
				/**************************************** VERSIÓN 2024.3 ****************************************/

				/********** CASO 753615 - Nuevos Campos **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntReteIcaDetalle' AND TABLE_NAME = 'TblEmpresas')
				BEGIN
					ALTER TABLE TblEmpresas
					ADD IntReteIcaDetalle smallint NOT NULL Default(0);
				END

				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntVrRIca' AND TABLE_NAME = 'TblDetalleDocumentosGastos')
				BEGIN
					ALTER TABLE TblDetalleDocumentosGastos
					ADD IntVrRIca numeric(17, 5) NOT NULL Default(0);
				END



				/********** CASO 759156 - Nuevos Campos **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'StrTerceroAuxDef' AND TABLE_NAME = 'TblTransacciones')
				BEGIN
					ALTER TABLE TblTransacciones
					ADD StrTerceroAuxDef varchar(50) NOT NULL Default('0');
				END



				/********** CASO 758509 - Nuevos Campos **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntListaPrecio' AND TABLE_NAME = 'TblReferenciasTercero')
				BEGIN
					ALTER TABLE TblReferenciasTercero
					ADD IntListaPrecio int NOT NULL Default(1);
				END



				/********** CASO 762496 - Nuevos Campos **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntImpuestoSaludable' AND TABLE_NAME = 'TblTerceros')
				BEGIN
					ALTER TABLE TblTerceros
					ADD IntImpuestoSaludable smallint NOT NULL Default(0);
				END



				/********** Nuevos Campo **********/
				ALTER TABLE TblCorreosEnviados
				ALTER COLUMN StrAsunto varchar(200);



				/********** CASO 769574 Nuevo Campo **********/
				ALTER TABLE TblMovimientosCaja
				ALTER COLUMN StrIdUsuarioA varchar(50);

				ALTER TABLE TblMovimientosCaja
				ALTER COLUMN StrIdUsuarioC varchar(50);


				/*Se Inahiblitan todos los trigger de la tabla*/
				ALTER TABLE Tblopciones DISABLE TRIGGER ALL;

				/********** CASO 767951 Actualización Permiso **********/
				UPDATE Tblopciones
				SET Descripcion = 'Consulta Producto'
				Where IdOpcion = '10214' or IdOpcion = '40216'


				/********** CASO 774409 Actualización Permiso **********/
				UPDATE Tblopciones
				SET Descripcion = 'Liquidación de Costos'
				Where IdOpcion = '10215'

				"
				+ GestionPermisos.PermisosHappgiAdministrativo(auth)
				+ GestionPermisos.PermisosHappgiContable(auth)
				+ GestionPermisos.PermisosHappgiNomina(auth)
				+ GestionPermisos.PermisosHappgiPos(auth)
				+ GestionPermisos.PermisosHappgiCRM(auth)
				+ GestionPermisos.PermisosHappgiWMS(auth)

			+ @"/*Se Inahiblitan todos los trigger de la tabla*/
				ALTER TABLE TblOpciones ENABLE TRIGGER ALL; ";

			return sql;
		}

		/// <summary>
		/// Script versión 2024.3 Rev1
		/// Código Versión: 20243101
		/// </summary>
		/// <returns></returns>
		public static string GetScript_20243101(ObjAutenticacion auth)
		{
			string sql = @"
				/**************************************** VERSIÓN 2024.3 Rev1 ****************************************/

				ALTER TABLE TblOpcXPerfil DISABLE TRIGGER ALL
				DELETE FROM TblOpcXPerfil WHERE Aplicacion = 28
				ALTER TABLE TblOpcXPerfil ENABLE TRIGGER ALL

				ALTER TABLE TblOpcXUsuario DISABLE TRIGGER ALL
				DELETE FROM TblOpcXUsuario WHERE Aplicacion = 28
				ALTER TABLE TblOpcXUsuario ENABLE TRIGGER ALL

				ALTER TABLE TblOpciones DISABLE TRIGGER ALL
				DELETE FROM TblOpciones WHERE Aplicacion = 28
				ALTER TABLE TblOpciones ENABLE TRIGGER ALL

				/*Se Inahiblitan todos los trigger de la tabla*/
				ALTER TABLE Tblopciones DISABLE TRIGGER ALL;"

				+ GestionPermisos.PermisosHappgiWMS(auth)

			+ @"/*Se Inahiblitan todos los trigger de la tabla*/
				ALTER TABLE TblOpciones ENABLE TRIGGER ALL; ";

			return sql;
		}

	}
}
