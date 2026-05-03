using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.BL
{
    interface I_promotion
    {
        int get_reward(int salary);
        bool check_date(DateTime end, DateTime submit);
        //virtual void chose();
    }
}
