using Automatic_Warehouse.Models;
using Prism.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Automatic_Warehouse.AuxiliaryClass
{
    public class InputQueueEvent:PubSubEvent<Queue<CellDetail>>
    {
    }
}
