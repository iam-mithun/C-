using System;
using Com.Wipro.Court.Bean;
using Com.Wipro.Court.Dao;
using Com.Wipro.Court.Util;

namespace Com.Wipro.Court.Service
{
    public class CourtMain
    {
        CourtDAO dao = new CourtDAO();

        public string viewCase(string caseID)
        {
            if (dao.validateCase(caseID))
                return "CASE DETAILS FOUND";
            else
                return "INVALID CASE ID";
        }

        public string schedule(HearingBean hearingBean)
        {
            if (hearingBean == null)
                return "INVALID";

            if (!dao.validateCase(hearingBean.CaseID) ||
                !dao.validateJudge(hearingBean.JudgeID))
                return "INVALID DETAILS";

            try
            {
                if (!dao.checkJudgeAvailability(hearingBean.JudgeID))
                    throw new JudgeNotAvailableException();

                if (dao.scheduleHearing(hearingBean))
                    return "SUCCESS";
            }
            catch (JudgeNotAvailableException e)
            {
                return e.ToString();
            }

            return "FAILED";
        }

        public static void Main(string[] args)
        {
            CourtMain courtMain = new CourtMain();

            Console.WriteLine(courtMain.viewCase("CS101"));

            HearingBean h1 = new HearingBean();
            h1.CaseID = "CS101";
            h1.JudgeID = "J201";
            h1.HearingDate = DateTime.Now.AddDays(2);
            Console.WriteLine(courtMain.schedule(h1));

            HearingBean h2 = new HearingBean();
            h2.CaseID = "CS101";
            h2.JudgeID = "J202";
            h2.HearingDate = DateTime.Now.AddDays(3);
            Console.WriteLine(courtMain.schedule(h2));

            Console.WriteLine(courtMain.viewCase("CS999"));
            Console.WriteLine(courtMain.schedule(null));
        }
    }
}
