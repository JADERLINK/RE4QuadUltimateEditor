using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Linq;

namespace AProperty.GeneratePreProp.common
{
    internal class FakeFieldInfo(string newName, Type newType, Dictionary<Type, Attribute> customAttributes = null) : FieldInfo
    {
        public override FieldAttributes Attributes => 0;

        public override RuntimeFieldHandle FieldHandle => new RuntimeFieldHandle();

        public override Type FieldType => newType ?? typeof(object);

        public override Type DeclaringType => newType ?? typeof(object);

        public override Type ReflectedType => newType ?? typeof(object);

        public override string Name => newName;

        public override object[] GetCustomAttributes(bool inherit)
        {
            return customAttributes?.Values?.ToArray() ?? Array.Empty<Attribute>();
        }

        public override object[] GetCustomAttributes(Type attributeType, bool inherit)
        {
            return (customAttributes != null && customAttributes.TryGetValue(attributeType, out Attribute value)) ? [value] : Array.Empty<Attribute>();
        }

        public override object GetValue(object obj)
        {
            return obj;
        }

        public override bool IsDefined(Type attributeType, bool inherit)
        {
            return customAttributes != null && customAttributes.ContainsKey(attributeType);
        }

        public override void SetValue(object obj, object value, BindingFlags invokeAttr, Binder binder, CultureInfo culture)
        {
        }
    }
}
