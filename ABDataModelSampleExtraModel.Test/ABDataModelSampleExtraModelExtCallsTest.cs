using System;
using System.Linq;
using System.Collections.Generic;
using NUnit.Framework;
using System.Configuration;
using AB.DataModelSample.Model.Entity;
using AB.DataModelSample.Model;
using System.Data.SqlClient;

namespace AB.DataModelSampleExtra.Model.Test
{
    [TestFixture]
    public class ABDataModelSampleExtraModelExtCallsTest
    {
        ABDataModelSampleLoggedModel samplemodel = null;
        ABDataModelSampleExtraModel samplemodelextra = null;

        public ABDataModelSampleExtraModelExtCallsTest()
        { 
            samplemodel = new ABDataModelSampleLoggedModel(true, true, ConfigurationManager.AppSettings["loggerSQLConnectionString"], "username", "ABDataModel.Test", "module", DateTime.UtcNow.AddMonths(6));
            samplemodelextra = new ABDataModelSampleExtraModel(true);
            
            ClearData();
        }

        public void ClearData()
        {
            SqlConnection sqlConnection = new SqlConnection();
            sqlConnection.ConnectionString = ConfigurationManager.AppSettings["abdatamodeltestConnectionString"];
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

            Assert.That(samplemodelextra.TagsExtra.List().Count(), Is.EqualTo(1));
            Assert.That(samplemodelextra.TagsExtraDetached.List().Count(), Is.EqualTo(1));
            Assert.IsFalse(samplemodel.Tags.CanRemove(_tags));

            samplemodel.Tags.Remove(_tags);
            
            Assert.That(samplemodelextra.TagsExtra.List().Count(), Is.EqualTo(0));
            Assert.That(samplemodelextra.TagsExtraDetached.List().Count(), Is.EqualTo(0));

            Assert.IsTrue(samplemodel.Tags.CanRemove(_tags));
        }
    }
}
