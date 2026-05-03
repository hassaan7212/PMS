using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.BL
{
    internal class Punishment : reward
    {
        public int get_reward(int salary)
        {
            int bonus = Convert.ToInt32(salary * 0.5);
            salary = salary - bonus;
            return salary;
        }
        public void Display()
        {
           // Console.WriteLine("Display from C");
        }
    }
}
