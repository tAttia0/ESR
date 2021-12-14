using ICSharpCode.SharpZipLib.Core;
using ICSharpCode.SharpZipLib.Zip;
using System;
using System.Collections.Generic;
using System.IO;

namespace ESR.DAL.Reports.Context
{
    public class FileStreamModel
    {
        public Stream stream { get; set; }
        public string fileName { get; set; }
    }

    public class ZipFileBase
    {
        public FileStreamModel CreateZipFile(List<FileStreamModel> fileStreams, string ZipFileName)
        {
            Stream stream = new MemoryStream();
            ZipOutputStream zipStream = new ZipOutputStream(stream);
            zipStream.SetLevel(3);

            foreach (var fileItem in fileStreams)
            {
                int fileNumber = 0;

                //https://icsharpcode.github.io/SharpZipLib/help/api/ICSharpCode.SharpZipLib.Zip.ZipOutputStream.html
                ZipEntry entry = new ZipEntry(fileItem.fileName);
                zipStream.PutNextEntry(entry);
                entry.DateTime = DateTime.Now;

                var fileItemStream = new MemoryStream();
                fileItem.stream.CopyTo(fileItemStream);
                fileItemStream.Position = 0;
                StreamUtils.Copy(fileItemStream, zipStream, new byte[4096]);
                zipStream.CloseEntry();
                fileNumber++;
            }

            zipStream.IsStreamOwner = false;
            zipStream.Finish();
            zipStream.Close();
            stream.Position = 0;
            return new FileStreamModel() { stream = stream, fileName = ZipFileName + ".zip" };
        }

    }
}
