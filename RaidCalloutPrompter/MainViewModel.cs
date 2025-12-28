using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows.Input;
using System.Windows.Threading;
using RaidCalloutPrompter.Models;
using Media = System.Windows.Media;

namespace RaidCalloutPrompter.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private DispatcherTimer _timer;
        private DateTime _lastTick;

        private double _fontSize = 18;
        private Media.FontFamily _fontFamily = new Media.FontFamily("Segoe UI");
        private Media.SolidColorBrush _textColor = Media.Brushes.Gold;
        private Media.SolidColorBrush _borderColor = Media.Brushes.Black;
        private double _startDelaySeconds = 10.0;

        private bool _isPlaying;
        private bool _isPreStart;
        private double _remainingPreStart;
        private TimeSpan _currentTime;
        private TimeSpan _totalDuration;

        private List<RaidEvent> _events = new List<RaidEvent>();
        private string _rawTimeline = "";

        private string _prevMechanic = "";
        private string _currMechanic = "";
        private string _nextMechanic = "";
        private double _mechanicCountdown;
        private double _mechanicProgress;
        private double _fightProgress;

        public MainViewModel()
        {
            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromMilliseconds(50);
            _timer.Tick += Timer_Tick;
            ParseTimeline();

            TogglePlayCommand = new RelayCommand(_ => TogglePlay());
            ResetCommand = new RelayCommand(_ => Reset());
            BacktrackCommand = new RelayCommand(_ => Seek(TimeSpan.FromSeconds(-0.5)));
            FastForwardCommand = new RelayCommand(_ => Seek(TimeSpan.FromSeconds(0.5)));
            ExitCommand = new RelayCommand(_ => System.Windows.Application.Current.Shutdown());
        }

        public ICommand TogglePlayCommand { get; }
        public ICommand ResetCommand { get; }
        public ICommand BacktrackCommand { get; }
        public ICommand FastForwardCommand { get; }
        public ICommand ExitCommand { get; }

        public string RawTimeline
        {
            get => _rawTimeline;
            set
            {
                if (_rawTimeline != value)
                {
                    _rawTimeline = value;
                    OnPropertyChanged();
                    ParseTimeline();
                }
            }
        }

        public bool IsPlaying
        {
            get => _isPlaying;
            set { _isPlaying = value; OnPropertyChanged(); }
        }

        public double CurrentTimeSeconds => _currentTime.TotalSeconds;

        public string PrevMechanic
        {
            get => _prevMechanic;
            set { _prevMechanic = value; OnPropertyChanged(); }
        }

        public string CurrMechanic
        {
            get => _currMechanic;
            set { _currMechanic = value; OnPropertyChanged(); }
        }

        public string NextMechanic
        {
            get => _nextMechanic;
            set { _nextMechanic = value; OnPropertyChanged(); }
        }

        public double MechanicCountdown
        {
            get => _mechanicCountdown;
            set { _mechanicCountdown = value; OnPropertyChanged(); }
        }

        public double MechanicProgress
        {
            get => _mechanicProgress;
            set { _mechanicProgress = value; OnPropertyChanged(); }
        }

        public double FightProgress
        {
            get => _fightProgress;
            set { _fightProgress = value; OnPropertyChanged(); }
        }

        public double FontSize { get => _fontSize; set { _fontSize = value; OnPropertyChanged(); } }
        public Media.FontFamily MyFontFamily { get => _fontFamily; set { _fontFamily = value; OnPropertyChanged(); } }
        public Media.SolidColorBrush TextColor { get => _textColor; set { _textColor = value; OnPropertyChanged(); } }
        public Media.SolidColorBrush BorderColor { get => _borderColor; set { _borderColor = value; OnPropertyChanged(); } }

        public double StartDelaySeconds
        {
            get => _startDelaySeconds;
            set { _startDelaySeconds = value; OnPropertyChanged(); }
        }

        private void ParseTimeline()
        {
            _events.Clear();
            var lines = RawTimeline.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            var regex = new Regex(@"\[(\d+):(\d+)\]\s*(.*)");

            foreach (var line in lines)
            {
                var match = regex.Match(line);
                if (match.Success)
                {
                    int mm = int.Parse(match.Groups[1].Value);
                    int ss = int.Parse(match.Groups[2].Value);
                    string name = match.Groups[3].Value;
                    _events.Add(new RaidEvent(new TimeSpan(0, mm, ss), name));
                }
            }

            _events = _events.OrderBy(x => x.Timestamp).ToList();
            if (_events.Count > 0)
            {
                _totalDuration = _events.Last().Timestamp + TimeSpan.FromSeconds(5);
            }
            UpdateCallouts();
        }

        private void TogglePlay()
        {
            IsPlaying = !IsPlaying;
            if (IsPlaying)
            {
                _lastTick = DateTime.Now;

                if (_currentTime == TimeSpan.Zero && StartDelaySeconds > 0 && !_isPreStart && FightProgress == 0)
                {
                    _isPreStart = true;
                    _remainingPreStart = StartDelaySeconds;
                }

                _timer.Start();
            }
            else
            {
                _timer.Stop();
            }
        }

        private void Reset()
        {
            IsPlaying = false;
            _isPreStart = false;
            _timer.Stop();
            _currentTime = TimeSpan.Zero;
            UpdateCallouts();
        }

        private void Seek(TimeSpan amount)
        {
            _isPreStart = false;

            _currentTime += amount;
            if (_currentTime < TimeSpan.Zero) _currentTime = TimeSpan.Zero;
            UpdateCallouts();
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            var now = DateTime.Now;
            var delta = now - _lastTick;
            _lastTick = now;

            if (_isPreStart)
            {
                _remainingPreStart -= delta.TotalSeconds;

                _currentTime = TimeSpan.Zero;
                UpdateCallouts();

                MechanicCountdown = Math.Max(0, _remainingPreStart);

                if (StartDelaySeconds > 0)
                {
                    MechanicProgress = 1.0 - (_remainingPreStart / StartDelaySeconds);
                }
                else
                {
                    MechanicProgress = 1.0;
                }

                if (_remainingPreStart <= 0)
                {
                    _isPreStart = false;
                }
            }
            else
            {
                _currentTime += delta;
                UpdateCallouts();
            }
        }

        private void UpdateCallouts()
        {
            if (_totalDuration.TotalSeconds > 0)
                FightProgress = _currentTime.TotalSeconds / _totalDuration.TotalSeconds;
            else
                FightProgress = 0;

            var nextIdx = _events.FindIndex(ev => ev.Timestamp >= _currentTime);

            RaidEvent? evPrev = null;
            RaidEvent? evCurr = null;
            RaidEvent? evNext = null;

            if (nextIdx == -1)
            {
                if (_events.Count > 0)
                {
                    evPrev = _events.Last();
                    CurrMechanic = "Fight Finished";
                }
                else
                {
                    CurrMechanic = "No Timeline";
                }
                NextMechanic = "";
                MechanicCountdown = 0;
                MechanicProgress = 0;
            }
            else
            {
                evCurr = _events[nextIdx];

                if (nextIdx > 0)
                    evPrev = _events[nextIdx - 1];

                if (nextIdx + 1 < _events.Count)
                    evNext = _events[nextIdx + 1];

                PrevMechanic = evPrev != null ? $"[{evPrev.Timestamp:mm\\:ss}] {evPrev.Name}" : "";
                CurrMechanic = $"[{evCurr.Timestamp:mm\\:ss}] {evCurr.Name}";
                NextMechanic = evNext != null ? $"[{evNext.Timestamp:mm\\:ss}] {evNext.Name}" : "";

                var timeToEvent = evCurr.Timestamp - _currentTime;
                MechanicCountdown = timeToEvent.TotalSeconds;

                var segmentStart = evPrev?.Timestamp ?? TimeSpan.Zero;
                var segmentDuration = evCurr.Timestamp - segmentStart;

                if (segmentDuration.TotalSeconds > 0)
                {
                    var elapsedInSegment = _currentTime - segmentStart;
                    MechanicProgress = elapsedInSegment.TotalSeconds / segmentDuration.TotalSeconds;
                    if (MechanicProgress > 1) MechanicProgress = 1;
                    if (MechanicProgress < 0) MechanicProgress = 0;
                }
                else
                {
                    MechanicProgress = 1;
                }
            }
        }

        public void SetTextColor(Media.Color color)
        {
            TextColor = new Media.SolidColorBrush(color);
            OnPropertyChanged(nameof(TextColor));
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}