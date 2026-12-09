using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace PersonMotion
{
    public static class Extensions
    {
        public static bool Contains(this UIElementCollection col, string Uid)
        {
            for (int i = 0; i < col.Count; i++)
                if (col[i].Uid == Uid)
                    return true;

            return false;
        }

        public static bool ContainsAll(this UIElementCollection col, params string[] Uids)
        {
            foreach (string Uid in Uids)
                if (!col.Contains(Uid))
                    return false;
            
            return true;
        }

        public static void Remove(this UIElementCollection col, string Uid)
        {
            for (int i = 0; i < col.Count; i++)
                if (col[i].Uid == Uid)
                    col.RemoveAt(i);
        }

        public static double Truncate(this double num, int precision)
        {
            return Math.Round(num, precision);
        }
    }
}
