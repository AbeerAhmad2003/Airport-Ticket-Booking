using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace FTS.Validation
{
    public static class ValidationMetadataProvider
    {
        public static Dictionary<string, Dictionary<string, string>> GetValidationMetadata<T>()
        {
            var result = new Dictionary<string, Dictionary<string, string>>();

            var properties = typeof(T).GetProperties();

            foreach (var prop in properties)
            {
                var metadata = new Dictionary<string, string>();

                var typeAttr = prop.GetCustomAttribute<PropertyType>();
                if (typeAttr != null)
                {
                    metadata["Type"] = typeAttr.Type;
                }

                var ruleAttr = prop.GetCustomAttribute<ValidationRuleAttribute>();
                if (ruleAttr != null)
                {
                    metadata["Constraint"] = ruleAttr.Constraints;
                }

                if (metadata.Any())
                {
                    result[prop.Name] = metadata;
                }
            }

            return result;
        }
    }

}
