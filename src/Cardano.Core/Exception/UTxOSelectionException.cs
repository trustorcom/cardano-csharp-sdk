using System;

namespace Cardano.Core
{
    public class UTxOSelectionException : CardanoException
    {
        public UTxOSelectionException() : base() { }
        public UTxOSelectionException(string message) : base(message) { }
        public UTxOSelectionException(string message, Exception innerException)
            : base(message, innerException) { }
    }
}