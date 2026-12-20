using System.Collections.Generic;
using DAL;
using Entities;

namespace BL
{
    public class LibraryBookBL
    {
        private readonly LibraryBookDAL _dal = new();

        public List<LibraryBook> GetAll()
        {
            return _dal.GetAll();
        }

        public void AddNew(LibraryBook book)
        {
            _dal.AddNew(book);
        }
    }
}