using AB.Data.Model;
#if NETFRAMEWORK
using AB.DataModelSample.Model.Entity;
#else
using AB.DataModelSample.Model.Entity.Models;
#endif

namespace AB.DataModelSample.Model
{
    public class FooterTextRepository : GenericDataRepository<footertext, ABDataModelSampleModel>
    {
        public FooterTextRepository() : base() { }

        public class FooterTextRepositoryLanguage : IGenericDataRepositoryLanguage
        {
            public string testText = "texttext.";
        }

        public FooterTextRepositoryLanguage language = new FooterTextRepositoryLanguage();
    }
}
