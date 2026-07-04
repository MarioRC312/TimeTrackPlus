using System;

namespace TimeTrackPlus.Comun
{
    /// <summary>
    /// Excepción "esperada" de negocio (credenciales incorrectas, datos
    /// inválidos, etc.). La capa de Presentación puede mostrar
    /// ex.Message directamente al usuario sin miedo a filtrar detalles
    /// técnicos, a diferencia de una excepción no controlada.
    /// </summary>
    public class AppException : Exception
    {
        public AppException(string message) : base(message) { }
        public AppException(string message, Exception inner) : base(message, inner) { }
    }
}
