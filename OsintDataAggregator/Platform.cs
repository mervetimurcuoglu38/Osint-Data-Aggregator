using System;
using System.Collections.Generic;
using System.Text;

namespace OsintDataAggregator
{
    internal class Platform
    {
        public string Ad { get; set; }
        public string UrlFormat { get; set; }

        public Platform(string ad,string urlFormat)
        {
            Ad = ad;
            UrlFormat = urlFormat;

        
        }




    }
}
