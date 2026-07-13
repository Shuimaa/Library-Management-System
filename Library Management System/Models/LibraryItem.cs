using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_Management_System.Models
{
    internal abstract class LibraryItem
    {
        public int id;
        public string Title;
        public DateTime AddedDate { get; set; }
        public abstract string GetInfo();
    }
}
