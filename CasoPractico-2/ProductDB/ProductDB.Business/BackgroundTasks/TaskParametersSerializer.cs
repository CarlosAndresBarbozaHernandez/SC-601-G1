using ProductDB.Models;
using System;
using System.Web.Script.Serialization;

namespace ProductDB.Business.BackgroundTasks
{
    /// <summary>
    /// Convierte los parámetros del producto a texto JSON y viceversa.
    /// El JSON se guarda en la columna dbo.Tasks.Description (nvarchar 1000),
    /// así cada tarea almacena TODOS los valores necesarios para crear el producto.
    /// </summary>
    public static class TaskParametersSerializer
    {
        public const int MaxLength = 1000;   // tamaño de la columna Description

        public static string Serialize(ProductTaskParameters parameters)
        {
            return new JavaScriptSerializer().Serialize(parameters);
        }

        public static ProductTaskParameters Deserialize(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
                throw new InvalidOperationException("La tarea no tiene parámetros guardados.");

            return new JavaScriptSerializer().Deserialize<ProductTaskParameters>(json);
        }

        /// <summary>Intenta leer los parámetros; devuelve null si el texto no es de una Background Task.</summary>
        public static ProductTaskParameters TryDeserialize(string json)
        {
            if (string.IsNullOrWhiteSpace(json) || !json.TrimStart().StartsWith("{"))
                return null;

            try
            {
                return Deserialize(json);
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
