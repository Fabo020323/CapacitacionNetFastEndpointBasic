using Suntravel.Data;
using Suntravel.Data.Models;

namespace Suntravel.Utils.Extensions;

public static class Extensions
{
    public static decimal GetAmountForSpecifiedRequest(this RequestBase requestBase, SuntravelDbContext dbContext)
    {
        return dbContext
            .Payments
            .Where(p => requestBase.Id == p.RequestId)
            .Select(p => p.Amount)
            .FirstOrDefault();
    }
    
    private static string GetGenericTypeName(this Type type)
    {
        string typeName;

        if (type.IsGenericType)
        {
            var genericTypes = string.Join(",", type.GetGenericArguments().Select(t => t.Name).ToArray());
            typeName = $"{type.Name.Remove(type.Name.IndexOf('`'))}<{genericTypes}>";
        }
        else
        {
            typeName = type.Name;
        }

        return typeName;
    }

    public static string GetGenericTypeName(this object @object)
    {
        return @object.GetType().GetGenericTypeName();
    }
}