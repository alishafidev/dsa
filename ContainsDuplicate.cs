using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ContainsDuplicate
{
    public class ContainsDuplicate
    {
        static void Main()
        {
            int[] input = { 1, 2, 3, 4, 5, 6, 7, 9, 10 };
            Console.WriteLine(DuplicateCheckBruteForce(input));
            Console.WriteLine(DuplicateCheckHashSet(input));
            Console.WriteLine(DuplicateCheckDict(input));
            Console.WriteLine(DuplicateCheckSorted(input));
        }

        public static bool DuplicateCheckBruteForce(int[] array)
        {
            if (array.Length < 2) return false; // Fewer than 2 items cannot have a duplicate

            for (int i = 0; i < array.Length; i++)
            {
                for (int j = i + 1; j < array.Length; j++)
                {
                    if (array[i] == array[j]) return true;
                }
            }
            return false;
        }

        public static bool DuplicateCheckHashSet(int[] array)
        {
            if (array.Length < 2) return false;

            HashSet<int> seen = new HashSet<int>();
            for (int i = 0; i < array.Length; i++)
            {
                if (seen.Contains(array[i]))
                {
                    return true; // Duplicate found
                }
                seen.Add(array[i]);
            }
            return false; // No dupliactes found
        }

        public static bool DuplicateCheckDict(int[] array)
        {
            if (array.Length < 2) return false;

            Dictionary<int, bool> map = new Dictionary<int, bool>();
            for (int i = 0; i < array.Length; i++)
            {
                if (map.ContainsKey(array[i]))
                {
                    return true;
                }
                map[array[i]] = false;
            }
            return false;
        }

        // Array shuold be sorted for this
        public static bool DuplicateCheckSorted(int[] array)
        {
            if (array.Length < 2) return false; // Fewer than 2 items cannot have a duplicate

            for (int i = 0; i < array.Length - 1; i++)
            {
                if (array[i] == array[i + 1]) return true;
            }
            return false;
        }

    }
}