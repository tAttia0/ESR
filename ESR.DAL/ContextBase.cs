namespace ESR.DAL
{
    public class ContextBase
    {
        protected ESRContext db;
        public ContextBase()
        {
            db = new ESRContext();

        }
        public void Save()
        {
            db.SaveChanges();
        }
    }
}
