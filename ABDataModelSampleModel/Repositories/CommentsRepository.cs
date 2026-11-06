using AB.Data.Model;
#if NETFRAMEWORK
using AB.DataModelSample.Model.Entity;
#else
using AB.DataModelSample.Model.Entity.Models;
#endif

namespace AB.DataModelSample.Model
{
    public class CommentsRepository : GenericDataLoggedRepository<comments, ABDataModelSampleLoggedModel>
    {
        public CommentsRepository() : base() { }
    }
}
