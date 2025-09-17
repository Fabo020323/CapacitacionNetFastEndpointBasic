namespace Suntravel.Utils.Extensions
{
    public static class StringValidationExtensions
    {
        public static bool IsValidString(this string? value)
        {
            return !string.IsNullOrWhiteSpace(value) && 
                   !string.Equals(value, "string", StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsValidEnumValue<T>(this T? enumValue) where T : struct, Enum
        {
            return enumValue.HasValue;
        }

        public static bool  ShouldUpdateEnum<T>(this T? enumValue) where T : struct, Enum
        {
            // Solo actualizar si tiene un valor válido (no es null y no es un valor por defecto inválido)
            return enumValue.HasValue;
        }
    }
}
