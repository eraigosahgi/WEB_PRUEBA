using HGICtrlUtilidades;
using HGICtrlUtilidades.Recursos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.Validation;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.ControllerSql
{
	/// <summary>
	/// Repositorio.Insertar
	/// </summary>
	/// <typeparam name="T"></typeparam>
	public abstract partial class BaseObject<T> : IBaseObject<T> where T : class
	{
		/// <summary>
		/// Inserta un registro en la base de datos
		/// </summary>
		[DataObjectMethod(DataObjectMethodType.Insert)]
		public virtual T Add(T entity)
		{
			try
			{
				this.context.Configuration.LazyLoadingEnabled = false;

				if (entity == null)
					throw new ArgumentException($"El parámetro 'entity' no puede ser nulo. Tipo: {typeof(T)}");

				try
				{   // En el insertar y editar se agrega validación para asignar Guid al campo IdSeguridad
					if (((dynamic)entity).IdSeguridad == Guid.Empty)
						((dynamic)entity).IdSeguridad = Guid.NewGuid();
				}
				catch (Exception) { }

				this.Validate(entity, Accion.creacion);
				this.OnAdding(entity);

				this.context.Set<T>().Add(entity);

				this.context.SaveChanges();
				this.OnAdded(entity);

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
				Utilitario.Almacenar("Repositorio.Insertar/Add: " + exec.Message, "8902", "TRAZABILIDAD");
				Cl_RegistroLog.EscribirLog(exec, MensajeCategoria.Auditoria, MensajeTipo.Error, MensajeAccion.creacion);
				throw new ApplicationException("Error inesperado al agregar la entidad.", exec);
			}
		}

		/// <summary>
		/// evento despues de editar el objeto
		/// </summary>
		public virtual void OnEdited(T entity)
		{
		}

		/// <summary>
		/// evento antes de editar el objeto
		/// </summary>
		public virtual void OnEditing(T entity)
		{

		}

		/// <summary>
		/// evento antes de agregar el objeto
		/// </summary>
		public virtual void OnAdding(T entity)
		{
		}

		/// <summary>
		/// evento despues de agregar el objeto
		/// </summary>
		public virtual void OnAdded(T entity)
		{
		}

	}
}
