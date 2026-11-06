using AB.Data.Model;
#if NETFRAMEWORK
using AB.DataModelSample.Model.Entity;
#else
using AB.DataModelSample.Model.Entity.Models;
#endif

namespace AB.DataModelSample.ModelExtra
{
    public class TagsExtraDetachedRepository : GenericDataRepository<tagsextradetached, ABDataModelSampleModelExtra>
    {
        public TagsExtraDetachedRepository() : base() { }
    }
}
