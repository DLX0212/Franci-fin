namespace GestionDocentePOO
{
    // MODELO DE RESPUESTA PARA MANEJO DE ERRORES Y DATOS
    public class OperationResult
    {
        public string Message { get; set; }
        public bool Success { get; set; }
        public dynamic Data { get; set; }

        public OperationResult(bool success, string message, dynamic data = null)
        {
            Success = success;
            Message = message;
            Data = data;
        }
    }
}