using System;

namespace PDFLearningTool.Models
{
    public class Note
    {
        public int Id { get; set; }
        public int PageNumber { get; set; }
        public string Content { get; set; }
        public DateTime CreatedAt { get; set; }
        public string HighlightText { get; set; }
        public bool IsHighlight { get; set; }
    }
}