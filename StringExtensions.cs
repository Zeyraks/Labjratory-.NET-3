using System;

namespace Core
{
    public static class StringExtensions
    {
        public static string ToCurrencyString(this double value)
        {
            return $"{value} грн";
        }
    }
}