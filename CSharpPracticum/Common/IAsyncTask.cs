using System;
using System.Collections.Generic;
using System.Text;

namespace CSharpPracticum.Common;

/// <summary>Дополнительная возможность для заданий 40–42.</summary>
public interface IAsyncTask : ITask
{
    /// <summary>Позволяет меню дождаться конца работы через await.</summary>
    Task RunAsync();
}
