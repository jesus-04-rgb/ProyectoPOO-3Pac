namespace Donors777.API.Constants
{
    public static class ResponseMessageConstant
    {
        // Aquí tenemos los mensajes generales de CRUD
        public const string CREATED = "El registro ha sido creado correctamente";
        public const string FOUND = "El registro ha sido encontrado correctamente";
        public const string NOT_FOUND = "El registro no ha sido encontrado";
        public const string UPDATED = "El registro ha sido editado correctamente";
        public const string DELETED = "El registro ha sido eliminado correctamente";
        public const string RECORDS_FOUND = "Se han encontrado registros";
        public const string RECORDS_NOT_FOUND = "No se encontraron registros";

        // Validaciones y errores generales
        public const string BAD_REQUEST = "Los datos enviados no son válidos";
        public const string INTERNAL_SERVER_ERROR = "Ocurrió un error interno en el servidor";

        // Mensajes respecto a los centros de donacion
        public const string CENTRO_FOUND = "Centro de donación encontrado correctamente";
        public const string CENTRO_NOT_FOUND = "Centro de donación no encontrado";
        public const string CENTROS_NOT_FOUND = "No se encontraron centros de donación";

        // Mensajes respecto a los donadores
        public const string DONADOR_FOUND = "Donador encontrado correctamente";
        public const string DONADOR_NOT_FOUND = "Donador no encontrado";
        public const string DONADORES_NOT_FOUND = "No se encontraron donadores";
        public const string DONADOR_ALREADY_EXISTS = "Ya existe un donador registrado con esa identidad";
        public const string DONADOR_NOT_AVAILABLE = "El donador no está disponible para donar";
        public const string DONADOR_INVALID_AGE = "El donador debe tener entre 18 y 65 años";
        public const string DONADOR_HAS_SOLICITUDES = "No se puede eliminar el donador porque tiene solicitudes de sangre asignadas";

        // Mensajes respecto a las solicitudes de sangre
        public const string DONADOR_ASSIGNED = "El donador ha sido asignado a la solicitud correctamente";
        public const string DONADOR_ALREADY_ASSIGNED = "La solicitud ya tiene un donador asignado";
        public const string BLOOD_TYPE_INCOMPATIBLE = "El tipo de sangre del donador no es compatible con la solicitud";
        public const string SOLICITUD_FOUND = "Solicitud de sangre encontrada correctamente";
        public const string SOLICITUD_NOT_FOUND = "Solicitud de sangre no encontrada";
        public const string SOLICITUDES_NOT_FOUND = "No se encontraron solicitudes de sangre";
        public const string SOLICITUD_CLOSED = "La solicitud ya fue completada o cancelada";
    }
}
