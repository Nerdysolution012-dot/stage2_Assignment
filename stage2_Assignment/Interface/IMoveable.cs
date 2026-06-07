using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace stage2_Assignment.Interface
{
    public interface IMoveable
    {

        int Speed { get; set; }

        void Move(int x, int y);
    }




}
