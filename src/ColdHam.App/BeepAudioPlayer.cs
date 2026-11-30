using System.IO;
using System.Windows.Media;
using ColdHam.Core;
using Microsoft.Win32;

namespace ColdHam.App;

internal sealed class BeepAudioPlayer(Action<string> reportError) : IDisposable
{
    private MediaPlayer? _player;
    private DirectoryInfo? _audioDirectory;
    private readonly HashSet<BeepSound> _extracted = [];

    public void SetVolume(int percent)
    {
        if (_player is not null) _player.Volume = percent / 100.0;
    }

    public void Play(BeepSound sound, int percent)
    {
        try
        {
            if (percent == 0)
            {
                _player?.Stop();
                return;
            }

            var path = GetSoundPath(sound);
            if (string.IsNullOrWhiteSpace(path))
            {
                _player?.Stop();
                return;
            }
            if (_player is null)
            {
                _player = new MediaPlayer();
                _player.MediaFailed += (_, e) => reportError(e.ErrorException.Message);
            }
            _player.Volume = percent / 100.0;
            _player.Open(new Uri(Path.GetFullPath(path)));
            _player.Play();
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or InvalidOperationException
            or NotSupportedException or System.Runtime.InteropServices.COMException or System.Security.SecurityException)
        {
            reportError(error.Message);
        }
    }

    private string? GetSoundPath(BeepSound sound)
    {
        if (sound == BeepSound.Windows)
        {
            // An empty value is an intentional silent Windows sound scheme.
            const string currentBeep = @"HKEY_CURRENT_USER\AppEvents\Schemes\Apps\.Default\.Default\.Current";
            return Registry.GetValue(currentBeep, "", null) as string
                ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "Media", "Windows Background.wav");
        }

        // MediaPlayer needs a file URI. Keep the four WAVs embedded for single-file builds.
        _audioDirectory ??= Directory.CreateTempSubdirectory("ColdHam.Sounds.");
        var path = Path.Combine(_audioDirectory.FullName, $"{sound}.wav");
        if (!_extracted.Contains(sound))
        {
            using var stream = typeof(BeepAudioPlayer).Assembly.GetManifestResourceStream($"ColdHam.App.Assets.Sounds.{sound}.wav")
                ?? throw new FileNotFoundException($"{sound}.wav");
            using (var file = File.Create(path)) stream.CopyTo(file);
            _extracted.Add(sound);
        }
        return path;
    }

    public void Dispose()
    {
        _player?.Close();
        if (_audioDirectory is null) return;
        try
        {
            foreach (var sound in Enum.GetValues<BeepSound>())
                File.Delete(Path.Combine(_audioDirectory.FullName, $"{sound}.wav"));
            _audioDirectory.Delete();
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }
}
