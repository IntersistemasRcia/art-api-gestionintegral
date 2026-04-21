using System.Collections;
using System.Reflection;

namespace core.Helpers;

public static class StringHelpers
{
    public static void TrimAllStrings<T>(this T obj)
    {
        if (obj == null)
        {
            return;
        }

        try
        {
            // Handle collections (e.g., List<T>, arrays)
            if (obj is IEnumerable enumerable && !(obj is string)) // Exclude string itself from being treated as a collection of chars
            {
                foreach (var item in enumerable)
                {
                    item.TrimAllStrings(); // Recursively trim items in the collection
                }
                return;
            }

            // Handle individual objects
            BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy;
            foreach (PropertyInfo property in obj.GetType().GetProperties(flags))
            {
                if (property.PropertyType == typeof(string))
                {
                    string currentValue = (string)property.GetValue(obj);
                    if (currentValue != null)
                    {
                        property.SetValue(obj, currentValue.Trim());
                    }
                }
                else if (property.PropertyType.IsClass && property.PropertyType != typeof(string)) // Recursively trim properties of complex types
                {
                    object propertyValue = property.GetValue(obj);
                    propertyValue.TrimAllStrings();
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"{ex.ToString()}-{ex.StackTrace}");
            throw;
        }
        
    }
}
