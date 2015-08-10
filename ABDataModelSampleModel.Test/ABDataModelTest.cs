using System;
using System.Linq;
using System.Collections.Generic;
using NUnit.Framework;
using AB.DataModelSample.Model;
using System.Configuration;
using AB.DataModelSample.Model.Entity;
using System.Data.SqlClient;
using System.Linq.Expressions;
using AB.Data.Model;

namespace AB.DataModelSample.Model.Test
{
    [TestFixture]
    public partial class ABDataModelTest
    {
        ABDataModelSampleLoggedModel samplemodel = null;

        public ABDataModelTest()
        {
            samplemodel = new ABDataModelSampleLoggedModel(true, true, ConfigurationManager.AppSettings["loggerSQLConnectionString"], "username", "ABDataModel.Test", "module", DateTime.UtcNow.AddMonths(6));

            //disable log for all
            samplemodel.LoggerEnabled = false;

            //load language from file
            samplemodel.LanguageHelper.LoadFromFile(GenericDataModel.GenericDataModelLanguageHelper.DefaultLanguageFilename);

            //test the build of a language file
            samplemodel.LanguageHelper.WriteToFile(GenericDataModel.GenericDataModelLanguageHelper.DefaultLanguageFilename);

            AddTestData();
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

        public void AddTestData()
        {
            ClearData();

            blogs _blogs = null;
            
            //add blog
            _blogs = new blogs();
            _blogs.blogs_title = "Blog1";
            _blogs.blogs_description = "test description";
            samplemodel.Blogs.Add(true, _blogs); //force this log
        }

        [Test]
        public void LanguageTest1()
        {
            Assert.That(samplemodel.Blogs.languageBase.foreingKeyErrorRaised, Is.EqualTo("-Foreing keys constraint raised on: \"{0}\""));
            Assert.That(samplemodel.Posts.languageBase.foreingKeyErrorRaised, Is.EqualTo("-2Foreing keys constraint raised on: \"{0}\""));
            Assert.That(samplemodel.Posts.language.postRepositoryE002, Is.EqualTo("-Post title could not be empty."));
        }

        [Test]
        public void Test1()
        {
            AddTestData();

            posts _posts = null;
            comments _comments = null;
            tags _tags = null;
            poststotags _poststotags = null;
            
            //add post
            _posts = new posts();
            Assert.IsFalse(samplemodel.Posts.CanAdd(_posts));

            _posts.blogs_id = samplemodel.Blogs.List(a => a.blogs_title == "Blog1").FirstOrDefault().blogs_id;
            _posts.posts_title = "Post1";
            _posts.posts_text = "test text 1";
            _posts.posts_username = "username";
            _posts.posts_email = "username@email.com";

            _posts.posts_title = "Post1<"; //invalid title
            Assert.IsFalse(samplemodel.Posts.CanAdd(_posts));

            _posts.posts_title = "Post1";
            Assert.IsTrue(samplemodel.Posts.CanAdd(_posts));
            samplemodel.Posts.Add(_posts);
            
            Assert.That(samplemodel.Posts.List().Count(), Is.EqualTo(1));

            //edit post1
            _posts = samplemodel.Posts.List(a => a.posts_title == "Post1").FirstOrDefault();
            _posts.blogs_id = samplemodel.Blogs.List(a => a.blogs_title == "Blog1").FirstOrDefault().blogs_id;
            _posts.posts_title = "Post1";
            _posts.posts_text = "test text 2";
            _posts.posts_username = "username";
            _posts.posts_email = "username@email.com";
            samplemodel.Posts.Update(_posts);

            Assert.That(samplemodel.Posts.List(a => a.posts_title == "Post1").FirstOrDefault().posts_text, Is.EqualTo("test text 2"));

            Assert.That(samplemodel.Posts.Find(samplemodel.Posts.List(a => a.posts_title == "Post1").FirstOrDefault().posts_id).posts_id, Is.EqualTo(samplemodel.Posts.List(a => a.posts_title == "Post1").FirstOrDefault().posts_id));

            //edit post2
            _posts = samplemodel.Posts.List(a => a.posts_title == "Post1").FirstOrDefault();
            _posts.blogs_id = samplemodel.Blogs.List(a => a.blogs_title == "Blog1").FirstOrDefault().blogs_id;
            _posts.posts_title = "Post1";
            _posts.posts_text = "test text 3";
            _posts.posts_username = "username";
            _posts.posts_email = "username@email.com";
            
            Assert.That(samplemodel.Posts.List(a => a.posts_title == "Post1").FirstOrDefault().posts_text, Is.Not.EqualTo("test text 3"));

            samplemodel.Posts.Update(_posts);

            Assert.That(samplemodel.Posts.List(a => a.posts_title == "Post1").FirstOrDefault().posts_text, Is.EqualTo("test text 3"));

            //add tags
            _tags = new tags();
            _tags.tags_name = "Tag1";
            samplemodel.Tags.Add(_tags);

            _tags = new tags();
            _tags.tags_name = "Tag2";
            samplemodel.Tags.Add(_tags);

            Assert.That(samplemodel.Tags.List().Count(), Is.EqualTo(2));
            
            //add poststotags
            _poststotags = new poststotags();
            _poststotags.posts_id = samplemodel.Posts.List(a => a.posts_title == "Post1").FirstOrDefault().posts_id;
            _poststotags.tags_id = samplemodel.Tags.List(a => a.tags_name == "Tag1").FirstOrDefault().tags_id;
            samplemodel.PostsToTags.Add(_poststotags);

            _poststotags = new poststotags();
            _poststotags.posts_id = samplemodel.Posts.List(a => a.posts_title == "Post1").FirstOrDefault().posts_id;
            _poststotags.tags_id = samplemodel.Tags.List(a => a.tags_name == "Tag2").FirstOrDefault().tags_id;
            samplemodel.PostsToTags.Add(_poststotags);

            //add comments
            _comments = new comments();
            _comments.posts_id = samplemodel.Posts.List(a => a.posts_title == "Post1").FirstOrDefault().posts_id;
            _comments.comments_text = "test text 1";
            _comments.comments_username = "username";
            _comments.comments_email = "username@email.com";
            samplemodel.Comments.Add(_comments);
        }

        [Test]
        public void TestLog1()
        {
            AddTestData();

            posts _posts = null;

            //add post (no log)
            _posts = new posts();
            _posts.blogs_id = samplemodel.Blogs.List(a => a.blogs_title == "Blog1").FirstOrDefault().blogs_id;
            _posts.posts_title = "Post1";
            _posts.posts_text = "test text 1";
            _posts.posts_username = "username";
            _posts.posts_email = "username@email.com";
            samplemodel.Posts.Add(_posts);

            //enable log for posts
            samplemodel.Posts.LoggerEnabled = true;

            //add post
            _posts = new posts();
            _posts.blogs_id = samplemodel.Blogs.List(a => a.blogs_title == "Blog1").FirstOrDefault().blogs_id;
            _posts.posts_title = "Post2";
            _posts.posts_text = "test text 1";
            _posts.posts_username = "username";
            _posts.posts_email = "username@email.com";
            Assert.IsTrue(samplemodel.Posts.CanAdd(_posts));

            //log
            samplemodel.Posts.Add(_posts);

            //remove current
            _posts = samplemodel.Posts.Find(_posts.posts_id);
            samplemodel.Posts.Remove(_posts);

            int logsnum = samplemodel.Posts.GetLogs(_posts).ToList().Count;
            Assert.That(logsnum, Is.EqualTo(2));

            //edit post1
            _posts = samplemodel.Posts.List(a => a.posts_title == "Post1").FirstOrDefault();
            _posts.posts_text = "test text 2";
            Assert.IsTrue(samplemodel.Posts.CanUpdate(_posts));

            //setup logger with new module
            samplemodel.Logger.Module = "SetModel";
            samplemodel.Logger.ExpirationDate = null;
            samplemodel.Posts.Update(_posts);

            //disable log for posts
            samplemodel.Posts.LoggerEnabled = false;
        }

        [Test]
        public void TestPostsRemove1()
        {
            AddTestData();

            posts _posts = null;
            comments _comments = null;

            //add post
            _posts = new posts();
            _posts.blogs_id = samplemodel.Blogs.List(a => a.blogs_title == "Blog1").FirstOrDefault().blogs_id;
            _posts.posts_title = "Post3";
            _posts.posts_text = "test text 1";
            _posts.posts_username = "username";
            _posts.posts_email = "username@email.com";
            samplemodel.Posts.Add(_posts);
            
            //add comments
            _comments = new comments();
            _comments.posts_id = _posts.posts_id;
            _comments.comments_text = "test text 1";
            _comments.comments_username = "username";
            _comments.comments_email = "username@email.com";
            samplemodel.Comments.Add(_comments);

            Assert.IsFalse(samplemodel.Posts.CanRemove(_posts));
            Assert.IsTrue(samplemodel.Posts.CanRemove(false, _posts));

            samplemodel.Comments.Remove(_comments);
            Assert.IsTrue(samplemodel.Posts.CanRemove(_posts));

            samplemodel.Posts.Remove(_posts);
        }

        [Test]
        public void TestTagsRemove1()
        {
            AddTestData();

            footertext _footertext = null;
            footertextdesc _footertextdesc = null;

            _footertext = new footertext();
            _footertext.footertext_title = "FooterText1";
            samplemodel.FooterText.Add(_footertext);

            Assert.IsTrue(samplemodel.FooterText.CanRemove(_footertext));

            _footertextdesc = new footertextdesc();
            _footertextdesc.footertext_id = _footertext.footertext_id;
            _footertextdesc.footertext_desc = "text";
            samplemodel.FooterTextDesc.Add(_footertextdesc);

            Assert.IsTrue(samplemodel.FooterText.CanRemove(false, _footertext));
            Assert.IsFalse(samplemodel.FooterText.CanRemove(_footertext));

            samplemodel.FooterTextDesc.Remove(_footertextdesc);
            Assert.IsTrue(samplemodel.FooterText.CanRemove(_footertext));

            samplemodel.FooterText.Remove(_footertext);
        }

        [Test]
        public void TestExceptionFree1()
        {
            AddTestData();
            
            string[] errors = null;
            string exceptionTrace = null;
            
            posts _posts = null;
            tags _tags = null;
            poststotags _poststotags = null;

            //add post
            _posts = new posts();
            _posts.posts_title = "Post1";
            _posts.posts_text = "test text 1";
            _posts.posts_username = "username";
            _posts.posts_email = "username@email.com";
            
            Assert.IsFalse(samplemodel.Posts.Add(ref errors, ref exceptionTrace, _posts));
            Assert.That(errors.Length, Is.EqualTo(0));
            Assert.IsTrue(!String.IsNullOrEmpty(exceptionTrace));
            
            _posts.blogs_id = samplemodel.Blogs.List(a => a.blogs_title == "Blog1").FirstOrDefault().blogs_id;
            Assert.IsTrue(samplemodel.Posts.Add(ref errors, ref exceptionTrace, _posts));
            Assert.That(errors.Length, Is.EqualTo(0));
            Assert.IsTrue(String.IsNullOrEmpty(exceptionTrace));

            //add tags
            _tags = new tags();
            _tags.tags_name = "Tag1";
            samplemodel.Tags.Add(_tags);

            _tags = new tags();
            _tags.tags_name = "Tag2";
            samplemodel.Tags.Add(_tags);

            //edit post1
            _posts = samplemodel.Posts.List(a => a.posts_title == "Post1").FirstOrDefault();
            _posts.blogs_id = -1;
            Assert.IsFalse(samplemodel.Posts.Update(ref errors, ref exceptionTrace, _posts));
            Assert.That(errors.Length, Is.EqualTo(0));
            Assert.IsTrue(!String.IsNullOrEmpty(exceptionTrace));

            _posts.blogs_id = samplemodel.Blogs.List(a => a.blogs_title == "Blog1").FirstOrDefault().blogs_id;
            Assert.IsTrue(samplemodel.Posts.Update(ref errors, ref exceptionTrace, _posts));
            Assert.That(errors.Length, Is.EqualTo(0));
            Assert.IsTrue(String.IsNullOrEmpty(exceptionTrace));

            //add poststotags
            _poststotags = new poststotags();
            _poststotags.posts_id = samplemodel.Posts.List(a => a.posts_title == "Post1").FirstOrDefault().posts_id;
            _poststotags.poststotags_comments = "123x";
            Assert.IsFalse(samplemodel.PostsToTags.Add(ref errors, ref exceptionTrace, _poststotags));
            Assert.That(errors.Length, Is.AtLeast(1));
            Assert.IsTrue(String.IsNullOrEmpty(exceptionTrace));

            _poststotags.tags_id = samplemodel.Tags.List(a => a.tags_name == "Tag1").FirstOrDefault().tags_id;
            Assert.IsTrue(samplemodel.PostsToTags.Add(ref errors, ref exceptionTrace, _poststotags));
            Assert.That(errors.Length, Is.EqualTo(0));
            Assert.IsTrue(String.IsNullOrEmpty(exceptionTrace));

            //edit poststotags
            _poststotags = samplemodel.PostsToTags.List(a => a.poststotags_comments == "123x").FirstOrDefault();
            _poststotags.tags_id = -1;
            Assert.IsFalse(samplemodel.PostsToTags.Update(ref errors, ref exceptionTrace, _poststotags));
            Assert.That(errors.Length, Is.AtLeast(1));
            Assert.IsTrue(String.IsNullOrEmpty(exceptionTrace));

            _poststotags.tags_id = samplemodel.Tags.List(a => a.tags_name == "Tag1").FirstOrDefault().tags_id;
            Assert.IsTrue(samplemodel.PostsToTags.Update(ref errors, ref exceptionTrace, _poststotags));
            Assert.That(errors.Length, Is.EqualTo(0));
            Assert.IsTrue(String.IsNullOrEmpty(exceptionTrace));
        }

        [Test]
        public void TestHelperConcurrency1()
        {
            AddTestData();

            posts _posts = null;
            SqlConnection sqlConnection = null;

            //add post
            _posts = new posts();
            _posts.blogs_id = samplemodel.Blogs.List(a => a.blogs_title == "Blog1").FirstOrDefault().blogs_id;
            _posts.posts_title = "Post4";
            _posts.posts_text = "test text 1";
            _posts.posts_username = "username";
            _posts.posts_email = "username@email.com";
            samplemodel.Posts.Add(_posts);

            //get post
            _posts = samplemodel.Posts.Find(_posts.posts_id);
            IDictionary<string, object> _postsoriginalvalues = samplemodel.Posts.Helper.GetPropertyValues(_posts);
            Assert.IsFalse(samplemodel.Posts.Helper.ArePropertyValuesChanged(_posts, _postsoriginalvalues));

            _posts.posts_text = "test text 3";
            Assert.IsFalse(samplemodel.Posts.Helper.ArePropertyValuesChanged(_posts, _postsoriginalvalues));

            //update post by third part
            sqlConnection = new SqlConnection();
            sqlConnection.ConnectionString = ConfigurationManager.AppSettings["abdatamodeltestConnectionString"];
            sqlConnection.Open();
            new SqlCommand(@"UPDATE posts SET posts_text = 'test text 2' WHERE posts_id = " + _posts.posts_id, sqlConnection).ExecuteNonQuery();
            sqlConnection.Close();
            Assert.IsTrue(samplemodel.Posts.Helper.ArePropertyValuesChanged(_posts, _postsoriginalvalues));

            _posts.posts_text = "test text 2";
            Assert.IsTrue(samplemodel.Posts.Helper.ArePropertyValuesChanged(_posts, _postsoriginalvalues));

            //update post by third part (take it back to original values)
            sqlConnection = new SqlConnection();
            sqlConnection.ConnectionString = ConfigurationManager.AppSettings["abdatamodeltestConnectionString"];
            sqlConnection.Open();
            new SqlCommand(@"UPDATE posts SET posts_text = 'test text 1' WHERE posts_id = " + _posts.posts_id, sqlConnection).ExecuteNonQuery();
            sqlConnection.Close();
            Assert.IsFalse(samplemodel.Posts.Helper.ArePropertyValuesChanged(_posts, _postsoriginalvalues));
        }
        
        [Test]
        public void TestHelperGetDatabaseName1()
        {
            string expected = "tst_abdatamodeltest";
            string actual = samplemodel.Blogs.Helper.GetDatabaseName();

            Assert.That(expected, Is.EqualTo(actual));
        }

        [Test]
        public void TestHelperGetTableName1()
        {
            string expected = "blogs";
            string actual = samplemodel.Blogs.Helper.GetTableName();

            Assert.That(expected, Is.EqualTo(actual));
        }

        [Test]
        public void TestHelperGetEntityEntryKeyPairs1()
        {
            blogs _blogs = samplemodel.Blogs.List(a => a.blogs_title == "Blog1").FirstOrDefault();

            IDictionary<string, object> expected = new Dictionary<string, object>()
            {
                {"blogs_id", _blogs.blogs_id}
            };
            IDictionary<string, object> actual = samplemodel.Blogs.Helper.GetKeyPairs(_blogs);

            Assert.That(expected, Is.EqualTo(actual));
        }


    }


}
