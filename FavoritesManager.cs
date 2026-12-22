using System;
using System.Collections.Generic;

namespace CurrencyConverter
{
    internal class FavoritesManager
    {
        // إنشاء قائمة ثابتة ومشتركة لتخزين أزواج العملات المفضلة بين جميع شاشات التطبيق،
        // بحيث يمكن إضافة العملات من شاشة التحويل وعرضها وإدارتها من شاشة المفضلة.
        public static List<Tuple<string, string>> Favorites =
            new List<Tuple<string, string>>();
    }
}