using AlarmApp.Models;
using AlarmApp.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AlarmApp.ViewModels;

public partial class AddAlarmViewModel : ObservableObject
{
    private readonly AlarmService _alarmService;

    [ObservableProperty] private string title = string.Empty;
    [ObservableProperty] private string description = string.Empty;
    [ObservableProperty] private TimeSpan timeSpan = DateTime.Now.TimeOfDay;


    public AddAlarmViewModel(AlarmService alarmService)
    {
        _alarmService = alarmService;
    }



    [RelayCommand]
    private async Task SaveAlarm()
    {
        var selectedTime = TimeOnly.FromTimeSpan(TimeSpan);
        var newAlarm = new Alarm
        {
            Title = Title,
            Description = Description,
            Time = selectedTime,
            IsEnabled = true,
            IsRepeating = false
        };

        await _alarmService.SaveAlarmAsync(newAlarm);

        // Переход на главную + обновление списка
        await Shell.Current.GoToAsync("//mainpage");

        // Найти MainViewModel и обновить список (через сервис локатор или DI)
        var mainVM = Shell.Current.CurrentPage.BindingContext as MainViewModel;
        if (mainVM != null)
            await mainVM.LoadAlarmsCommand.ExecuteAsync(null);
    }

}
