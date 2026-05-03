using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PMS.DL;


namespace PMS.BL
{
    internal class bl
    {
        public string name;
        public string cnic;
        public string phone;
        public string email;
        public string quali;
        public int salary;
        public string rank;
        public string serv_dur;
        public string task;
        public DateTime start_time;
        public DateTime end_time;
        public string status;
        public bl()
        {

        }
        public bl(string name, string cnic, string phone)
        {
            this.name = name;
            this.cnic = cnic;
            this.phone = phone;
        }
        public bl(string name, string cnic, string phone, string email, string quali)
        {
            this.name = name;
            this.cnic = cnic;
            this.phone = phone;
            this.email = email;
            this.quali = quali;
        }
        public bl(string name,string cnic)
        {
            this.name = name;
            this.cnic = cnic;       
        }

        public string File_name;
        public DateTime Submit_date;

    }
}
