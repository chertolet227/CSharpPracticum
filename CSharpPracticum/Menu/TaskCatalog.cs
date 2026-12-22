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
            };
        }
    }
}
