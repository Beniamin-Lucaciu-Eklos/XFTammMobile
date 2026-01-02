using System;

namespace TammMobile.Core.Devices
{
    public class EstimatedSeconds
    {
        private long _content;
        public long Content
        {
            get { return _content; }
            set { _content = value; CalcultateRemainingDateAndTime(); }
        }

        public int Years { get; private set; }
        public int Months { get; private set; }
        public int Days { get; private set; }
        public int Hours { get; private set; }
        public int Minutes { get; private set; }
        public int Seconds { get; private set; }

        public EstimatedSeconds(long seconds)
        {
            Content = seconds;
        }

        private void CalcultateRemainingDateAndTime()
        {
            if (_content <= 0)
            {
                this.Years = 0;
                this.Months = 0;
                this.Days = 0;
                this.Hours = 0;
                this.Minutes = 0;
                this.Seconds = 0;
                return;
            }

            DateTime dtToday = DateTime.Today;
            DateTime dtExpiration = DateTime.Today.AddSeconds(_content);
            this.Years = (dtExpiration.Year - dtToday.Year - 1) +
                        (((dtExpiration.Month > dtToday.Month) || ((dtExpiration.Month == dtToday.Month) && (dtExpiration.Day >= dtToday.Day))) ? 1 : 0);
            
            this.Months = ((dtExpiration.Year - dtToday.Year) * 12) + dtExpiration.Month - dtToday.Month;

            TimeSpan timeSpanToExpiration = dtExpiration - dtToday;
            this.Days = timeSpanToExpiration.Days;
            this.Hours = timeSpanToExpiration.Hours;
            this.Minutes = timeSpanToExpiration.Minutes;
            this.Seconds = timeSpanToExpiration.Seconds;
        }
    }
}
