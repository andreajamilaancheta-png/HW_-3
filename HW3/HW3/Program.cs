using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HW3
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a string: ");
            string input = Console.ReadLine();

            var words = input.Split(new[]{ ' ', ','});

            foreach(var word in words)
            {
                var charFrequency = GetCharFrequency(word);

                   foreach(var pair in charFrequency)
                   {
                        Console.Write($"{pair.Key}={pair.Value}, ");
                   }

                Console.WriteLine();
            }

            Console.ReadKey();
        }

        static Dictionary<char, int> GetCharFrequency(string word)
        {
            var char_Frequency = new Dictionary<char, int>();

            foreach(char c in word)
            {
                if (c == ',') continue;

                if (char_Frequency.ContainsKey(c))
                {
                    char_Frequency[c]++;
                }
                else
                {
                    char_Frequency[c] = 1;
                }
            }
            return char_Frequency;
        }
    }
}
