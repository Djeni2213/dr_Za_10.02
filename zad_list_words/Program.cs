using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zad_list_words
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a list of words:");
            List<string> words = Console.ReadLine().Split(' ').ToList();

            Console.WriteLine("Here is the list sorted by each words length:");

            for (int i = 0; i < words.Count - 1; i++)
            {
                int min = i;
                for (int j = i + 1; j < words.Count; j++)
                {
                    if (words[j].Length < words[min].Length)
                    {
                        min = j;
                    }
                }

                string swap = words[i];
                words[i] = words[min];
                words[min] = swap;
            }

            Console.WriteLine(string.Join(" ", words));

        }
    }
}
