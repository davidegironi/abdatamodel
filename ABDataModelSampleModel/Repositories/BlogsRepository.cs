using AB.Data.Model;
using AB.DataModelSample.Model.Entity;

namespace AB.DataModelSample.Model
{
    public class BlogsRepository : GenericDataLoggedRepository<blogs, ABDataModelSampleLoggedModel>
    {
        public BlogsRepository() : base() { }
    }
}
