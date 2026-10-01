namespace Games.Core.Utils
{
    using System;
    using System.IO;
    using System.IO.Compression;
    using System.Text;

    public static class GzipStringHelper
    {
        /// <summary>
        /// Compresses a string into a Gzip-compressed Base64 string.
        /// </summary>
        public static string Compress(string input)
        {
            if (string.IsNullOrEmpty(input))
                return string.Empty;

            byte[] inputBytes = Encoding.UTF8.GetBytes(input);

            using (var outputStream = new MemoryStream())
            {
                // Wrap the output stream in a GZipStream for compression
                using (var gzipStream = new GZipStream(outputStream, CompressionMode.Compress, leaveOpen: true))
                {
                    gzipStream.Write(inputBytes, 0, inputBytes.Length);
                }

                // Convert compressed bytes to Base64 for safe text storage
                return Convert.ToBase64String(outputStream.ToArray());
            }
        }

        /// <summary>
        /// Decompresses a Gzip-compressed Base64 string back to the original string.
        /// </summary>
        public static string Decompress(string compressedBase64)
        {
            if (string.IsNullOrEmpty(compressedBase64))
                return string.Empty;

            byte[] compressedBytes;
            try
            {
                compressedBytes = Convert.FromBase64String(compressedBase64);
            }
            catch (FormatException)
            {
                throw new ArgumentException("Input is not a valid Base64 string.");
            }

            using (var inputStream = new MemoryStream(compressedBytes))
            using (var gzipStream = new GZipStream(inputStream, CompressionMode.Decompress))
            using (var outputStream = new MemoryStream())
            {
                gzipStream.CopyTo(outputStream);
                return Encoding.UTF8.GetString(outputStream.ToArray());
            }
        }
    }
}