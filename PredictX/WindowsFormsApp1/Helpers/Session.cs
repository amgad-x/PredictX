using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WindowsFormsApp1.Helpers;

namespace WindowsFormsApp1.Helpers
{
    public static class Session
    {
        public static Models.User CurrentUser { get; set; }
    }
}
