using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIDataMigraciones
{
	public class ProcesosGenerales
	{

		public static string PermisoPerfilAdmin(int codigo_aplicacion, string codigo_permiso)
		{
			try
			{
				string script = @"
					/********** ASIGNA UN PERMISO AL PERFIL 01 (ADMINISTRADOR) **********/
					/*Valida la existencia del perfil 01 - Administrador*/
					IF  exists (Select * from TblPerfiles where IdPerfil = '01')
					BEGIN
						/*Valida la existencia del permiso en el perfil 01*/
						IF  not exists (Select * from TblOpcXPerfil where Opcion = '" + codigo_permiso + @"' and Perfil = '01')
						BEGIN
							/*Se Inahiblitan todos los trigger de la tabla*/
							ALTER TABLE TblOpcXPerfil DISABLE TRIGGER ALL;

							/*PERMISOS POR PERFIL*/
							INSERT INTO TblOpcXPerfil (Aplicacion,Opcion,Perfil,Activado,Editar,Ingresar,Eliminar,Anular,Imprimir,Gestion,Servicios,IdSeguridad)
							VALUES (" + codigo_aplicacion + @",'" + codigo_permiso + @"','01',1,1,1,1,1,1,1,0,NEWID())
						
							/*Se habilitan todos los trigger de la tabla*/
							ALTER TABLE TblOpcXPerfil ENABLE TRIGGER ALL;	
						END									
					END
				";
				return Environment.NewLine + script + Environment.NewLine;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		public static string PermisosXPerfil(int codigo_aplicacion, string codigo_permiso)
		{
			try
			{
				string script = @"	
					/********** ASIGNA UN PERMISO ESPECÍFICO A TODOS LOS PERFILES **********/				
					IF  exists (Select * from TblOpciones where IdOpcion = '" + codigo_permiso + @"')
					BEGIN
						/*Se Inahiblitan todos los trigger de la tabla*/
						ALTER TABLE TblOpcXPerfil DISABLE TRIGGER ALL;

						INSERT INTO TblOpcXPerfil ( Aplicacion,Opcion, Perfil)
						SELECT TblOpciones.Aplicacion, TblOpciones.IdOpcion as Opcion, TblPerfiles.IdPerfil as Perfil
						FROM TblOpciones, TblPerfiles
						WHERE TblOpciones.IdOpcion = '" + codigo_permiso + @"' AND TblOpciones.Aplicacion =" + codigo_aplicacion + @"
						AND (CAST(TblOpciones.Aplicacion as nvarchar) + '-' + CAST(TblOpciones.IdOpcion as nvarchar) + '-' + TblPerfiles.IdPerfil)
						NOT IN(Select CAST(TblOpcXPerfil.Aplicacion as nvarchar) + '-'+ CAST(Opcion as nvarchar)  + '-' + Perfil From TblOpcXPerfil)

						/*Se habilitan todos los trigger de la tabla*/
						ALTER TABLE TblOpcXPerfil ENABLE TRIGGER ALL;
					END
				";

				return Environment.NewLine + script + Environment.NewLine;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		public static string PermisosXUsuario(int codigo_aplicacion, string codigo_permiso)
		{
			try
			{
				string script = @"
					/********** ASIGNA UN PERMISO ESPECÍFICO A TODOS LOS USUARIOS **********/					
					IF  exists (Select * from TblOpciones where IdOpcion = '" + codigo_permiso + @"')
					BEGIN
						/*Se Inahiblitan todos los trigger de la tabla*/
						ALTER TABLE TblOpcXUsuario DISABLE TRIGGER ALL;

						INSERT INTO TblOpcXUsuario ( Aplicacion,Opcion, Usuario)
						SELECT TblOpciones.Aplicacion, TblOpciones.IdOpcion as Opcion, TblUsuarios.StrIdUsuario as Usuario
						FROM TblOpciones, TblUsuarios
						WHERE TblOpciones.IdOpcion = '" + codigo_permiso + @"' AND TblOpciones.Aplicacion = " + codigo_aplicacion + @"
						AND (CAST(TblOpciones.Aplicacion as nvarchar) + '-' + CAST(TblOpciones.IdOpcion as nvarchar) + '-' + TblUsuarios.StrIdUsuario)
						NOT IN(Select CAST(TblOpcXUsuario.Aplicacion as nvarchar) + '-'+ CAST(Opcion as nvarchar)  + '-' + Usuario From TblOpcXUsuario)

						/*Se habilitan todos los trigger de la tabla*/
						ALTER TABLE TblOpcXUsuario ENABLE TRIGGER ALL;
					END
				";

				return Environment.NewLine + script + Environment.NewLine;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

	}
}
