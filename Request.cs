using System;

namespace Task7
{
    public class Request : IComparable<Request>
    {
        public int Priority { get; set; }
        public int RequestId { get; set; }
        public int StepAdded { get; set; }
        public int? StepRemoved { get; set; }

        public Request(int priority, int requestId, int stepAdded)
        {
            Priority = priority;
            RequestId = requestId;
            StepAdded = stepAdded;
            StepRemoved = null;
        }

        public int CompareTo(Request other)
        {
            int priorityComparison = other.Priority.CompareTo(this.Priority);
            if (priorityComparison != 0)
                return priorityComparison;

            return this.StepAdded.CompareTo(other.StepAdded);
        }

        public override string ToString()
        {
            return $"Заявка {RequestId}: приоритет {Priority}, добавлена на шаге {StepAdded}" +
                   (StepRemoved.HasValue ? $", удалена на шаге {StepRemoved}" : "");
        }

        public int GetWaitTime()
        {
            return StepRemoved.HasValue ? StepRemoved.Value - StepAdded : 0;
        }
    }
}