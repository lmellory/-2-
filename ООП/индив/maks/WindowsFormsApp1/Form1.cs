using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
   public class sesion_recomendation
    {
     class rezsesion
        {
            public string subject;
            public int grade;
        }
        public class studentSesionTracker {
            public string studentName;
            public string group;
            private rezsesion[] result;
                int count; 
            public studentSesionTracker(string name, string groupName)
            {
                studentName = name;
                group = groupName;
                result = new rezsesion[10];
                count = 0;
            }
        }
    }
}
