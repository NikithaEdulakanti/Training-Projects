using System;

namespace HospitalBedManagement.Services
{
    public class BedOccupiedException : Exception
    {
        public BedOccupiedException() { }
        public BedOccupiedException(string message) : base(message) { }
        public BedOccupiedException(string message, Exception inner) : base(message, inner) { }
    }
}
