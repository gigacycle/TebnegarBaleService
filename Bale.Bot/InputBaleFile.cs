using System.IO;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Bale.Bot
{
    [JsonObject(MemberSerialization.OptIn, NamingStrategyType = typeof(SnakeCaseNamingStrategy))]
    [JsonConverter(typeof(InputFileConverter))]
    public class InputBaleFile : InputFileStream
    {
        //
        // Summary:
        //     Id of a file that exists on Telegram servers
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string FileId { get; private protected set; }

        //
        // Summary:
        //     Constructs an Telegram.Bot.Types.InputFiles.InputBaleFile with a Telegram.Bot.Types.Enums.FileType
        protected InputBaleFile(FileType fileType)
            : base(fileType)
        {
        }

        //
        // Summary:
        //     Constructs an Telegram.Bot.Types.InputFiles.InputBaleFile from a System.IO.Stream
        //     and a file name
        //
        // Parameters:
        //   content:
        //     A System.IO.Stream containing a file to send
        //
        //   fileName:
        //     A name of the file
        public InputBaleFile(Stream content, string fileName = null)
            : base(content, fileName)
        {
        }

        //
        // Summary:
        //     Constructs an Telegram.Bot.Types.InputFiles.InputBaleFile with a fileId
        //
        // Parameters:
        //   fileId:
        //     A file identifier
        public InputBaleFile(string fileId)
            : base(FileType.Id)
        {
            FileId = fileId;
        }

        //
        // Summary:
        //     Constructs an Telegram.Bot.Types.InputFiles.InputBaleFile from a System.IO.Stream
        //
        //
        // Parameters:
        //   stream:
        //     A System.IO.Stream containing a file to send
        [return: NotNullIfNotNull("stream")]
        public static implicit operator InputBaleFile(Stream stream)
        {
            if (stream != null)
            {
                return new InputBaleFile(stream);
            }

            return null;
        }

        //
        // Summary:
        //     Constructs an Telegram.Bot.Types.InputFiles.InputBaleFile with a fileId
        //
        // Parameters:
        //   fileId:
        //     A file identifier
        [return: NotNullIfNotNull("fileId")]
        public static implicit operator InputBaleFile(string fileId)
        {
            if (fileId != null)
            {
                return new InputBaleFile(fileId);
            }

            return null;
        }
    }
}
