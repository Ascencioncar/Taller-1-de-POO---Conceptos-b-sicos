using System;
using System.Globalization;

namespace TimeApp
{
    public class Time
    {
        private readonly int hours;
        private readonly int minutes;
        private readonly int seconds;
        private readonly int milliseconds;

        // 1) Sin parámetros
        public Time() : this(0, 0, 0, 0) { }

        // 2) Con horas
        public Time(int h) : this(h, 0, 0, 0) { }

        // 3) Con horas y minutos
        public Time(int h, int m) : this(h, m, 0, 0) { }

        // 4) Con horas, minutos y segundos
        public Time(int h, int m, int s) : this(h, m, s, 0) { }

        // 5) Con horas, minutos, segundos y milisegundos
        public Time(int h, int m, int s, int ms)
        {
            // Validaciones exactas del enunciado del proyecto
            if (h < 0 || h > 23)
                throw new ArgumentException($"The hour: {h}, is not valid.");
            if (m < 0 || m > 59)
                throw new ArgumentException($"The minutes: {m}, is not valid.");
            if (s < 0 || s > 59)
                throw new ArgumentException($"The seconds: {s}, is not valid.");
            if (ms < 0 || ms > 999)
                throw new ArgumentException($"The milliseconds: {ms}, is not valid.");

            hours = h;
            minutes = m;
            seconds = s;
            milliseconds = ms;
        }

        // HH:MM:ss.mmm tt (formato NO militar, con AM/PM)
        public override string ToString()
        {
            var dt = new DateTime(1, 1, 1, hours, minutes, seconds, milliseconds); // Crear un DateTime con la hora, minutos, segundos y milisegundos
            return dt.ToString("hh:mm:ss.fff tt", CultureInfo.InvariantCulture); // Formato NO militar, con AM/PM
        }

        public long ToMilliseconds()
        {
            return (hours * 3600000L) + (minutes * 60000L) + (seconds * 1000L) + milliseconds;
        }

        public long ToSeconds()
        {
            return (hours * 3600L) + (minutes * 60L) + seconds;
        }

        public long ToMinutes()
        {
            return (hours * 60L) + minutes;
        }

        public bool IsOtherDay(Time other)
        {
            long total = this.ToMilliseconds() + other.ToMilliseconds();
            return total >= 24L * 3600L * 1000L;
        }

        public Time Add(Time other)
        {
            long total = (this.ToMilliseconds() + other.ToMilliseconds()) % (24L * 3600L * 1000L);

            int h = (int)(total / 3600000L);
            total %= 3600000L;

            int m = (int)(total / 60000L);
            total %= 60000L;

            int s = (int)(total / 1000L);
            int ms = (int)(total % 1000L);

            return new Time(h, m, s, ms);
        }
    }
}