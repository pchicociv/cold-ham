using System.Globalization;
using System.Media;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using ColdHam.Core;
using KeyEventArgs = System.Windows.Input.KeyEventArgs;

namespace ColdHam.App;

public partial class MainWindow
{
    private readonly DispatcherTimer _beepTimer = new() { Interval = TimeSpan.FromMinutes(1) };
    private int _minutesUntilBeep;

    private void RestartBeepCountdown()
    {
        _beepTimer.Stop();
        _minutesUntilBeep = _configuration.BeepIntervalMinutes;
        if (BeepToggle.IsChecked == true) _beepTimer.Start();
    }

    private void BeepTimer_Tick(object? sender, EventArgs e)
    {
        if (--_minutesUntilBeep > 0) return;
        _minutesUntilBeep = _configuration.BeepIntervalMinutes;
        SystemSounds.Beep.Play();
    }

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
