using System;

namespace Cardano.Core
{
    public class SerializeException : CardanoException
    {
        public SerializeException() : base() { }
        public SerializeException(string message) : base(message) { }
        public SerializeException(string message, Exception innerException)
            : base(message, innerException) { }
    }
}