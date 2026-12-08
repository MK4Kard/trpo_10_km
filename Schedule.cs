using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace trpo_9_km
{
    public interface ISchedulePrototype // копирование занятие с изменением только даты и времени
    {
        Schedule Clone(DateOnly newDate, TimeOnly newStart, TimeOnly newEnd);
    }

    public class Schedule : ISchedulePrototype
    {
        public int Lesson { get; set; }
        public string Discipline { get; set; } = "";
        public DateOnly? Date { get; set; }
        public TimeOnly TimeStart { get; set; }
        public TimeOnly TimeEnd { get; set; }
        public string Teacher { get; set; } = "";
        public string Auditorium { get; set; } = "";

        public Schedule Clone(DateOnly newDate, TimeOnly newStart, TimeOnly newEnd)
        {
            return new Schedule
            {
                Lesson = this.Lesson,
                Discipline = this.Discipline,
                Date = newDate,
                TimeStart = newStart,
                TimeEnd = newEnd,
                Teacher = this.Teacher,
                Auditorium = this.Auditorium,
            };
        }
    }

    public abstract class ScheduleBuilder // создание занятия с обязательными и не параметрами
    {
        public Schedule Schedule { get; private set; } = null!;
        private readonly string _discipline;
        private readonly string _teacher;

        public ScheduleBuilder(string discipline, string teacher)
        {
            _discipline = discipline;
            _teacher = teacher;
        }

        public void CreateSchedule()
        {
            Schedule = new Schedule
            {
                Discipline = _discipline,
                Teacher = _teacher
            };
        }

        public abstract void BuildLesson();
        public abstract void BuildDate();
        public abstract void BuildTime();
        public abstract void BuildAuditorium();
    }

    public class Compiler
    {
        public Schedule Compile(ScheduleBuilder scheduleBuilder)
        {
            scheduleBuilder.CreateSchedule();
            scheduleBuilder.BuildLesson();
            scheduleBuilder.BuildDate();
            scheduleBuilder.BuildTime();
            scheduleBuilder.BuildAuditorium();
            return scheduleBuilder.Schedule;
        }
    }

    public class FirstPair : ScheduleBuilder
    {
        private readonly string _auditorium;

        public FirstPair(string discipline, string teacher, string auditorium) : base(discipline, teacher)
        {
            _auditorium = auditorium;
        }

        public override void BuildLesson()
        {
            Schedule.Lesson = 1;
        }

        public override void BuildDate()
        {
            Schedule.Date = DateOnly.FromDateTime(DateTime.Now.AddDays(1));
        }

        public override void BuildTime()
        {
            Schedule.TimeStart = new TimeOnly(8, 30);
            Schedule.TimeEnd = new TimeOnly(10, 5);
        }

        public override void BuildAuditorium()
        {
            Schedule.Auditorium = _auditorium;
        }
    }

    public class PhysCulture : ScheduleBuilder
    {
        private readonly int _lesson;
        private readonly TimeOnly _startTime;
        private readonly TimeOnly _endTime;

        public PhysCulture(string discipline, string teacher, int lesson, TimeOnly startTime, TimeOnly endTime) : base(discipline, teacher)
        {
            _lesson = lesson;
            _startTime = startTime;
            _endTime = endTime;
        }

        public override void BuildLesson()
        {
            Schedule.Lesson = _lesson;
        }

        public override void BuildDate()
        {
            Schedule.Date = DateOnly.FromDateTime(DateTime.Now.AddDays(1));
        }

        public override void BuildTime()
        {
            Schedule.TimeStart = _startTime;
            Schedule.TimeEnd = _endTime;
        }

        public override void BuildAuditorium()
        {
            Schedule.Auditorium = "Спортзал";
        }
    }

    public class Hike : ScheduleBuilder
    {
        private readonly int _lesson;

        public Hike(string discipline, string teacher, int lesson) : base(discipline, teacher)
        {
            _lesson = lesson;
        }

        public override void BuildLesson()
        {
            Schedule.Lesson = _lesson;
        }

        public override void BuildDate()
        {
            Schedule.Date = DateOnly.FromDateTime(DateTime.Now.AddDays(1));
        }

        public override void BuildTime()
        {
            Schedule.TimeStart = new TimeOnly(8, 30);
            Schedule.TimeEnd = new TimeOnly(14, 5);
        }

        public override void BuildAuditorium()
        {
            Schedule.Auditorium = "Поход";
        }
    }
}
