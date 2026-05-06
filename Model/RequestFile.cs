using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaleService.Model
{
    public class RequestFile
    {
        public string FileName { get; set; }
        public string FileExtention { get; set; }
        public long FileSize { get; set; }
        public DateTime LastWriteTime { get; set; }
        public string FileServerKey { get; set; }

        public string LocalFilePath { get; set; }
    }
}
