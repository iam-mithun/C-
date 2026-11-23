using System;
using System.Collections.Generic;
using System.Text;

namespace UML_task
{
    public class Book
    {
        private string title;
        private string author;
        private bool isAvailable;
        private string isbn;

        public Book(string title, string author, bool isAvailable, string isbn)
        {
            this.title = title;
            this.author = author;
            this.isAvailable = isAvailable;
            this.isbn = isbn;
        }

        public string getTitle()
        {
            return "Title: " + title;
        }

        public void setTitle(string title)
        {
            this.title = title;
        }

        public string getAuthor()
        {
            return "Author: " + author;
        }

        public void setAuthor(string author)
        {
            this.author = author;
        }

        public string getIsbn()
        {
            return "ISBN: " + isbn;
        }

        public void setIsbn(string isbn)
        {
            this.isbn = isbn;
        }

        public bool getIsAvailable()
        {
            return isAvailable;
        }

        public void setIsAvailable(bool isAvailable)
        {
            this.isAvailable = isAvailable;
        }

        public override string ToString()
        {
            return "Book {" + getTitle() + ", " + getAuthor() + ", " + getIsbn() + "Available: " + getIsAvailable() + "}";
        }
    }

    public class BookNew
    {
        private string Title { get; set; }
        private string Author { get; set; }
        private string isbn { get; set; }
        private bool isAvailable { get; set; }

        public BookNew(string title, string author, string isbn, bool isAvailable) 
        {
            this.Title = title;
            this.Author = author;
            this.isbn = isbn;
            this.isAvailable = isAvailable;
        }

        public override string ToString()
        {
            return "Book { Title: " + Title + ", Author: " + Author + ", ISBN: " + isbn + ". Available: " + isAvailable; 
        }

    }
}

