using System;

namespace Com.Wipro.Court.Util
{
    public class JudgeNotAvailableException : Exception
    {
        public override string ToString()
        {
            return "JUDGE NOT AVAILABLE";
        }
    }
}
