using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentMangementSystem
{
    internal class Instructor
    {


        public string instructorId { get; private set; }
        public string name { get;private set; }
        public string secialization { get;private set; }
        public Instructor( string name, string secialization)
        {
            this.instructorId = Convert.ToString(Guid.NewGuid()).Substring(0, 10); ;
            this.name = name;
            this.secialization = secialization;
        }
        public string PrintDetails()
        {
            return $"details for this instructor name is {this.name} and secialization is {this.secialization} ";
        }
    }
}
