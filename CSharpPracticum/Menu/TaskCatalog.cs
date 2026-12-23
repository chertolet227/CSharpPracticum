using System;
using System.Collections.Generic;
using System.Text;
using CSharpPracticum.Common;

namespace CSharpPracticum.Menu
{
    public static class TaskCatalog
    {
        public static Dictionary<int, ITask> Create()
        {
            return new Dictionary<int, ITask>
            {
                [1] = new Tasks.Level1.Task01_HelloWorld(),
                [2] = new Tasks.Level1.Task02_Primitives(),
                [3] = new Tasks.Level1.Task03_Calculator(),
                [4] = new Tasks.Level1.Task04_EvenOdd(),
                [5] = new Tasks.Level1.Task05_MultiplicationTable(),
                [6] = new Tasks.Level1.Task06_DigitSum(),
                [7] = new Tasks.Level1.Task07_ReverseString(),
                [8] = new Tasks.Level1.Task08_FizzBuzz(),
                [9] = new Tasks.Level1.Task09_ArrayStats(),
                [10] = new Tasks.Level1.Task10_Sorting(),
                [11] = new Tasks.Level1.Task11_MatrixDiagonal(),
                [12] = new Tasks.Level1.Task12_Palindrome(),
                [13] = new Tasks.Level1.Task13_WordCounter(),
                [14] = new Tasks.Level1.Task14_Age(),
                [15] = new Tasks.Level1.Task15_GitBasics()
            };
        }
    }
}
