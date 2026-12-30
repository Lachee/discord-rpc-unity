using System.IO;

namespace Lachee.IO.Exceptions
{
    public class NamedPipeWriteException : IOException
    {
        public int ErrorCode { get; private set; }
        internal NamedPipeWriteException(int err) : base("An exception occured while writing to the pipe. Error Code: " + err)
        {
            ErrorCode = err;
        }
    }
}
