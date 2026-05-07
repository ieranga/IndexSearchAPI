namespace IndexSearchAPI.Models
{
    public class IndexProperty
    {
        public long Id { get; set; }

        public string Name { get; set; }

        public int Type { get; set; }
        public int Length { get; set; }

        public bool IsMandatory { get; set; }
        public bool IsInherited { get; set; }
        public int Order { get; set; }

        public bool IsSuperIndex { get; set; }
        public int SuperIndexId { get; set; }


        public bool IsPredictionsEnabled { get; set; }

        public string SearchCriteria { get; set; }


        public bool IsTagEnable { get; set; }
    }
}
