using System;
using System.Reflection;

namespace Storage
{
    interface IValueForCleaner
    {
        string key { get; }
    }

    public static class ValuesCleaner
    {
        public static void ClearAll(object valueContainer)
        {
            Type removableType = typeof(IValueForCleaner);

            foreach (FieldInfo field in valueContainer
               .GetType()
               .GetFields(BindingFlags.Public | BindingFlags.Instance))
            {
                if (removableType.IsAssignableFrom(field.FieldType))
                {
                    var value = (IValueForCleaner)field.GetValue(valueContainer);
                    Driver.Remove(value.key);
                }
            }
        }
    }
}
