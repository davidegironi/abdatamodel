using System;
using System.Collections.Generic;

#nullable disable

namespace AB.DataModelSample.Model.Entity.Models
{
    public partial class tagsextra
    {
        public int tagsextra_id { get; set; }
        public int tags_id { get; set; }
        public string tagsextra_info { get; set; }

        public virtual tags tags { get; set; }
    }
}
