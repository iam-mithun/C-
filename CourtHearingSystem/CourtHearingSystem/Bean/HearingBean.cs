using System;

namespace Com.Wipro.Court.Bean
{
    public class HearingBean
    {
        private int hearingID;
        private string caseID;
        private string judgeID;
        private DateTime hearingDate;

        public int HearingID
        {
            get { return hearingID; }
            set { hearingID = value; }
        }

        public string CaseID
        {
            get { return caseID; }
            set { caseID = value; }
        }

        public string JudgeID
        {
            get { return judgeID; }
            set { judgeID = value; }
        }


        public DateTime HearingDate
        {
            get { return hearingDate; }
            set { hearingDate = value; }
        }
    }
}
