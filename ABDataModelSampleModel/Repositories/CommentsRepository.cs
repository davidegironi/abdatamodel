using AB.Data.Model;
using AB.DataModelSample.Model.Entity;

namespace AB.DataModelSample.Model
{
    public class CommentsRepository : GenericDataLoggedRepository<comments, ABDataModelSampleLoggedModel>
    {
        public CommentsRepository() : base() { }
    }
}
