namespace Donors777.API.Constants
{
    // Códigos HTTP en int para mandarlos directo al ResponseDto y en las excepciones
    // sin estar haciendo cast del enum de .NET cada vez
    public class HttpStatusCode
    {
        // aqui estaria bien
        public const int OK = 200;
        public const int CREATED = 201;
        public const int ACCEPTED = 202;
        public const int NO_CONTENT = 204;

        // aqui estariamos mal
        public const int BAD_REQUEST = 400;
        public const int UNAUTHORIZED = 401;
        public const int FORBIDDEN = 403;
        public const int NOT_FOUND = 404;
        public const int CONFLICT = 409;
        public const int UNPROCESSABLE_ENTITY = 422;

        // aqui peor
        public const int INTERNAL_SERVER_ERROR = 500;
    }
}