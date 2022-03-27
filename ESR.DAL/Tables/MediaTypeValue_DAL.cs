using ESR.BOL.Tables;
using System.Collections.Generic;
using System.Linq;

namespace ESR.DAL.Tables
{
    public class MediaTypeValue_DAL : RepositoryTable_DAL<MediaTypeValue>
    {
        public override IEnumerable<MediaTypeValue> GetAll()
        {
            return base.GetAll().OrderBy(x => x.CurrencyNote);
        }
    }
}
