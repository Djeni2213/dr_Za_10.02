using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zad_masiv_nums
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter an array whit 10 numbers in it:");
            int[] nums = Console.ReadLine().Split(' ').Select(int.Parse).ToArray();

            Console.WriteLine();

            if (nums.Length != 10)
            {
                Console.WriteLine("The array doesn't have 10 numbers!!!");
            }
            else
            {
                Console.WriteLine("Here is the array sorted by assending:");
                for (int i = 0; i < nums.Length - 1; i++)
                {
                    int min = i;
                    for (int j = i + 1; j < nums.Length; j++)
                    {
                        if (nums[j] < nums[min])
                        {
                            min = j;
                        }
                    }
                    int swap = nums[i];
                    nums[i] = nums[min];
                    nums[min] = swap;
                }
                Console.WriteLine(string.Join(" ", nums));

                Console.WriteLine();

                Console.WriteLine("Now here is it sorted by desending:"); //!!!fix this sorting
                for (int i = 0; i < nums.Length - 1; i++)
                {
                    int max = i;
                    for (int j = i + 1; j < nums.Length; j++)
                    {
                        if (nums[j] > nums[max])
                        {
                            max = j;
                        }
                    }
                    int swap = nums[i];
                    nums[i] = nums[max];
                    nums[max] = swap;
                }
                Console.WriteLine(string.Join(" ", nums));
            }
        }
    }
}
