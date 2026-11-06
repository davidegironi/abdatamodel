using AB.DataModelSample.Model;
#if NETFRAMEWORK
using AB.DataModelSample.Model.Entity;
#else
using AB.DataModelSample.Model.Entity.Context;
using AB.DataModelSample.Model.Entity.Models;
#endif
using NUnit.Framework;
using System.Configuration;
#if NETFRAMEWORK
using System.Data.SqlClient;
#else
using Microsoft.Data.SqlClient;
#endif
using System.IO;

namespace AB.DataModelSample.ModelExtra.Test
{
    [TestFixture]
    public class ABDataModelSampleModelExtraExtCallsTest
    {
        ABDataModelSampleLoggedModel samplemodel = null;
        ABDataModelSampleModelExtra samplemodelextra = null;

        public ABDataModelSampleModelExtraExtCallsTest()
        {
#if !NETFRAMEWORK
            System.AppDomain.CurrentDomain.SetData("APP_CONFIG_FILE", Path.Combine(TestContext.CurrentContext.TestDirectory, "ABDataModelSampleModelExtra.Test.dll.config"));
#endif
            Directory.SetCurrentDirectory(TestContext.CurrentContext.TestDirectory);

            samplemodel = new ABDataModelSampleLoggedModel(true, true, ConfigurationManager.AppSettings["loggerSQLConnectionString"], "username", "ABDataModel.Test", "module", 180, false);
            samplemodelextra = new ABDataModelSampleModelExtra(true);

            ClearData();
        }

        public void ClearData()
        {
            SqlConnection sqlConnection = new SqlConnection();
            sqlConnection.ConnectionString = ConfigurationManager.AppSettings["abdatamodelsamplemodelConnectionString"];
            sqlConnection.Open();

            new SqlCommand(@"DELETE FROM footertextdesc", sqlConnection).ExecuteNonQuery();
            new SqlCommand(@"DELETE FROM footertext", sqlConnection).ExecuteNonQuery();
            new SqlCommand(@"DELETE FROM tagsextradetached", sqlConnection).ExecuteNonQuery();
            new SqlCommand(@"DELETE FROM tagsextra", sqlConnection).ExecuteNonQuery();
            new SqlCommand(@"DELETE FROM poststotags", sqlConnection).ExecuteNonQuery();
            new SqlCommand(@"DELETE FROM tags", sqlConnection).ExecuteNonQuery();
            new SqlCommand(@"DELETE FROM comments", sqlConnection).ExecuteNonQuery();
            new SqlCommand(@"DELETE FROM posts", sqlConnection).ExecuteNonQuery();
            new SqlCommand(@"DELETE FROM blogs", sqlConnection).ExecuteNonQuery();
        }

        [Test]
        public void TestExternal1()
        {
            tags _tags = null;

            _tags = new tags();
            _tags.tags_name = "Tag4";
            samplemodel.Tags.Add(_tags);

            Assert.That(samplemodelextra.TagsExtra.Count(), Is.EqualTo(1));
            Assert.That(samplemodelextra.TagsExtraDetached.Count(), Is.EqualTo(1));
            Assert.That(samplemodel.Tags.CanRemove(_tags), Is.EqualTo(false));

            samplemodel.Tags.Remove(_tags);

            Assert.That(samplemodelextra.TagsExtra.Count(), Is.EqualTo(0));
            Assert.That(samplemodelextra.TagsExtraDetached.Count(), Is.EqualTo(0));

            Assert.That(samplemodel.Tags.CanRemove(_tags), Is.EqualTo(true));
        }
    }
}
