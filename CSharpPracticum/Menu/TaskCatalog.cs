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
                [15] = new Tasks.Level1.Task15_GitBasics(),
                [16] = new Tasks.Level2.Task16_Extensions(),
                [17] = new Tasks.Level2.Task17_StringBenchmark(),
                [18] = new Tasks.Level2.Task18_ParseNumbers(),
                [19] = new Tasks.Level2.Task19_StackAndQueue(),
                [20] = new Tasks.Level2.Task20_Generics(),
                [21] = new Tasks.Level2.Task21_Weekdays(),
                [22] = new Tasks.Level2.Task22_ParamsSum(),
                [23] = new Tasks.Level2.Task23_NullableValues(),
                [24] = new Tasks.Level2.Task24_Animals(),
                [25] = new Tasks.Level2.Task25_Shapes(),
                [26] = new Tasks.Level2.Task26_Discounts(),
                [27] = new Tasks.Level2.Task27_StudentSorting(),
                [28] = new Tasks.Level2.Task28_PointEquality(),
                [29] = new Tasks.Level2.Task29_Notifications(),
                [30] = new Tasks.Level2.Task30_AccountExceptions(),
                [31] = new Tasks.Level2.Task31_FileWriting(),
                [32] = new Tasks.Level2.Task32_ValidatedTemperature(),
                [33] = new Tasks.Level2.Task33_Employees(),
                [34] = new Tasks.Level2.Task34_WordGroups(),
                [35] = new Tasks.Level2.Task35_PullRequest(),
                [36] = new Tasks.Level3.Task36_Duplicates(),
                [37] = new Tasks.Level3.Task37_Fibonacci(),
                [38] = new Tasks.Level3.Task38_ListBenchmark(),
                [39] = new Tasks.Level3.Task39_EvenNumbers(),
                [40] = new Tasks.Level3.Task40_Download(),
                [41] = new Tasks.Level3.Task41_WhenAll(),
                [42] = new Tasks.Level3.Task42_Cancellation(),
                [43] = new Tasks.Level3.Task43_ExceptionOrder(),
                [44] = new Tasks.Level3.Task44_TodoList(),
                [45] = new Tasks.Level3.Task45_LibraryDemo(),
            };
        }
    }
}
