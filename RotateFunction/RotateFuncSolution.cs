using System;
using System.Collections.Generic;
using System.Text;

namespace RotateFunction
{
    internal class RotateFuncSolution
    {
        public int MaxRotateFunction(int[] nums)
        {
            int rSum = nums.Sum();
            //find the first
            int c = 0;
            int sum = 0;
            for (int i = 0; i < nums.Length; i++)
            {
                sum += c * nums[i];
                c++;
            }
            int n = nums.Length;
            int max = sum;

            int startP = nums.Length - 1;

            for (int i = 0; i < nums.Length; i++) {
                int res = sum + rSum - n * nums[startP];
                sum = res;
                startP--;
                max = Math.Max(max, sum);

            }

            return max;
        }

        public bool CanMakeArithmeticProgression(int[] arr)
        {

            Array.Sort(arr);
            int diff = Math.Abs(arr[1] - arr[0]);
            for (int i = 2; i < arr.Length; i++)
            {
                if (Math.Abs(arr[i] - arr[i - 1]) != diff)
                {
                    return false;
                }
            }
            return true;    
        }

        public int RotatedDigits(int n)
        {
            HashSet<int> invalidNums = new HashSet<int>() { 3, 4, 7 };
            HashSet<int> validNums = new HashSet<int>() { 2, 5, 6, 9 };
            int count = 0;

            for (int i = 1; i <= n; i++) {

                if (i.ToString().Any(c => invalidNums.Contains(c - '0')))
                {
                    continue;
                }
                if (i.ToString().Any(c => validNums.Contains(c - '0')))
                {
                    count++;
                }
            }
            return count;
        }

    }
}
