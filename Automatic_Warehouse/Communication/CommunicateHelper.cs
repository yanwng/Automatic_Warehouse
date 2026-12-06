using S7.Net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Automatic_Warehouse.Communication
{
    public class CommunicateHelper
    {
        private static Plc plc ;

        public CommunicateHelper()
        {
            plc = new Plc(CpuType.S71500, "192.168.10.10", 0, 1); 
        }

        public static bool WriteSingleCoil( DataType type, string addr, bool value)

        {
            return true;
        }
    }
}
