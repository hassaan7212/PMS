using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PMS.DL;

namespace PMS.BL
{
    class reward : I_promotion
    {
        public DateTime end_time;
        public DateTime submit_time;
        public bool check_date(DateTime end,DateTime submit)
        {
            if(end >= submit)
            {
                return true;
                //MessageBox.Show("Good");
            }
            return false;
        }
        public int get_reward(int salary)
        {
            int bonus = Convert.ToInt32(salary * 0.5);
            salary = salary + bonus ;
            return salary;
        }
        //public override void chose()
        //{

        //}
        
    }
}
