using CommunityToolkit.Mvvm.Input;
using ExtendedNewsApp_Vijai_Rohit.Models;

namespace ExtendedNewsApp_Vijai_Rohit.PageModels
{
    public interface IProjectTaskPageModel
    {
        IAsyncRelayCommand<ProjectTask> NavigateToTaskCommand { get; }
        bool IsBusy { get; }
    }
}