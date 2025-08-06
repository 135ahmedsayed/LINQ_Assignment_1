namespace LINQ_Assignment_01;
internal static class HelperClass
{
    public static void print<T>(this IEnumerable<T> Collection)
    {
        if (Collection == null)
        {
            Console.WriteLine("Collection is empty or null.");
            return;
        }
        foreach (var item in Collection)
        {
            Console.WriteLine(item);
        }
    }
 }
