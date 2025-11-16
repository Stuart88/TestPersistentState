using Microsoft.AspNetCore.Components;

namespace TestPersistentState.Client.Services
{
    public class MyService : IMyService
    {
        [PersistentState(AllowUpdates = true, RestoreBehavior = RestoreBehavior.Default)]
        public List<int> MyNumbers_True_Default { get; set; }

        [PersistentState(AllowUpdates = true, RestoreBehavior = RestoreBehavior.SkipInitialValue)]
        public List<int> MyNumbers_True_SkipInitialValue { get; set; }

        [PersistentState(AllowUpdates = true, RestoreBehavior = RestoreBehavior.SkipLastSnapshot)]
        public List<int> MyNumbers_True_SkipLastSnapshot { get; set; }

        // AllowUpdates = false
        [PersistentState(AllowUpdates = false, RestoreBehavior = RestoreBehavior.Default)]
        public List<int> MyNumbers_False_Default { get; set; }

        [PersistentState(AllowUpdates = false, RestoreBehavior = RestoreBehavior.SkipInitialValue)]
        public List<int> MyNumbers_False_SkipInitialValue { get; set; }

        [PersistentState(AllowUpdates = false, RestoreBehavior = RestoreBehavior.SkipLastSnapshot)]
        public List<int> MyNumbers_False_SkipLastSnapshot { get; set; }
    }
}
