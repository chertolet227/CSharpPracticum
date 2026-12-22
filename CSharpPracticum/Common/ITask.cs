using System;
using System.Collections.Generic;
using System.Text;

namespace CSharpPracticum.Common
{
    public interface ITask
    {
        string Title { get; }
        string Description { get; }
        string[] Requirements { get; }
        string Hint { get; }
        string Expected { get; }
        void Run();


    }
}
