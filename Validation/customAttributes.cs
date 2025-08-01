using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FTS.Validation
{
    [AttributeUsage(AttributeTargets.Property)]
    public class PropertyType : Attribute
    {
        public string Type { get; }
        public PropertyType(string type)
        {
            Type = type;
        }

    }
    [AttributeUsage(AttributeTargets.Property)]
    public class ValidationRuleAttribute : Attribute
    {
        public string Constraints { get; }
        public ValidationRuleAttribute(string constraints)
        {
            Constraints = constraints;
        }
    }
}
