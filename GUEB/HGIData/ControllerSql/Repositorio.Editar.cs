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
	/// Repositorio.Editar
	/// </summary>
	/// <typeparam name="T"></typeparam>
	public abstract partial class BaseObject<T> : IBaseObject<T> where T : class
	{

		/// <summary>
		/// edita un objeto
		/// </summary>
		[DataObjectMethod(DataObjectMethodType.Update)]
		public virtual T Edit(T entity)
		{
			try
			{
				if (entity == null)
					throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "entity", typeof(T)));

				Type t = typeof(T);
				PropertyInfo[] keys = t.GetPropertiesInfo(this.context.FindPrimaryKey<T>());

				object[] values = keys.Select(p_ => p_.GetValue(entity, null)).ToArray();

				T attachedEntity = this.context.Set<T>().Find(values);
				if (attachedEntity != null)
				{

					try
					{
						// En el insertar y editar se agrega validación para asignar Guid al campo IdSeguridad
						if (((dynamic)entity).IdSeguridad == Guid.Empty)
							((dynamic)entity).IdSeguridad = Guid.NewGuid();
					}
					catch (Exception) { }



					this.Validate(entity, Accion.actualizacion);
					this.OnEditing(entity, attachedEntity);

					var attachedEntry = this.context.Entry(attachedEntity);
					attachedEntry.CurrentValues.SetValues(entity);

					this.context.SaveChanges();
					this.OnEdited(entity, attachedEntity);
				}
				else
					throw new InvalidOperationException(string.Format(RecursoMensajes.EntityEditNoExistingError, t.Name));

				return entity;
			}
			catch (DbEntityValidationException e)
			{
				var errorMessages = e.EntityValidationErrors
					.SelectMany(eve => eve.ValidationErrors)
					.Select(ve => $"- Campo: {ve.PropertyName}, Error: {ve.ErrorMessage}")
					.ToList();

				var message = string.Join(Environment.NewLine, errorMessages);
				Utilitario.Almacenar("DbEntityValidationException: " + e.Message + message, "8902", "TRAZABILIDAD");
				Cl_RegistroLog.EscribirLog(new Exception(message), MensajeCategoria.Auditoria, MensajeTipo.Error, MensajeAccion.creacion);
				throw new ApplicationException(message);
			}
			catch (DbUpdateConcurrencyException exec)
			{
				Utilitario.Almacenar("DbUpdateConcurrencyException: " + exec.Message, "8902", "TRAZABILIDAD");
				throw new ApplicationException("Se produjo un error de concurrencia al intentar guardar la entidad.", exec);
			}
			catch (Exception exec)
			{
				Utilitario.Almacenar("Repositorio.Editar/Edit: " + exec.Message, "8902", "TRAZABILIDAD");
				Cl_RegistroLog.EscribirLog(exec, MensajeCategoria.Auditoria, MensajeTipo.Error, MensajeAccion.creacion);
				throw new ApplicationException("Error inesperado al agregar la entidad.", exec);
			}
		}

		/// <summary>s
		/// evento antes de editar el objeto
		/// </summary>
		public virtual void OnEditing(T entity, T attachedEntity)
		{
		}

		/// <summary>
		/// evento despues de editar el objeto
		/// </summary>
		public virtual void OnEdited(T entity, T attachedEntity)
		{
		}
	}
}
