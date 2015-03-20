using System.Linq;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using AB.Data.Model;
using AB.DataModelSample.Model.Entity;

namespace AB.DataModelSample.Model
{
    public class PostsRepository : GenericDataLoggedRepository<posts, ABDataModelSampleLoggedModel>
    {
        public PostsRepository() : base() { }
        
        public override bool CanAdd(ref string[] errors, params posts[] items)
        {
            errors = new string[] { };

            bool ret = base.CanAdd(ref errors, items);
            if (!ret)
                return ret;

            foreach (posts item in items)
            {
                //to not check external blogs_id key to throw exception

                try
                {
                    if (!Regex.Match(item.posts_title, @"^[a-zA-Z0-9_\.'-]*$", RegexOptions.IgnoreCase).Success
                        ||
                        (item.posts_title.Length < 1 || item.posts_title.Length > 128)
                    )
                    {
                        ret = false;
                        errors = errors.Concat(new string[] { "Post title may contain letters (a-z, A-Z), numbers (0-9), dashes (-), underscores (_) and periods (.). It should be 1 to 128 lenght." }).ToArray();
                    }
                }
                catch
                {
                    ret = false;
                    errors = errors.Concat(new string[] { "Post title could not be empty." }).ToArray();
                }

                if (ret)
                {
                    if (List(r => r.posts_title == item.posts_title).Count() > 0)
                    {
                        ret = false;
                        errors = errors.Concat(new string[] { "Post already inserted." }).ToArray();
                    }
                }

                if (!ret)
                    break;
            }

            return ret;
        }
    }

}
