using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Windows;
using System.Windows.Input;
using PDFLearningTool.Data;
using PDFLearningTool.Models;

namespace PDFLearningTool.ViewModels
{
    public class RelayCommand : ICommand
    {
        private Action<object> execute;
        private Predicate<object> canExecute;

        public RelayCommand(Action<object> execute, Predicate<object> canExecute = null)
        {
            this.execute = execute;
            this.canExecute = canExecute;
        }

        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        public bool CanExecute(object parameter) => canExecute == null || canExecute(parameter);
        public void Execute(object parameter) => execute(parameter);
    }

    public class PDFViewModel : INotifyPropertyChanged
    {
        private DatabaseManager _dbManager;
        private PDFDocument _currentDocument;
        private int _currentPage = 1;
        private string _noteContent = "";
        private ObservableCollection<Note> _notes;

        public ICommand OpenPDFCommand { get; }
        public ICommand AddNoteCommand { get; }
        public ICommand NextPageCommand { get; }
        public ICommand PreviousPageCommand { get; }
        public ICommand SaveProgressCommand { get; }
        public ICommand DeleteNoteCommand { get; }

        public PDFViewModel()
        {
            _dbManager = new DatabaseManager();
            _notes = new ObservableCollection<Note>();

            OpenPDFCommand = new RelayCommand(OpenPDF);
            AddNoteCommand = new RelayCommand(AddNote);
            NextPageCommand = new RelayCommand(NextPage);
            PreviousPageCommand = new RelayCommand(PreviousPage);
            SaveProgressCommand = new RelayCommand(SaveProgress);
            DeleteNoteCommand = new RelayCommand(DeleteNote);

            LoadLastDocument();
        }

        public int CurrentPage
        {
            get => _currentPage;
            set
            {
                if (_currentPage != value)
                {
                    _currentPage = value;
                    OnPropertyChanged(nameof(CurrentPage));
                    LoadNotesForPage();
                }
            }
        }

        public string NoteContent
        {
            get => _noteContent;
            set
            {
                if (_noteContent != value)
                {
                    _noteContent = value;
                    OnPropertyChanged(nameof(NoteContent));
                }
            }
        }

        public ObservableCollection<Note> Notes
        {
            get => _notes;
            set
            {
                if (_notes != value)
                {
                    _notes = value;
                    OnPropertyChanged(nameof(Notes));
                }
            }
        }

        public string DocumentInfo
        {
            get => _currentDocument != null 
                ? $"{Path.GetFileName(_currentDocument.FilePath)} - Trang {CurrentPage}/{_currentDocument.TotalPages}"
                : "Chưa mở file PDF";
        }

        private void OpenPDF(object parameter)
        {
            var openFileDialog = new Microsoft.Win32.OpenFileDialog();
            openFileDialog.Filter = "PDF files (*.pdf)|*.pdf";

            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    var filePath = openFileDialog.FileName;
                    _currentDocument = new PDFDocument
                    {
                        FileName = Path.GetFileName(filePath),
                        FilePath = filePath,
                        OpenedAt = DateTime.Now,
                        CurrentPage = 1,
                        TotalPages = GetPDFPageCount(filePath)
                    };

                    _dbManager.SaveDocument(_currentDocument);
                    CurrentPage = 1;
                    LoadNotesForPage();
                    OnPropertyChanged(nameof(DocumentInfo));
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi: {ex.Message}", "Mở PDF thất bại");
                }
            }
        }

        private int GetPDFPageCount(string filePath)
        {
            try
            {
                var document = PdfSharp.Pdf.IO.PdfReader.Open(filePath, PdfSharp.Pdf.IO.PdfDocumentOpenMode.InformationOnly);
                return document.PageCount;
            }
            catch
            {
                return 1;
            }
        }

        private void AddNote(object parameter)
        {
            if (string.IsNullOrWhiteSpace(NoteContent) || _currentDocument == null)
                return;

            var note = new Note
            {
                PageNumber = CurrentPage,
                Content = NoteContent,
                CreatedAt = DateTime.Now,
                IsHighlight = false
            };

            _dbManager.SaveNote(note);
            Notes.Add(note);
            NoteContent = "";
        }

        private void NextPage(object parameter)
        {
            if (_currentDocument != null && CurrentPage < _currentDocument.TotalPages)
            {
                CurrentPage++;
            }
        }

        private void PreviousPage(object parameter)
        {
            if (CurrentPage > 1)
            {
                CurrentPage--;
            }
        }

        private void SaveProgress(object parameter)
        {
            if (_currentDocument != null)
            {
                _dbManager.UpdateDocumentPage(CurrentPage);
                MessageBox.Show($"Lưu tiến độ trang {CurrentPage} thành công!", "Thành công");
            }
        }

        private void DeleteNote(object parameter)
        {
            if (parameter is Note note)
            {
                _dbManager.DeleteNote(note.Id);
                Notes.Remove(note);
            }
        }

        private void LoadNotesForPage()
        {
            if (_currentDocument == null) return;
            var pageNotes = _dbManager.GetNotesByPage(CurrentPage);
            Notes = new ObservableCollection<Note>(pageNotes);
        }

        private void LoadLastDocument()
        {
            var lastDoc = _dbManager.GetLastDocument();
            if (lastDoc != null)
            {
                _currentDocument = lastDoc;
                CurrentPage = lastDoc.CurrentPage;
                LoadNotesForPage();
                OnPropertyChanged(nameof(DocumentInfo));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}