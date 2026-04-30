using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VideoHosting.Application.Common.Exceptions
{
    // Базовое исключение NotFoundException (можно определить в Application.Common)
    public class NotFoundException : Exception
    {
        public NotFoundException(string name, object key) : base($"Entity \"{name}\" ({key}) not found.") { }
    }
}
