using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace trpo_9_km
{
    public class Schedule
    {
        public int lesson;
        public string discipline = "";
        public DateOnly date;
        public TimeOnly time_start;
        public TimeOnly time_end;
        public string teacher = "";
        public string auditorium = "";
    }
}
