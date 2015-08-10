using AB.Data.Model;
using AB.DataModelSample.Model.Entity;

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
