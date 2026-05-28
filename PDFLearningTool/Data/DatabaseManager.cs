using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using Dapper;
using PDFLearningTool.Models;

namespace PDFLearningTool.Data
{
    public class DatabaseManager
    {
        private const string ConnectionString = "Data Source=learning_data.db;Version=3;";

        public DatabaseManager()
        {
            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            using (var connection = new SQLiteConnection(ConnectionString))
            {
                connection.Open();

                connection.Execute(@"
                    CREATE TABLE IF NOT EXISTS PDFDocuments (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        FileName TEXT NOT NULL,
                        FilePath TEXT NOT NULL,
                        OpenedAt DATETIME,
                        CurrentPage INTEGER,
                        TotalPages INTEGER
                    )
                ");

                connection.Execute(@"
                    CREATE TABLE IF NOT EXISTS Notes (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        PageNumber INTEGER NOT NULL,
                        Content TEXT,
                        CreatedAt DATETIME,
                        HighlightText TEXT,
                        IsHighlight BOOLEAN
                    )
                ");

                connection.Close();
            }
        }

        public void SaveNote(Note note)
        {
            using (var connection = new SQLiteConnection(ConnectionString))
            {
                connection.Open();
                connection.Execute(@"
                    INSERT INTO Notes (PageNumber, Content, CreatedAt, HighlightText, IsHighlight)
                    VALUES (@PageNumber, @Content, @CreatedAt, @HighlightText, @IsHighlight)",
                    note);
                connection.Close();
            }
        }

        public List<Note> GetNotesByPage(int pageNumber)
        {
            using (var connection = new SQLiteConnection(ConnectionString))
            {
                connection.Open();
                var notes = connection.Query<Note>(
                    "SELECT * FROM Notes WHERE PageNumber = @PageNumber ORDER BY CreatedAt DESC",
                    new { PageNumber = pageNumber }).ToList();
                connection.Close();
                return notes;
            }
        }

        public void SaveDocument(PDFDocument doc)
        {
            using (var connection = new SQLiteConnection(ConnectionString))
            {
                connection.Open();
                connection.Execute(@"
                    INSERT INTO PDFDocuments (FileName, FilePath, OpenedAt, CurrentPage, TotalPages)
                    VALUES (@FileName, @FilePath, @OpenedAt, @CurrentPage, @TotalPages)",
                    doc);
                connection.Close();
            }
        }

        public void UpdateDocumentPage(int pageNumber)
        {
            using (var connection = new SQLiteConnection(ConnectionString))
            {
                connection.Open();
                connection.Execute(
                    "UPDATE PDFDocuments SET CurrentPage = @CurrentPage WHERE Id = 1",
                    new { CurrentPage = pageNumber });
                connection.Close();
            }
        }

        public PDFDocument GetLastDocument()
        {
            using (var connection = new SQLiteConnection(ConnectionString))
            {
                connection.Open();
                var doc = connection.QueryFirstOrDefault<PDFDocument>(
                    "SELECT * FROM PDFDocuments ORDER BY OpenedAt DESC LIMIT 1");
                connection.Close();
                return doc;
            }
        }

        public List<Note> GetAllNotes()
        {
            using (var connection = new SQLiteConnection(ConnectionString))
            {
                connection.Open();
                var notes = connection.Query<Note>("SELECT * FROM Notes ORDER BY CreatedAt DESC").ToList();
                connection.Close();
                return notes;
            }
        }

        public void DeleteNote(int noteId)
        {
            using (var connection = new SQLiteConnection(ConnectionString))
            {
                connection.Open();
                connection.Execute("DELETE FROM Notes WHERE Id = @Id", new { Id = noteId });
                connection.Close();
            }
        }
    }
}