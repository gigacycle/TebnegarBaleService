using System;

namespace BaleService.Core
{
    public class ChatStatus
    {
        public ChatStatus()
        {
            StartTime = DateTime.Now;
            LastIntractTime = DateTime.Now;
        }

        public long ChatId { get; set; }
        public string MobileNumber { get; set; }
        RegisterStatus _status;
        public RegisterStatus Status
        {
            get
            {
                return _status;
            }
            set
            {
                _status = value;
                LastIntractTime = DateTime.Now;
            }
        }
        public DateTime StartTime { get; set; }
        public DateTime LastIntractTime { get; set; }
        long _failCount = 0;
        public long FailCount
        {
            get
            {
                return _failCount;
            }
        }
        public bool IsEnrolTimeOutElapsed()
        {
            return LastIntractTime.AddMinutes(5) <= DateTime.Now;
        }
        public void TryFailed()
        {
            _failCount++;
        }
        public bool IsTemproryBlocked()
        {
            if (LastIntractTime.AddMinutes(3) > DateTime.Now && _failCount >= 3)
                return true;
            else
            {
                LastIntractTime = DateTime.Now;
                if (_failCount > 3)
                    _failCount = 0;
            }
            return false;
        }
    }
}

