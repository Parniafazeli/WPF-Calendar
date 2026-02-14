using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace eidproject.Models
{
    public class Events 
    {
        public int Id { get; set; }
        public String? Title { get; set; }
        public DateTime StartDateTimeUtc { get; set; }
        public int DurationMinutes { get; set; }
       

        

    }
}
