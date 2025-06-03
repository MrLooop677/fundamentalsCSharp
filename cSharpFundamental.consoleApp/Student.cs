using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cSharpFundamental.consoleApp
{
    internal class Student
    {
        public Student(string name , string phone,string address) { 
            this.Name = name;
            this.Phone = phone;
            this.Address = address;
                }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        //this prop to read only
        public string tail { get; }
        private string _age;
        public string Age
        {
            get {
                return _age;
            }
            set {
                _age = value;
            }
        } 
    
    }
}
