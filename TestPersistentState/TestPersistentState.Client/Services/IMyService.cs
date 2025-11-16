using Microsoft.AspNetCore.Components;

namespace TestPersistentState.Client.Services
{
    public interface IMyService
    {
        List<int> MyNumbers_True_Default { get; set; }
        List<int> MyNumbers_True_SkipInitialValue { get; set; }
        List<int> MyNumbers_True_SkipLastSnapshot { get; set; }
        List<int> MyNumbers_False_Default { get; set; }
        List<int> MyNumbers_False_SkipInitialValue { get; set; }
        List<int> MyNumbers_False_SkipLastSnapshot { get; set; }
    }
}
