using System;

namespace Cardano.Core
{
    public class InputUTxODepletedException : UTxOSelectionException
    {
        public InputUTxODepletedException() : base() { }
        public InputUTxODepletedException(string message) : base(message) { }
        public InputUTxODepletedException(string message, Exception innerException)
            : base(message, innerException) { }
    }
}