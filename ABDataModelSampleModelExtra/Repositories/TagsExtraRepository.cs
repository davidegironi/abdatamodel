using AB.Data.Model;
#if NETFRAMEWORK
using AB.DataModelSample.Model.Entity;
#else
using AB.DataModelSample.Model.Entity.Models;
#endif

namespace AB.DataModelSample.ModelExtra
{
    public class TagsExtraRepository : GenericDataRepository<tagsextra, ABDataModelSampleModelExtra>
    {
        public TagsExtraRepository() : base() { }
    }
}
