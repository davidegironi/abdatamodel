using AB.Data.Model;
using AB.DataModelSample.Model.Entity;

namespace AB.DataModelSample.Model
{
    public class PostsToTagsRepository : GenericDataLoggedRepository<poststotags, ABDataModelSampleModel>
    {
        public PostsToTagsRepository() : base() { }
    }
}
