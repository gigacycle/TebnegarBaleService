using System.IO;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Bale.Bot
{
    [JsonObject(MemberSerialization.OptIn, NamingStrategyType = typeof(SnakeCaseNamingStrategy))]
    [JsonConverter(typeof(InputFileConverter))]
    public class InputFileStream : IInputFile
    {
        public FileType FileType { get; }

        //
        // Summary:
        //     File content to upload
        public Stream Content { get; }

        //
        // Summary:
        //     Name of a file to upload using multipart/form-data
        public string FileName { get; set; }

        //
        // Summary:
        //     Constructs an Telegram.Bot.Types.InputFiles.InputFileStream with a given Telegram.Bot.Types.InputFiles.InputFileStream.FileType
        protected InputFileStream(FileType fileType)
        {
            FileType = fileType;
        }

        //
        // Summary:
        //     Constructs an Telegram.Bot.Types.InputFiles.InputFileStream from a System.IO.Stream
        //     and a file name
        //
        // Parameters:
        //   content:
        //     A System.IO.Stream containing a file to send
        //
        //   fileName:
        //     A name of the file
        public InputFileStream(Stream content, string fileName = null)
        {
            Content = content;
            FileName = fileName;
            FileType = FileType.Stream;
        }

        //
        // Summary:
        //     Constructs an Telegram.Bot.Types.InputFiles.InputFileStream from a System.IO.Stream
        //
        //
        // Parameters:
        //   stream:
        //     A System.IO.Stream containing a file to send
        [return: NotNullIfNotNull("stream")]
        public static implicit operator InputFileStream(Stream stream)
        {
            if (stream != null)
            {
                return new InputFileStream(stream);
            }

            return null;
        }
    }
}