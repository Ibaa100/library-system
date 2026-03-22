using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem
{
    internal class StudentMember : Member
    {
        public StudentMember(int id, string name, string phone) : base(id, name, phone, 3)
        {
        }

        public override int GetMaxBorrowLimit()
        {
            return 3;
        }
    }
}
