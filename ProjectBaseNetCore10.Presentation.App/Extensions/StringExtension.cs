using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace ProjectBaseNetCore10.Presentation.App.Extensions
{
    public static class StringExtension
    {
        public static string AddPhoneMask(this string str)
        {
            return str?.Length switch
            {
                10 => str.Insert(0, "(").Insert(3, ") ").Insert(9, "-"),
                11 => str.Insert(0, "(").Insert(3, ") ").Insert(10, "-"),
                _ => str,
            };
        }

        public static string AddDocumentMask(this string str)
        {
            return str?.Length switch
            {
                11 => str.Insert(3, ".").Insert(7, ".").Insert(11, "-"),
                14 => str.Insert(2, ".").Insert(6, ".").Insert(10, "/").Insert(15, "-"),
                _ => str,
            };
        }

        public static string AddZipCodeMask(this string str)
        {
            return str?.Length switch
            {
                8 => str.Insert(5, "-"),
                _ => str,
            };
        }

        public static string RemoveMask(this string str)
        {
            return str.RemoveSpecialCharacters().Replace(" ", null);
        }

        public static string RemoveSpecialCharacters(this string str)
        {
            /** Change accented characters to unaccented characters **/
            string[] withAccent = new string[] { "ç", "Ç", "á", "é", "í", "ó", "ú", "ý", "Á", "É", "Í", "Ó", "Ú", "Ý", "à", "è", "ì", "ò", "ù", "À", "È", "Ì", "Ò", "Ù", "ã", "õ", "ñ", "ä", "ë", "ï", "ö", "ü", "ÿ", "Ä", "Ë", "Ï", "Ö", "Ü", "Ã", "Õ", "Ñ", "â", "ê", "î", "ô", "û", "Â", "Ê", "Î", "Ô", "Û" };
            string[] withoutAccent = new string[] { "c", "C", "a", "e", "i", "o", "u", "y", "A", "E", "I", "O", "U", "Y", "a", "e", "i", "o", "u", "A", "E", "I", "O", "U", "a", "o", "n", "a", "e", "i", "o", "u", "y", "A", "E", "I", "O", "U", "A", "O", "N", "a", "e", "i", "o", "u", "A", "E", "I", "O", "U" };

            for (int i = 0; i < withAccent.Length; i++)
            {
                str = str.Replace(withAccent[i], withoutAccent[i]);
            }

            /** Replace special characters in the string with "" **/
            string[] specialCharacters = { "¹", "²", "³", "£", "¢", "¬", "º", "¨", "\"", "'", ".", ",", "-", ":", "(", ")", "ª", "|", "\\\\", "°", "_", "@", "#", "!", "$", "%", "&", "*", ";", "/", "<", ">", "?", "[", "]", "{", "}", "=", "+", "§", "´", "`", "^", "~" };

            for (int i = 0; i < specialCharacters.Length; i++)
            {
                str = str.Replace(specialCharacters[i], "");
            }

            /** Replace special characters in the string with " " **/
            str = Regex.Replace(str, @"[^\w\.@-]", " ", RegexOptions.None, TimeSpan.FromSeconds(1.5));

            return str.Trim();
        }

        public static decimal ConvertToDecimal(this string str, string symbolCurrency = "R$", string cutureInfo = "pt-BR")
        {
            if (string.IsNullOrWhiteSpace(str))
            {
                return 0;
            }
            else
            {
                str = str.Replace(symbolCurrency, "").Trim();
                return Convert.ToDecimal(str, new CultureInfo(cutureInfo));
            }
        }
    }
}
