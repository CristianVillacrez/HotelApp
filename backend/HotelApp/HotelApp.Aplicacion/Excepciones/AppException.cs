
using System.Net;

namespace HotelApp.Aplicacion.Excepciones
{
    public class AppException : Exception
    {
        public HttpStatusCode StatusCode;

        public AppException(string message) : base(message)
        {
            StatusCode = HttpStatusCode.Conflict;
        }

        public AppException(HttpStatusCode statusCode, string message) : base(message)
        {
            this.StatusCode = statusCode;
        }
    }
}
