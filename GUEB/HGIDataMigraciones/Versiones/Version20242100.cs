using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static HGIDataMigraciones.Migracion;

namespace HGIDataMigraciones
{
	public class Version20242100
	{
		/// <summary>
		/// Script versión 2024.1
		/// Código Versión: 20241100
		/// </summary>
		/// <returns></returns>
		public static string GetScript_20242100(ObjAutenticacion auth)
		{

			byte seguridad_campos = 0;
			try
			{
				DataTable dt_empresa = GestionPermisos.ObtenerEmpresaUsuario(auth);
				seguridad_campos = System.Convert.ToByte(dt_empresa.Rows[0]["IntSeguridadEnCampos"]);
			}
			catch (Exception) { seguridad_campos = 0; }


			string sql = @"
				/********** CASO 749795 - Nuevos Campos **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntValidaPrecioMaximo' AND TABLE_NAME = 'TblTransacciones')
				BEGIN
					ALTER TABLE TblTransacciones
					ADD IntValidaPrecioMaximo smallint NOT NULL Default(0);
				END

				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntListaPreciosMaximo' AND TABLE_NAME = 'TblTransacciones')
				BEGIN
					ALTER TABLE TblTransacciones
					ADD IntListaPreciosMaximo smallint NOT NULL Default(0);
				END


				/********** CASO 749956 - Nuevos Campos **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'StrNombreMesa' AND TABLE_NAME = 'TblParametrosMesas')
				BEGIN
					ALTER TABLE TblParametrosMesas
					ADD StrNombreMesa Varchar(50) NULL;
				END

				/*Se Inahiblitan todos los trigger de la tabla*/
				ALTER TABLE TblParametrosMesas DISABLE TRIGGER ALL;

				UPDATE TblParametrosMesas
				SET StrNombreMesa = StrMesa
				WHERE StrNombreMesa IS NULL;

				/*Se habilitan todos los trigger de la tabla*/
				ALTER TABLE TblParametrosMesas ENABLE TRIGGER ALL;


				/********** CASO 743298 - Nuevo Campo **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'TblCptoCambioMonedaCred' AND TABLE_NAME = 'TblEmpresas')
				BEGIN
					ALTER TABLE TblEmpresas
					ADD TblCptoCambioMonedaCred Varchar(50) NOT NULL Default('0');
				END


				/********** CASO 758808 Cambios Medios Magneticos **********/

				/*Se habilitan todos los trigger de la tabla*/
				ALTER TABLE TblMMConceptos DISABLE TRIGGER ALL;

				/*Se habilitan todos los trigger de la tabla*/
				ALTER TABLE TblMMConceptosFormato DISABLE TRIGGER ALL;

				/* ACTUALIZACIÓN DESCRIPCIÓN CONCEPTOS MEDIOS MAGNETICOS */
				UPDATE TblMMConceptos SET StrDescripcion = '5006 - Intereses y rendimientos financieros causados' WHERE  StrIdConcepto = '5006';
				UPDATE TblMMConceptos SET StrDescripcion = '5015 - El pago o abono en cuenta realizado a cada uno de los cooperados, del valor del fondo para revalorizacion de aportes' WHERE  StrIdConcepto = '5015';
				UPDATE TblMMConceptos SET StrDescripcion = '5059 - El pago o abono en cuenta realizado a cada uno de los cooperados, del valor del fondo de protección de aportes creado con el remanente' WHERE  StrIdConcepto = '5059';
				UPDATE TblMMConceptos SET StrDescripcion = '5060 - Redención de inversiones en lo que corresponde al reembolso del capital por titulos de capitalizacion' WHERE  StrIdConcepto = '5060';
				UPDATE TblMMConceptos SET StrDescripcion = '5061 - Utilidades Pagadas o Abonadas en cuenta, diferente al Fideicometente' WHERE  StrIdConcepto = '5061';
				UPDATE TblMMConceptos SET StrDescripcion = '5063 - Intereses y rendimientos financieros pagados' WHERE  StrIdConcepto = '5063';
				UPDATE TblMMConceptos SET StrDescripcion = '5066 - El valor de impuesto al consumo solicitado como deducción' WHERE  StrIdConcepto = '5066';
				UPDATE TblMMConceptos SET StrDescripcion = '5073 - Desembolsos por depósitos judiciales se debe de identificar al beneficiario' WHERE  StrIdConcepto = '5073';
				UPDATE TblMMConceptos SET StrDescripcion = '5074 - Desembolsos por reintegros de depósitos judiciales, se debe de identificar al beneficiario' WHERE  StrIdConcepto = '5074';
				UPDATE TblMMConceptos SET StrDescripcion = '4001 - Ingresos brutos de actividades ordinarias' WHERE  StrIdConcepto = '4001';
				UPDATE TblMMConceptos SET StrDescripcion = '4002 - Otros ingresos brutos' WHERE  StrIdConcepto = '4002';
				UPDATE TblMMConceptos SET StrDescripcion = '4017 - Ingresos por recuperaciones de costos y deducciones que constituyen renta líquida. Arts.195 a 198 E.T. Las transacciones donde no se identifique un tercero informado se deben reportar con el NIT del informante' WHERE  StrIdConcepto = '4017';

				/* INSERCIÓN CONCEPTOS MEDIOS MAGNETICOS */
				INSERT INTO TblMMConceptos (StrIdConcepto,StrDescripcion) VALUES('5088', '5088 - Costo o gasto por diferencia en cambio. Se debe de informar el Nit del informante');
				INSERT INTO TblMMConceptos (StrIdConcepto,StrDescripcion) VALUES('4018', '4018 - Ingreso por diferencia en cambio con el NIT del informante');
				INSERT INTO TblMMConceptos (StrIdConcepto,StrDescripcion) VALUES('8406', '8406 - Deduccion por deterriro de cartera o dificil cobro');
				INSERT INTO TblMMConceptos (StrIdConcepto,StrDescripcion) VALUES('8416', '8416 - Deduccion por concepto de regalias pagadas a la nacion u otros entes territoriales por la explotacion de hidrocarburos');
				INSERT INTO TblMMConceptos (StrIdConcepto,StrDescripcion) VALUES('8417', '8417 - Deduccion por concepto de regalias pagadas a la nacion u otros entes territoriales por la explotacion de gas');
				INSERT INTO TblMMConceptos (StrIdConcepto,StrDescripcion) VALUES('8418', '8418 - Deduccion por concepto de regalias pagadas a la nacion u otros entes territoriales por la explotacion de carbon');
				INSERT INTO TblMMConceptos (StrIdConcepto,StrDescripcion) VALUES('8419', '8419 - Deduccion por concepto de regalias pagadas a la nacion u otros entes territoriales por la explotacion de otros minerales y piedras preciosas');
				INSERT INTO TblMMConceptos (StrIdConcepto,StrDescripcion) VALUES('8419', '8419 - Deduccion por concepto de regalias pagadas a la nacion u otros entes territoriales por la explotacion de sal y materiales');
				INSERT INTO TblMMConceptos (StrIdConcepto,StrDescripcion) VALUES('8420', '8420 - Deduccion por perdida de enajenacion de activos');
				INSERT INTO TblMMConceptos (StrIdConcepto,StrDescripcion) VALUES('8421', '8421 - Deduccion por perdida de enajenacion de plusvalia');

				/* INSERCIÓN CONCEPTOS FORMATOS MEDIOS MAGNETICOS */
				INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato) VALUES('5088', '101');
				INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato) VALUES('4018', '107');
				INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato) VALUES('8406', '1011');
				INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato) VALUES('8416', '1011');
				INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato) VALUES('8417', '1011');
				INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato) VALUES('8418', '1011');
				INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato) VALUES('8419', '1011');
				INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato) VALUES('8419', '1011');
				INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato) VALUES('8420', '1011');
				INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato) VALUES('8421', '1011');

				/*Se habilitan todos los trigger de la tabla*/
				ALTER TABLE TblMMConceptos ENABLE TRIGGER ALL;

				/*Se habilitan todos los trigger de la tabla*/
				ALTER TABLE TblMMConceptosFormato ENABLE TRIGGER ALL;
			";

			if (seguridad_campos == 1)
			{
				sql += @"/********** CASO 752572 Nuevos Permisos **********/
						/*Se Inahiblitan todos los trigger de la tabla*/
						ALTER TABLE TblOpciones DISABLE TRIGGER ALL"

						+ GestionPermisos.GestionPermisoBD(1, "1011505", "Ultima Entrada", "Ultima Entrada", "Ultima Entrada", 1, "Ultima Entrada", "10115", 2, 0)
						+ ProcesosGenerales.PermisosXPerfil(1, "1011505") + ProcesosGenerales.PermisosXUsuario(1, "1011505")

						+ GestionPermisos.GestionPermisoBD(4, "4011506", "Ultima Entrada", "Ultima Entrada", "Ultima Entrada", 1, "Ultima Entrada", "40115", 2, 0)
						+ ProcesosGenerales.PermisosXPerfil(4, "4011506") + ProcesosGenerales.PermisosXUsuario(4, "4011506")

						+ @"/*Se habilitan todos los trigger de la tabla*/
							ALTER TABLE TblOpciones ENABLE TRIGGER ALL";
			}

			return sql;
		}
	}
}
