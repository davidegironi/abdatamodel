using AB.Data.Model.Helpers;
#if NETFRAMEWORK
using AB.DataModelSample.Model;
using AB.DataModelSample.Model.Entity;
#else
using AB.DataModelSample.Model.Entity.Context;
using AB.DataModelSample.Model.Entity.Models;
#endif
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Xml.Serialization;

namespace AB.DataModelSample.Model.Test
{
    [TestFixture]
    public partial class ABDataModelSampleModelTest
    {
        [Test]
        public void ABPredicateBuilder1()
        {
            List<posts> posts = null;
            posts _posts = null;
            Expression<Func<posts, bool>> predicate = null;
            Expression<Func<posts, bool>> predicateor = null;

            //add post
            _posts = new posts();
            _posts.blogs_id = samplemodel.Blogs.FirstOrDefault(a => a.blogs_title == "Blog1").blogs_id;
            _posts.posts_title = "Post3";
            _posts.posts_text = "test text 1";
            _posts.posts_username = "username";
            _posts.posts_email = "username@email.com";
            samplemodel.Posts.Add(_posts);
            _posts = new posts();
            _posts.blogs_id = samplemodel.Blogs.FirstOrDefault(a => a.blogs_title == "Blog1").blogs_id;
            _posts.posts_title = "Post4";
            _posts.posts_text = "test text 4";
            _posts.posts_username = "username";
            _posts.posts_email = "username@email.com";
            samplemodel.Posts.Add(_posts);

            predicate = ABPredicateBuilder.True<posts>();
            predicate = predicate.And(r => r.posts_title == "Post3");
            predicate = predicate.And(r => r.posts_username == "username");
            posts = samplemodel.Posts.List(predicate).ToList();
            Assert.That(posts.Count, Is.EqualTo(1));

            predicate = ABPredicateBuilder.True<posts>();
            predicate = predicate.And(r => r.posts_title == "Post3");
            predicate = predicate.And(r => r.posts_username == "username");
            predicate = predicate.And(r => r.posts_email == "username@email.com0");
            posts = samplemodel.Posts.List(predicate).ToList();
            Assert.That(posts.Count, Is.EqualTo(0));

            predicate = ABPredicateBuilder.True<posts>();
            predicateor = ABPredicateBuilder.False<posts>();
            predicateor = predicateor.Or(r => r.posts_title == "Post4");
            predicateor = predicateor.Or(r => r.posts_title == "Post3");
            predicate = predicate.And(predicateor);
            posts = samplemodel.Posts.List(predicate).ToList();
            Assert.That(posts.Count, Is.EqualTo(2));

            predicate = ABPredicateBuilder.True<posts>();
            predicateor = ABPredicateBuilder.False<posts>();
            predicateor = predicateor.Or(r => r.posts_title == "Post4");
            predicateor = predicateor.Or(r => r.posts_title == "Post3");
            predicate = predicate.And(predicateor);
            predicate = predicate.And(r => r.posts_title == "Post3");
            posts = samplemodel.Posts.List(predicate).ToList();
            Assert.That(posts.Count, Is.EqualTo(1));
        }

        private class Post
        {
            public int posts_id { get; set; }
            public string posts_name { get; set; }
            public string posts_description { get; set; }
        }
        private class VPost
        {
            public string posts_name { get; set; }
        }

        [Test]
        public void ABDataTableUtils_ToDataTable1()
        {
            List<Post> posts = new List<Post>();
            posts.Add(new Post()
            {
                posts_id = 1,
                posts_name = "Post1",
                posts_description = "test description"
            });
            posts.Add(new Post()
            {
                posts_id = 2,
                posts_name = "Post2",
                posts_description = "test description"
            });
            IEnumerable<VPost> posts_enum = posts.Select(r =>
                new VPost()
                {
                    posts_name = r.posts_name
                });

            DataTable dt = ABDataTableUtils.ToDataTable<VPost>(posts_enum);

            XmlSerializer xmlSerializer = new XmlSerializer(dt.GetType());
            StringWriter textWriter = new StringWriter();
            xmlSerializer.Serialize(textWriter, dt);

            string expected = @"PAA/AHgAbQBsACAAdgBlAHIAcwBpAG8AbgA9ACIAMQAuADAAIgAgAGUAbgBjAG8AZABpAG4AZwA9ACIAdQB0AGYALQAxADYAIgA/AD4ADQAKADwARABhAHQAYQBUAGEAYgBsAGUAPgANAAoAIAAgADwAeABzADoAcwBjAGgAZQBtAGEAIABpAGQAPQAiAE4AZQB3AEQAYQB0AGEAUwBlAHQAIgAgAHgAbQBsAG4AcwA9ACIAIgAgAHgAbQBsAG4AcwA6AHgAcwA9ACIAaAB0AHQAcAA6AC8ALwB3AHcAdwAuAHcAMwAuAG8AcgBnAC8AMgAwADAAMQAvAFgATQBMAFMAYwBoAGUAbQBhACIAIAB4AG0AbABuAHMAOgBtAHMAZABhAHQAYQA9ACIAdQByAG4AOgBzAGMAaABlAG0AYQBzAC0AbQBpAGMAcgBvAHMAbwBmAHQALQBjAG8AbQA6AHgAbQBsAC0AbQBzAGQAYQB0AGEAIgA+AA0ACgAgACAAIAAgADwAeABzADoAZQBsAGUAbQBlAG4AdAAgAG4AYQBtAGUAPQAiAE4AZQB3AEQAYQB0AGEAUwBlAHQAIgAgAG0AcwBkAGEAdABhADoASQBzAEQAYQB0AGEAUwBlAHQAPQAiAHQAcgB1AGUAIgAgAG0AcwBkAGEAdABhADoATQBhAGkAbgBEAGEAdABhAFQAYQBiAGwAZQA9ACIAVgBQAG8AcwB0ACIAIABtAHMAZABhAHQAYQA6AFUAcwBlAEMAdQByAHIAZQBuAHQATABvAGMAYQBsAGUAPQAiAHQAcgB1AGUAIgA+AA0ACgAgACAAIAAgACAAIAA8AHgAcwA6AGMAbwBtAHAAbABlAHgAVAB5AHAAZQA+AA0ACgAgACAAIAAgACAAIAAgACAAPAB4AHMAOgBjAGgAbwBpAGMAZQAgAG0AaQBuAE8AYwBjAHUAcgBzAD0AIgAwACIAIABtAGEAeABPAGMAYwB1AHIAcwA9ACIAdQBuAGIAbwB1AG4AZABlAGQAIgA+AA0ACgAgACAAIAAgACAAIAAgACAAIAAgADwAeABzADoAZQBsAGUAbQBlAG4AdAAgAG4AYQBtAGUAPQAiAFYAUABvAHMAdAAiAD4ADQAKACAAIAAgACAAIAAgACAAIAAgACAAIAAgADwAeABzADoAYwBvAG0AcABsAGUAeABUAHkAcABlAD4ADQAKACAAIAAgACAAIAAgACAAIAAgACAAIAAgACAAIAA8AHgAcwA6AHMAZQBxAHUAZQBuAGMAZQA+AA0ACgAgACAAIAAgACAAIAAgACAAIAAgACAAIAAgACAAIAAgADwAeABzADoAZQBsAGUAbQBlAG4AdAAgAG4AYQBtAGUAPQAiAHAAbwBzAHQAcwBfAG4AYQBtAGUAIgAgAHQAeQBwAGUAPQAiAHgAcwA6AHMAdAByAGkAbgBnACIAIABtAGkAbgBPAGMAYwB1AHIAcwA9ACIAMAAiACAALwA+AA0ACgAgACAAIAAgACAAIAAgACAAIAAgACAAIAAgACAAPAAvAHgAcwA6AHMAZQBxAHUAZQBuAGMAZQA+AA0ACgAgACAAIAAgACAAIAAgACAAIAAgACAAIAA8AC8AeABzADoAYwBvAG0AcABsAGUAeABUAHkAcABlAD4ADQAKACAAIAAgACAAIAAgACAAIAAgACAAPAAvAHgAcwA6AGUAbABlAG0AZQBuAHQAPgANAAoAIAAgACAAIAAgACAAIAAgADwALwB4AHMAOgBjAGgAbwBpAGMAZQA+AA0ACgAgACAAIAAgACAAIAA8AC8AeABzADoAYwBvAG0AcABsAGUAeABUAHkAcABlAD4ADQAKACAAIAAgACAAPAAvAHgAcwA6AGUAbABlAG0AZQBuAHQAPgANAAoAIAAgADwALwB4AHMAOgBzAGMAaABlAG0AYQA+AA0ACgAgACAAPABkAGkAZgBmAGcAcgA6AGQAaQBmAGYAZwByAGEAbQAgAHgAbQBsAG4AcwA6AG0AcwBkAGEAdABhAD0AIgB1AHIAbgA6AHMAYwBoAGUAbQBhAHMALQBtAGkAYwByAG8AcwBvAGYAdAAtAGMAbwBtADoAeABtAGwALQBtAHMAZABhAHQAYQAiACAAeABtAGwAbgBzADoAZABpAGYAZgBnAHIAPQAiAHUAcgBuADoAcwBjAGgAZQBtAGEAcwAtAG0AaQBjAHIAbwBzAG8AZgB0AC0AYwBvAG0AOgB4AG0AbAAtAGQAaQBmAGYAZwByAGEAbQAtAHYAMQAiAD4ADQAKACAAIAAgACAAPABEAG8AYwB1AG0AZQBuAHQARQBsAGUAbQBlAG4AdAA+AA0ACgAgACAAIAAgACAAIAA8AFYAUABvAHMAdAAgAGQAaQBmAGYAZwByADoAaQBkAD0AIgBWAFAAbwBzAHQAMQAiACAAbQBzAGQAYQB0AGEAOgByAG8AdwBPAHIAZABlAHIAPQAiADAAIgAgAGQAaQBmAGYAZwByADoAaABhAHMAQwBoAGEAbgBnAGUAcwA9ACIAaQBuAHMAZQByAHQAZQBkACIAPgANAAoAIAAgACAAIAAgACAAIAAgADwAcABvAHMAdABzAF8AbgBhAG0AZQA+AFAAbwBzAHQAMQA8AC8AcABvAHMAdABzAF8AbgBhAG0AZQA+AA0ACgAgACAAIAAgACAAIAA8AC8AVgBQAG8AcwB0AD4ADQAKACAAIAAgACAAIAAgADwAVgBQAG8AcwB0ACAAZABpAGYAZgBnAHIAOgBpAGQAPQAiAFYAUABvAHMAdAAyACIAIABtAHMAZABhAHQAYQA6AHIAbwB3AE8AcgBkAGUAcgA9ACIAMQAiACAAZABpAGYAZgBnAHIAOgBoAGEAcwBDAGgAYQBuAGcAZQBzAD0AIgBpAG4AcwBlAHIAdABlAGQAIgA+AA0ACgAgACAAIAAgACAAIAAgACAAPABwAG8AcwB0AHMAXwBuAGEAbQBlAD4AUABvAHMAdAAyADwALwBwAG8AcwB0AHMAXwBuAGEAbQBlAD4ADQAKACAAIAAgACAAIAAgADwALwBWAFAAbwBzAHQAPgANAAoAIAAgACAAIAA8AC8ARABvAGMAdQBtAGUAbgB0AEUAbABlAG0AZQBuAHQAPgANAAoAIAAgADwALwBkAGkAZgBmAGcAcgA6AGQAaQBmAGYAZwByAGEAbQA+AA0ACgA8AC8ARABhAHQAYQBUAGEAYgBsAGUAPgA=";
            string actual = Convert.ToBase64String(Encoding.Unicode.GetBytes(textWriter.ToString()));

            Assert.That(actual, Is.EqualTo(expected));
        }

        [Test]
        public void DGDataTableUtils_ToObject1()
        {
            List<Post> posts = new List<Post>()
            {
                new Post()
                {
                    posts_name = "Post1"
                },
                new Post()
                {
                    posts_name = "Post2"
                }
            };

            DataTable dt = ABDataTableUtils.ToDataTable<Post>(posts);

            DataRow row = dt.Rows[0];
            Post result = row.ToObject<Post>();

            Assert.That(result, Is.Not.Null);
            Assert.That(result.posts_name, Is.EqualTo("Post1"));

            Post singlepost = new Post()
            {
                posts_name = "RoundTripPost"
            };

            Post clone = ABDataTableUtils.ToDataTable(new[] { singlepost }).Rows[0].ToObject<Post>();

            Assert.That(clone.posts_name, Is.EqualTo(singlepost.posts_name));
        }
    }


}
