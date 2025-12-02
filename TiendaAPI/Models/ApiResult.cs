namespace TiendaAPI.Models
{
    public class ApiResult <T>
    {
        public bool Success { get; set; }      // ¿Fue exitoso? True/False
        public string Message { get; set; }    // Mensaje (ej: "Categoria creada", "Error al buscar")
        public T Data { get; set; }            // Los datos reales (El objeto o la lista)

        // Constructor vacío
        public ApiResult() { }

        // Un atajo para respuestas exitosas rápidas
        public static ApiResult<T> Exito(T data, string message = "Operación exitosa")
        {
            return new ApiResult<T>
            {
                Success = true,
                Data = data,
                Message = message
            };
        }

        // Un atajo para respuestas de error
        public static ApiResult<T> Fallo(string message)
        {
            return new ApiResult<T>
            {
                Success = false,
                Message = message,
                Data = default // Null
            };
        }
    }
}
