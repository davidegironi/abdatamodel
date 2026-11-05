using AB.DataModelSample.ModelExtra;
#if NETFRAMEWORK
using AB.DataModelSample.Model;
#else
using AB.DataModelSample.Model.Entity.Context;
using AB.DataModelSample.Model.Entity.Models;
#endif
using System;
using System.Linq;

namespace AB.Data.Model.ExtCall
{
    public class GenericDataRepositoryExtCall : IGenericDataRepositoryExtCall
    {
        public object CallerRepository { get; set; }

        ABDataModelSampleModelExtra abdatamodelsampleextramodel = null;

        public GenericDataRepositoryExtCall()
        {
            abdatamodelsampleextramodel = new ABDataModelSampleModelExtra(false); //do not load ExtCalls here!
        }

        public GenericDataRepositoryExtCall(object callerRepository)
        {
            this.CallerRepository = callerRepository;
            abdatamodelsampleextramodel = new ABDataModelSampleModelExtra(false); //do not load ExtCalls here!
        }

        public string DataModelNameAttached
        {
            get { return "ABDataModelSampleModel"; }
        }

        public GenericDataModel.ExtCallAttachPoint[] EnabledAttachPoints
        {
            get
            {
                return new GenericDataModel.ExtCallAttachPoint[]
                {
                    GenericDataModel.ExtCallAttachPoint.AfterCanRemove,
                    GenericDataModel.ExtCallAttachPoint.AfterAdd,
                    GenericDataModel.ExtCallAttachPoint.AfterRemove,
                    GenericDataModel.ExtCallAttachPoint.BeforeRemove
                };
            }
        }

        public bool AfterCanAdd(object[] items, ref string[] errors)
        {
            throw new NotImplementedException();
        }

        public bool AfterCanUpdate(object[] items, ref string[] errors)
        {
            throw new NotImplementedException();
        }

        public bool AfterCanRemove(object[] items, ref string[] errors)
        {
            bool ret = true;

            if (CallerRepository.GetType().Name == "TagsRepository")
            {
                foreach (object item in items)
                {
                    int tags_id = (int)item.GetType().GetProperty("tags_id").GetValue(item, null);

                    if (abdatamodelsampleextramodel.TagsExtra.Any(r => r.tags_id == tags_id))
                    {
                        errors = errors.Concat(new string[] { "Foreing key on TagsExtra." }).ToArray();
                        ret = false;
                    }

                    if (abdatamodelsampleextramodel.TagsExtraDetached.Any(r => r.tags_id == tags_id))
                    {
                        errors = errors.Concat(new string[] { "Foreing key on TagsExtraDetached." }).ToArray();
                        ret = false;
                    }
                }
            }

            return ret;
        }

        public void BeforeAdd(object[] items)
        {
            throw new NotImplementedException();
        }

        public void AfterAdd(object[] items)
        {
            foreach (object item in items)
            {
                int tags_id = (int)item.GetType().GetProperty("tags_id").GetValue(item, null);
                string tags_name = (string)item.GetType().GetProperty("tags_name").GetValue(item, null);

                tagsextra _tagsextra = new tagsextra();
                _tagsextra.tags_id = tags_id;
                _tagsextra.tagsextra_info = tags_name;
                abdatamodelsampleextramodel.TagsExtra.Add(_tagsextra);

                tagsextradetached _tagsextradetached = new tagsextradetached();
                _tagsextradetached.tags_id = tags_id;
                _tagsextradetached.tagsextradetached_text = tags_name;
                abdatamodelsampleextramodel.TagsExtraDetached.Add(_tagsextradetached);
            }
        }

        public void BeforeUpdate(object[] items)
        {
            throw new NotImplementedException();
        }

        public void AfterUpdate(object[] items)
        {
            throw new NotImplementedException();
        }

        public void BeforeRemove(object[] items)
        {
            foreach (object item in items)
            {
                int tags_id = (int)item.GetType().GetProperty("tags_id").GetValue(item, null);

                abdatamodelsampleextramodel.TagsExtra.Remove(abdatamodelsampleextramodel.TagsExtra.List(r => r.tags_id == tags_id).ToArray());
            }
        }

        public void AfterRemove(object[] items)
        {
            foreach (object item in items)
            {
                int tags_id = (int)item.GetType().GetProperty("tags_id").GetValue(item, null);

                abdatamodelsampleextramodel.TagsExtraDetached.Remove(abdatamodelsampleextramodel.TagsExtraDetached.List(r => r.tags_id == tags_id).ToArray());
            }
        }

    }
}
