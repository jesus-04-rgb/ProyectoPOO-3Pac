namespace Donors777.API.Dtos.Common
{
    // Estructura para devolver todas las respuestas de la API
    public class ResponseDto<T>
    {
        public int StatusCode { get; set; }
        public bool Status { get; set; }
        public string? Message { get; set; }
        public T? Data { get; set; }
    }
}