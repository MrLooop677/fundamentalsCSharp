using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MazeGameProject
{
    internal interface IMazeObject
    {
        char Icon { get;  } // The Shape of Maze object 
        bool IsSolid { get;  } // Movement Block
    }
}
