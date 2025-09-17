using Suntravel.Data.Models;

namespace Suntravel.Utils.Translate
{
    public static class TranslationHandler
    {
        public static ServiceTranslate? GetTranslation(this Service service, string lang, string fallback = "es")
        {
            // Primero busca en el idioma solicitado
            var translation = service.ServiceTranslates
                .FirstOrDefault(t => t.Language.Code == lang);

            // Si no existe, intenta con el fallback
            if (translation == null && fallback != lang)
            {
                translation = service.ServiceTranslates
                    .FirstOrDefault(t => t.Language.Code == fallback);
            }

            return translation;
        }
    }
}
