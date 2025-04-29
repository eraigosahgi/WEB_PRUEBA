using HGICtrlUtilidades;
using HGICtrlUtilidades.Recursos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.Validation;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.ControllerSql
{
	/// <summary>
	/// Repositorio.Eliminar
	/// </summary>
	/// <typeparam name="T"></typeparam>
	public abstract partial class BaseObject<T> : IBaseObject<T> where T : class
	{

		/// <summary>
		/// elimina un objeto
		/// </summary>
		[DataObjectMethod(DataObjectMethodType.Delete)]
		public virtual void Delete(T entity)
		{
			try
			{
				if (entity == null)
					throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "entity", typeof(T)));

				Type t = typeof(T);
				PropertyInfo[] p = t.GetPropertiesInfo(this.context.FindPrimaryKey<T>());

				object[] values = p.Select(p_ => p_.GetValue(entity, null)).ToArray();

				T attachedEntity = this.context.Set<T>().Find(values);
				if (attachedEntity != null)
				{
					this.Validate(attachedEntity, Accion.eliminacion);
					this.OnDeleting(entity, attachedEntity);

					this.context.Set<T>().Remove(attachedEntity);
					this.context.SaveChanges();
					this.OnDeleted(entity);
				}
				else
					throw new InvalidOperationException(string.Format(RecursoMensajes.DeleteNoExistingEntityError, t.Name));
			}
			catch (DbEntityValidationException e)
			{
				string Mensaje = "";
				foreach (var eve in e.EntityValidationErrors)
				{
					foreach (var ve in eve.ValidationErrors)
					{
						Mensaje += string.Format("- El campo: {0}, Tiene el siguiente error: {1}", ve.PropertyName, ve.ErrorMessage);
					}
				}
				throw new Exception(Mensaje);
			}
            catch (DbUpdateConcurrencyException exec)
            {
                Utilitario.Almacenar("DbUpdateConcurrencyException: " + exec.Message, "8902", "TRAZABILIDAD");
                throw new ApplicationException(exec.Message, exec.InnerException);
            }
            catch (Exception exec)
			{
                Utilitario.Almacenar("Repositorio.Eliminar/Add: " + exec.Message, "8902", "TRAZABILIDAD");
                Cl_RegistroLog.EscribirLog(exec, MensajeCategoria.Auditoria, MensajeTipo.Error, MensajeAccion.creacion);

                if (exec.InnerException != null)
                {
                    string innerMessage = exec.InnerException.InnerException.Message;

                    var match = System.Text.RegularExpressions.Regex.Match(
                        innerMessage,
                        @"table \""dbo\.(?<Table>[^\""]+)\""",
                        System.Text.RegularExpressions.RegexOptions.IgnoreCase
                    );

                    if (match.Success)
                    {
                        string table = match.Groups["Table"].Value;

                        string detalle = $"No se puede eliminar el registro porque existe una relación con la tabla '{table}'.";
                        throw new ApplicationException(detalle, exec.InnerException);
                    }
                    else
                    {
                        if (exec.InnerException.InnerException.Message.Contains("The DELETE statement conflicted with the REFERENCE") || exec.InnerException.InnerException.Message.Contains("Instrucción DELETE en conflicto con la restricción REFERENCE"))
                        {
                            throw new ApplicationException("No se puede eliminar el registro porque ya se encuentra asociado.");
                        }
                    }
                }

				throw new ApplicationException(exec.Message, exec.InnerException);
			}
		}

		/// <summary>
		/// elimina un grupo de elemento
		/// </summary>
		/// <param name="entities"></param>
		[DataObjectMethod(DataObjectMethodType.Delete)]
		public virtual void Delete(IQueryable<T> entities)
		{
			try
			{
				if (entities == null)
					throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "entities", typeof(T)));

				foreach (T entity in entities.ToList())
					this.context.Set<T>().Remove(entity);

				this.context.SaveChanges();
			}
			catch (Exception exec)
			{
				throw new ApplicationException(exec.Message, exec.InnerException);
			}
		}

		/// <summary>
		/// elimina los objetos de una tabla
		/// </summary>
		[DataObjectMethod(DataObjectMethodType.Delete)]
		public virtual void DeleteAll(string table_name)
		{
			try
			{
				this.context.Database.ExecuteSqlCommand(string.Format("TRUNCATE TABLE {0}", table_name));
			}
			catch (Exception exec)
			{
				throw new ApplicationException(exec.Message, exec.InnerException);
			}
		}

		/// <summary>
		/// evento antes de agregar el objeto
		/// </summary>
		public virtual void OnDeleting(T entity, T attachedEntity)
		{
		}

		/// <summary>
		/// evento despues de agregar el objeto
		/// </summary>
		public virtual void OnDeleted(T entity)
		{
		}

	}
}
