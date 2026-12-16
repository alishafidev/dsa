using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TwoSum
{
    public class TwoSum
    {
        static void Main()
        {
            int[] input = { 2, 7, 11, 15 };
            int target = 9;
            Console.WriteLine(Fmt(TwoSumHashMap(input, target)));
            Console.WriteLine(Fmt(TwoSumBruteForce(input, target)));
            Console.WriteLine(Fmt(TwoSumSorted(input, target)));
        }

        // Unsorted input: one pass with a dictionary value -> index.
        public static int[] TwoSumHashMap(int[] nums, int target)
        {
            var map = new Dictionary<int, int>(); // value we have already passed -> its index

            for (int i = 0; i < nums.Length; i++)
            {
                int complement = target - nums[i];
                if (map.ContainsKey(complement))
                {
                    return new int[] { map[complement], i };
                }
                map[nums[i]] = i;
            }
            // Return an empty array if no solution is found
            return new int[] { };
        }

        // Brute Force
        public static int[] TwoSumBruteForce(int[] nums, int target)
        {
            for (int i = 0; i < nums.Length; i++)
            {
                for (int j = i + 1; j < nums.Length; j++)
                {
                    if (nums[i] + nums[j] == target)
                    {
                        return new int[] { i, j };
                    }
                }
            }

            return new int[] { };
        }

        // Sorted input (0-indexed answer, like the function above): two pointers, O(1) extra space.
        static int[] TwoSumSorted(int[] nums, int target)
        {
            int lo = 0, hi = nums.Length - 1;
            while (lo < hi)
            {
                int s = nums[lo] + nums[hi];
                if (s == target) return new[] { lo, hi };
                if (s < target) lo++; // need a bigger sum
                else hi--;            // need a smaller sum
            }
            return new int[] { };
        }

        static string Fmt(int[] a) => "[" + string.Join(", ", a) + "]";
    }
}