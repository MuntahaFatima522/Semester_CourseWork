using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App
{
    internal class Borrowed
    {
        Program progObj = new Program();
        public Borrowed()
        {

        }
        public Borrowed(string sname,string bname,string copies)
        {
            studentName = sname;
            bookName = bname;
            bookCopies = int.Parse(copies);
        }
        public string studentName;
        public string bookName;
        public int bookCopies;
        public void ReadStudentBookData(List<Borrowed> borrow)
        {
            string record;
            using (StreamReader bookFile = new StreamReader("StudentBook.txt"))
            {
                while ((record = bookFile.ReadLine()) != null)
                {
                    Borrowed book = new Borrowed(
                        progObj.getField(record, 1),
                        progObj.getField(record, 2),
                        progObj.getField(record,3)
                        );
                    borrow.Add(book);
                }
            }
        }
    }

}
