using System.IO;

namespace UmranDeviceTransfer.Core.Extensions
{
    public static class StreamExtensions
    {
        public static byte[] ReadAllAsByteArray2(this Stream stream)
        {
            byte[] bytes;
            using (var binaryReader = new BinaryReader(stream))
            {
                bytes = binaryReader.ReadBytes((int)stream.Length);
            }
            return bytes;
        }
    }
}
