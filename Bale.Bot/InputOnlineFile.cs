using System;
using System.IO;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Bale.Bot
{
    [JsonObject(MemberSerialization.OptIn, NamingStrategyType = typeof(SnakeCaseNamingStrategy))]
    [JsonConverter(typeof(InputFileConverter))]
    public class InputOnlineFile : InputBaleFile
    {
        //
        // Summary:
        //     HTTP URL for Bale to get a file from the Internet
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string Url { get; }

        //
        // Summary:
        //     Constructs an Bale.Bot.Types.InputFiles.InputOnlineFile from a System.IO.Stream
        //     and a file name
        //
        // Parameters:
        //   content:
        //     A System.IO.Stream containing a file to send
        //
        //   fileName:
        //     A name of the file
        public InputOnlineFile(Stream content, string fileName = null)
            : base(content, fileName)
        {
        }

        //
        // Summary:
        //     Constructs an Bale.Bot.Types.InputFiles.InputOnlineFile from a string containing
        //     a uri or file id
        //
        // Parameters:
        //   value:
        //     A System.String containing a url or file_id
        public InputOnlineFile(string value)
            : base(DetectFileType(value, out var isUrl))
        {
            if (isUrl)
            {
                Url = value;
            }
            else
            {
                base.FileId = value;
            }
        }

        //
        // Summary:
        //     Constructs an Bale.Bot.Types.InputFiles.InputOnlineFile from a System.Uri
        //
        //
        // Parameters:
        //   url:
        //     A System.Uri pointing to a file
        public InputOnlineFile(Uri url)
            : base(FileType.Url)
        {
            if (url == null) { throw new ArgumentNullException("url"); }
            Url = url.AbsoluteUri == null ? throw new ArgumentNullException("url") : url.AbsoluteUri;
        }

        //
        // Summary:
        //     Constructs an Bale.Bot.Types.InputFiles.InputOnlineFile from a System.IO.Stream
        //
        //
        // Parameters:
        //   stream:
        //     A System.IO.Stream containing a file to send
        public static implicit operator InputOnlineFile(Stream stream)
        {
            if (stream != null)
            {
                return new InputOnlineFile(stream);
            }

            return null;
        }

        //
        // Summary:
        //     Constructs an Bale.Bot.Types.InputFiles.InputOnlineFile from a string containing
        //     a uri or file id
        //
        // Parameters:
        //   value:
        //     A System.String containing a url or file_id
        [return: NotNullIfNotNull("value")]
        public static implicit operator InputOnlineFile(string value)
        {
            if (value != null)
            {
                return new InputOnlineFile(value);
            }

            return null;
        }

        private static FileType DetectFileType(string value, out bool isUrl)
        {
            if (Uri.TryCreate(value, UriKind.Absolute, out var _))
            {
                isUrl = true;
                return FileType.Url;
            }

            isUrl = false;
            return FileType.Id;
        }
    }
}
