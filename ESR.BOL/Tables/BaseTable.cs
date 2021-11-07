using System;

namespace ESR.BOL.Tables
{
    public class BaseTable
    {
        //https://www.entityframeworktutorial.net/faq/set-created-and-modified-date-in-efcore.aspx
        public string Username { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
    }
}
