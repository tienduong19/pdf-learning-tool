using System;
using System.Collections.ObjectModel;

namespace PDFLearningTool.Models
{
    public class PDFDocument
    {
        public int Id { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public DateTime OpenedAt { get; set; }
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public ObservableCollection<Note> Notes { get; set; } = new ObservableCollection<Note>();
    }
}