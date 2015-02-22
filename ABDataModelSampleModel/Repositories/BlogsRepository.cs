using AB.Data.Model;
using AB.DataModelSample.Model.Entity;

namespace AB.DataModelSample.Model
{
    public class BlogsRepository : GenericDataLoggedRepository<blogs, ABDataModelSampleModel>
    {
        public BlogsRepository() : base() { }
    }
}
