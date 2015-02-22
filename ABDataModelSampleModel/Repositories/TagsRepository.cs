using AB.Data.Model;
using AB.DataModelSample.Model;
using AB.DataModelSample.Model.Entity;

namespace AB.DataModelSample.Model
{
    public class TagsRepository : GenericDataLoggedRepository<tags, ABDataModelSampleModel>
    {
        public TagsRepository() : base() { }
    }
}
