using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace inheritance
{ 
    class branch
    {
        int bid;
        string branchname;
        string baddresss;

        public branch(int bid, string branchname, string baddresss)
        {
            this.bid = bid;
            this.branchname = branchname;
            this.baddresss = baddresss;
        }
        public void branchdisplay()
        {
            Console.WriteLine("branch is is"+bid);
            Console.WriteLine("branch name is"+branchname);
            Console.WriteLine("branch address is"+baddresss);
        }
    }
    class student:branch
    {
        int sid;
        string sname;
        string scollage;

        public student(int sid, string sname, string scollage): base(25,"praveen collage","USA")
        {
            this.sid = sid;
            this.sname = sname;
            this.scollage = scollage;
        }
        public void studentdisplay()
        {
            Console.WriteLine("student id is"+sid);
            Console.WriteLine("student name is"+sname);
            Console.WriteLine("student collage is"+scollage);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            student obj = new student(25,"james","hackers");
            obj.studentdisplay();
        }
    }
}
