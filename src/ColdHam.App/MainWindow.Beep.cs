using System.Globalization;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using ColdHam.Core;
using KeyEventArgs = System.Windows.Input.KeyEventArgs;

namespace ColdHam.App;

public partial class MainWindow
{
    private readonly DispatcherTimer _beepTimer = new() { Interval = TimeSpan.FromMilliseconds(250) };
    private readonly BeepCountdown _beepCountdown = new(TimeProvider.System);
    private readonly BeepAudioPlayer _beepPlayer;
    private readonly DispatcherTimer _volumeSaveTimer = new() { Interval = TimeSpan.FromMilliseconds(350) };
    private Task _volumeSave = Task.CompletedTask;

    private void RestartBeepCountdown()
    {
        _beepTimer.Stop();
        if (BeepToggle.IsChecked != true)
        {
            _beepCountdown.Stop();
            BeepCountdownPanel.Visibility = Visibility.Collapsed;
            return;
        }

        _beepCountdown.Start(_configuration.BeepIntervalMinutes);
        BeepCountdownPanel.Visibility = Visibility.Visible;
        RefreshBeepCountdown();
        _beepTimer.Start();
    }

    private void BeepTimer_Tick(object? sender, EventArgs e) => RefreshBeepCountdown();

    private void RefreshBeepCountdown()
    {
        var (remaining, soundDue) = _beepCountdown.Tick();
        long seconds = (long)Math.Ceiling(remaining.TotalSeconds);
        BeepCountdownText.Text = $"{seconds / 60:00}:{seconds % 60:00}";
        if (soundDue) PlaySelectedBeep();
    }

    private void PreviewBeep_Click(object sender, RoutedEventArgs e) => PlaySelectedBeep();

    private async void BeepSoundSelector_Changed(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        if (_loading || _loadFailed || BeepSoundSelector.SelectedValue is not BeepSound sound || sound == _configuration.BeepSound) return;
        _configuration.BeepSound = sound;
        await PersistConfigurationAsync();
        UpdateStatus();
    }

    private void BeepVolumeSlider_Changed(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (_loading || _loadFailed) return;
        _configuration.BeepVolumePercent = (int)Math.Round(e.NewValue);
        _beepPlayer.SetVolume(_configuration.BeepVolumePercent);
        _volumeSaveTimer.Stop();
        _volumeSaveTimer.Start();
    }

    private async void VolumeSaveTimer_Tick(object? sender, EventArgs e)
    {
        _volumeSaveTimer.Stop();
        _volumeSave = PersistConfigurationAsync();
        await _volumeSave;
        UpdateStatus();
    }

    private void PlaySelectedBeep() => _beepPlayer.Play(_configuration.BeepSound, _configuration.BeepVolumePercent);

    private void BeepToggle_Changed(object sender, RoutedEventArgs e) => RestartBeepCountdown();

    private async void BeepMinutesInput_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        e.Handled = true;
        await CommitBeepIntervalAsync();
    }

    private async void BeepMinutesInput_LostFocus(object sender, RoutedEventArgs e) =>
        await CommitBeepIntervalAsync();

    private async Task CommitBeepIntervalAsync()
    {
        if (_loading || _loadFailed) return;
        if (!BeepInterval.TryParseMinutes(BeepMinutesInput.Text, out var minutes))
        {
            BeepValidationText.Visibility = Visibility.Visible;
            return;
        }

        BeepValidationText.Visibility = Visibility.Collapsed;
        BeepMinutesInput.Text = minutes.ToString(CultureInfo.InvariantCulture);
        if (minutes == _configuration.BeepIntervalMinutes) return;
        _configuration.BeepIntervalMinutes = minutes;
        RestartBeepCountdown();
        await PersistConfigurationAsync();
        UpdateStatus();
    }
}
