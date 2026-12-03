using System;
using System.Collections.Generic;
using System.Text;

namespace Assets.Scripts.Time
{
    public class GameTime
    {
        private int _year;
        private int _month;
        private int _day;

        private int _hour;
        private int _minute;

        // The daily clock advances from minHour to maxHour, requiring the player to advance the day
        private readonly int _minHour = 8;
        private readonly int _maxHour = 20;

        private readonly int _daysPerMonth = 30;
        private readonly int _monthsPerYear = 12;

        public int Year => _year;
        public int Month => _month;
        public int Day => _day;
        public int Hour => _hour;
        public int Minute => _minute;
        public bool IsTimeCapped => _hour >= _maxHour;

        public event Action<int, int> OnTimeChanged;
        public event Action<int> OnHourChanged;
        public event Action<int> OnDayChanged;
        public event Action OnTimeCapped;

        public GameTime(int startYear, int startMonth, int startDay, int minHour, int maxHour)
        {
            _year = startYear;
            _month = startMonth;
            _day = startDay;
            _hour = minHour;
            _minute = 0;
            _minHour = minHour;
            _maxHour = maxHour;
        }

        public void AdvanceMinutes(int minutesToAdvance)
        {
            if (minutesToAdvance <= 0 || IsTimeCapped) return;

            _minute += minutesToAdvance;

            while (_minute >= 60)
            {
                _minute -= 60;
                _hour++;
                OnHourChanged?.Invoke(_hour);

                if ( _hour >= _maxHour)
                {
                    _minute = 0;
                    OnTimeChanged?.Invoke(_hour, _minute);
                    OnTimeCapped?.Invoke();
                    return;
                }
            }
            OnTimeChanged?.Invoke(_hour, _minute);
        }

        public void AdvanceDay()
        { 
            _hour = _minHour;
            _minute = 0;
            _day++;

            if (_day > _daysPerMonth)
            {
                _day = 1;
                _month++;
                if (_month > _monthsPerYear)
                {
                    _month = 1;
                    _year++;
                }
            }
            OnTimeChanged?.Invoke(_hour, _minute);
            OnHourChanged?.Invoke(_hour);
            OnDayChanged?.Invoke(_day);
        }

        public bool IsWithinOpeningHours(int openingHour, int closingHour)
        {
            // Assume 24/7 if openingHour and closingHour are the same
            if (openingHour == closingHour) return true;

            if (openingHour < closingHour)
                return _hour >= openingHour && _hour < closingHour;

            return _hour >= openingHour || _hour < closingHour;
        }

        public string GetFormattedTime()
        {
            return $"{_hour:D2}:{_minute:D2}";
        }

        public string GetFormattedDate()
        {
            // TODO: Handle localization and different date formats in the future
            return $"{_day:D2}-{_month:D2}-{_year:D2}";
        }
    }
}
