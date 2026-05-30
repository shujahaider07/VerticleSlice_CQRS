using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.DTO
{
    [AttributeUsage(AttributeTargets.Class)]
    public class CacheAttribute : Attribute
    {
        public int ExpirationMinutes { get; set; } = 5;
    }
}
