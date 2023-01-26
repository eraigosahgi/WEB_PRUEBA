using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

using System.Data.Entity.Infrastructure;
using System.ComponentModel.DataAnnotations;
using HGICtrlUtilidades.Recursos;
using HGICtrlUtilidades;

namespace HGIDataMigraciones.Modelo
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
            catch (DbUpdateException exception)
            {

                foreach (var entry in exception.Entries)
                {
                    var errorres = String.Format("Error at: Type {0}", entry.Entity.GetType().Name);

                    if ((exception.InnerException is System.Data.Entity.Core.UpdateException) &&
                        (exception.InnerException.InnerException is System.Data.SqlClient.SqlException))
                    {
                        var updateException = (System.Data.Entity.Core.UpdateException)exception.InnerException;

                        var sqlException = (System.Data.SqlClient.SqlException)exception.InnerException.InnerException;
                        var result = new List<ValidationResult>();

                        for (int i = 0; i < sqlException.Errors.Count; i++)
                        {
                            errorres += String.Format("Error code: {0} ", sqlException.Errors[i].Number);
                            errorres += String.Format("Source: {0} ", sqlException.Errors[i].Source);
                            errorres += String.Format("Message: {0} ", sqlException.Errors[i].Message);
                            errorres += String.Format("State: {0} ", sqlException.Errors[i].State);
                            errorres += String.Format("Procedure: {0} ", sqlException.Errors[i].Procedure);

                            //retornar mensaje de error, se deben ir agregando todas las posibles causas de error, para no mostrarle al usuario el error de EF
                            if (sqlException.Errors[i].Message.Contains("The DELETE statement conflicted with the REFERENCE constraint"))
                            {
                                throw new Exception("No se puede eliminar el registro actual ya que tiene relación con otros registros del sistema");
                            }
                            else
                            {
                                throw new Exception(sqlException.Errors[i].Message);
                            }
                        }
                    }
                }
            }
            catch (Exception exec)
			{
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
