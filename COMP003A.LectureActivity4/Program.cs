using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Reflection;
using System.Reflection.PortableExecutable;
using System.Runtime.CompilerServices;

namespace COMP003A.LectureActivity4;

internal class Program
{
    static void Main(string[] args)
    {
        int taskNumber = 1;
        //loop going up
        while (taskNumber <= 5)
        {
            Console.WriteLine($"task {taskNumber} completed");
            taskNumber++;

        }

        int attempt = 1;
        do
        {
            Console.WriteLine($"attempt {attempt}");
            attempt++;
        }
        while (attempt <= 3);

        for (int i = 1; i <= 4; i++)
        {
            Console.WriteLine($"Step {i}");
        }

        int number = 0;

        while (number <= 6)
            {
                number++;

                if (number == 4)
                {
                    continue;
                }

                Console.WriteLine(number);

            if (number == 5)
            {
                break;
            }

        }
    }
        /*
        The loop that was easiest for me to understand was the do-while loop.
        The loop that requires the most careful tracing are continue loops.
        Comments help me understand my loops because they explain why the loop exists.
*/
    }