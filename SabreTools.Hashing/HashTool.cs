using System.Collections.Generic;
using System.IO;
#if NET40_OR_GREATER || NETCOREAPP || NETSTANDARD2_0_OR_GREATER
using System.Threading.Tasks;
#endif

namespace SabreTools.Hashing
{
    /// <summary>
    /// Provides static hashing methods
    /// </summary>
    public static class HashTool
    {
        #region Standard Hashes

        /// <summary>
        /// Get CRC-32, MD5, and SHA-1 hashes from an input file path
        /// </summary>
        /// <param name="filename">Path to the input file</param>
        /// <param name="size">Calculated file size on success, -1 on error</param>
        /// <param name="crc32">CRC-32 for the input file</param>
        /// <param name="md5">MD5 for the input file</param>
        /// <param name="sha1">SHA-1 for the input file</param>
        /// <returns>True if hashing was successful, false otherwise</returns>
        public static bool GetStandardHashes(string filename, out long size, out string? crc32, out string? md5, out string? sha1)
        {
            // Set all initial values
            crc32 = null; md5 = null; sha1 = null;

            // Get all file hashes
            var fileHashes = GetFileHashesAndSize(filename, HashType.StandardHashes, out size);
            if (fileHashes is null)
                return false;

            // Assign the file hashes and return
            _ = fileHashes.TryGetValue(HashType.CRC32, out crc32);
            _ = fileHashes.TryGetValue(HashType.MD5, out md5);
            _ = fileHashes.TryGetValue(HashType.SHA1, out sha1);
            return true;
        }

        /// <summary>
        /// Get CRC-32, MD5, and SHA-1 hashes from an input byte array
        /// </summary>
        /// <param name="array">Input byte array</param>
        /// <param name="size">Calculated file size on success, -1 on error</param>
        /// <param name="crc32">CRC-32 for the input file</param>
        /// <param name="md5">MD5 for the input file</param>
        /// <param name="sha1">SHA-1 for the input file</param>
        /// <returns>True if hashing was successful, false otherwise</returns>
        public static bool GetStandardHashes(byte[] array, out long size, out string? crc32, out string? md5, out string? sha1)
        {
            // Set all initial values
            crc32 = null; md5 = null; sha1 = null;

            // Get all file hashes
            var fileHashes = GetByteArrayHashesAndSize(array, HashType.StandardHashes, out size);
            if (fileHashes is null)
                return false;

            // Assign the file hashes and return
            _ = fileHashes.TryGetValue(HashType.CRC32, out crc32);
            _ = fileHashes.TryGetValue(HashType.MD5, out md5);
            _ = fileHashes.TryGetValue(HashType.SHA1, out sha1);
            return true;
        }

        /// <summary>
        /// Get CRC-32, MD5, and SHA-1 hashes from an input stream
        /// </summary>
        /// <param name="stream">Input stream</param>
        /// <param name="size">Calculated file size on success, -1 on error</param>
        /// <param name="crc32">CRC-32 for the input file</param>
        /// <param name="md5">MD5 for the input file</param>
        /// <param name="sha1">SHA-1 for the input file</param>
        /// <returns>True if hashing was successful, false otherwise</returns>
        public static bool GetStandardHashes(Stream stream, out long size, out string? crc32, out string? md5, out string? sha1)
        {
            // Set all initial values
            crc32 = null; md5 = null; sha1 = null;

            // Get all file hashes
            var fileHashes = GetStreamHashesAndSize(stream, HashType.StandardHashes, out size);
            if (fileHashes is null)
                return false;

            // Assign the file hashes and return
            _ = fileHashes.TryGetValue(HashType.CRC32, out crc32);
            _ = fileHashes.TryGetValue(HashType.MD5, out md5);
            _ = fileHashes.TryGetValue(HashType.SHA1, out sha1);
            return true;
        }

        #endregion

        #region File Hashes Without Size

        /// <summary>
        /// Get hashes from an input file path
        /// </summary>
        /// <param name="filename">Path to the input file</param>
        /// <returns>Dictionary containing hashes on success, null on error</returns>
        public static Dictionary<HashType, string?>? GetFileHashes(string filename)
            => GetFileHashesAndSize(filename, out _);

        /// <summary>
        /// Get hashes from an input file path
        /// </summary>
        /// <param name="filename">Path to the input file</param>
        /// <returns>Dictionary containing hashes on success, null on error</returns>
        public static Dictionary<HashType, byte[]?>? GetFileHashArrays(string filename)
            => GetFileHashArraysAndSize(filename, out _);

        /// <summary>
        /// Get a hash from an input file path
        /// </summary>
        /// <param name="filename">Path to the input file</param>
        /// <param name="hashType">Hash type to get from the file</param>
        /// <returns>Hash on success, null on error</returns>
        public static string? GetFileHash(string filename, HashType hashType)
            => GetFileHashAndSize(filename, hashType, out _);

        /// <summary>
        /// Get a hash from an input file path
        /// </summary>
        /// <param name="filename">Path to the input file</param>
        /// <param name="hashType">Hash type to get from the file</param>
        /// <returns>Hash on success, null on error</returns>
        public static byte[]? GetFileHashArray(string filename, HashType hashType)
            => GetFileHashArrayAndSize(filename, hashType, out _);

        /// <summary>
        /// Get hashes from an input file path
        /// </summary>
        /// <param name="filename">Path to the input file</param>
        /// <param name="hashTypes">Array of hash types to get from the file</param>
        /// <returns>Dictionary containing hashes on success, null on error</returns>
        public static Dictionary<HashType, string?>? GetFileHashes(string filename, HashType[] hashTypes)
            => GetFileHashesAndSize(filename, hashTypes, out _);

        /// <summary>
        /// Get hashes from an input file path
        /// </summary>
        /// <param name="filename">Path to the input file</param>
        /// <param name="hashTypes">Array of hash types to get from the file</param>
        /// <returns>Dictionary containing hashes on success, null on error</returns>
        public static Dictionary<HashType, byte[]?>? GetFileHashArrays(string filename, HashType[] hashTypes)
            => GetFileHashArraysAndSize(filename, hashTypes, out _);

        #endregion

        #region File Hashes With Size

        /// <summary>
        /// Get hashes and size from an input file path
        /// </summary>
        /// <param name="filename">Path to the input file</param>
        /// <param name="size">Amount of bytes read during hashing</param>
        /// <returns>Dictionary containing hashes on success, null on error</returns>
        public static Dictionary<HashType, string?>? GetFileHashesAndSize(string filename, out long size)
            => GetFileHashesAndSize(filename, HashType.AllHashes, out size);

        /// <summary>
        /// Get hashes and size from an input file path
        /// </summary>
        /// <param name="filename">Path to the input file</param>
        /// <param name="size">Amount of bytes read during hashing</param>
        /// <returns>Dictionary containing hashes on success, null on error</returns>
        public static Dictionary<HashType, byte[]?>? GetFileHashArraysAndSize(string filename, out long size)
            => GetFileHashArraysAndSize(filename, HashType.AllHashes, out size);

        /// <summary>
        /// Get a hash and size from an input file path
        /// </summary>
        /// <param name="filename">Path to the input file</param>
        /// <param name="hashType">Hash type to get from the file</param>
        /// <param name="size">Amount of bytes read during hashing</param>
        /// <returns>Hash and size on success, null on error</returns>
        public static string? GetFileHashAndSize(string filename, HashType hashType, out long size)
        {
            var hashes = GetFileHashesAndSize(filename, [hashType], out size);
            if (hashes is null)
                return null;

            _ = hashes.TryGetValue(hashType, out string? hash);
            return hash;
        }

        /// <summary>
        /// Get a hash and size from an input file path
        /// </summary>
        /// <param name="filename">Path to the input file</param>
        /// <param name="hashType">Hash type to get from the file</param>
        /// <param name="size">Amount of bytes read during hashing</param>
        /// <returns>Hash and size on success, null on error</returns>
        public static byte[]? GetFileHashArrayAndSize(string filename, HashType hashType, out long size)
        {
            var hashes = GetFileHashArraysAndSize(filename, [hashType], out size);
            if (hashes is null)
                return null;

            _ = hashes.TryGetValue(hashType, out byte[]? hash);
            return hash;
        }

        /// <summary>
        /// Get hashes and size from an input file path
        /// </summary>
        /// <param name="filename">Path to the input file</param>
        /// <param name="hashTypes">Array of hash types to get from the file</param>
        /// <param name="size">Amount of bytes read during hashing</param>
        /// <returns>Dictionary containing hashes on success, null on error</returns>
        public static Dictionary<HashType, string?>? GetFileHashesAndSize(string filename, HashType[] hashTypes, out long size)
        {
            // If the file doesn't exist, we can't do anything
            if (!File.Exists(filename))
            {
                size = -1;
                return null;
            }

            // Open the input file
            using var input = File.OpenRead(filename);

            // Return the hashes from the stream
            return GetStreamHashesAndSize(input, hashTypes, out size);
        }

        /// <summary>
        /// Get hashes and size from an input file path
        /// </summary>
        /// <param name="filename">Path to the input file</param>
        /// <param name="hashTypes">Array of hash types to get from the file</param>
        /// <param name="size">Amount of bytes read during hashing</param>
        /// <returns>Dictionary containing hashes on success, null on error</returns>
        public static Dictionary<HashType, byte[]?>? GetFileHashArraysAndSize(string filename, HashType[] hashTypes, out long size)
        {
            // If the file doesn't exist, we can't do anything
            if (!File.Exists(filename))
            {
                size = -1;
                return null;
            }

            // Open the input file
            using var input = File.OpenRead(filename);

            // Return the hashes from the stream
            return GetStreamHashArraysAndSize(input, hashTypes, out size);
        }

        #endregion

        #region Byte Array Hashes Without Size

        /// <summary>
        /// Get hashes from an input byte array
        /// </summary>
        /// <param name="input">Byte array to hash</param>
        /// <returns>Dictionary containing hashes on success, null on error</returns>
        public static Dictionary<HashType, string?>? GetByteArrayHashes(byte[] input)
            => GetByteArrayHashesAndSize(input, out _);

        /// <summary>
        /// Get hashes from an input byte array
        /// </summary>
        /// <param name="input">Byte array to hash</param>
        /// <returns>Dictionary containing hashes on success, null on error</returns>
        public static Dictionary<HashType, byte[]?>? GetByteArrayHashArrays(byte[] input)
            => GetByteArrayHashArraysAndSize(input, out _);

        /// <summary>
        /// Get a hash from an input byte array
        /// </summary>
        /// <param name="input">Byte array to hash</param>
        /// <param name="hashType">Hash type to get from the file</param>
        /// <returns>Hash on success, null on error</returns>
        public static string? GetByteArrayHash(byte[] input, HashType hashType)
            => GetByteArrayHashAndSize(input, hashType, out _);

        /// <summary>
        /// Get a hash from an input byte array
        /// </summary>
        /// <param name="input">Byte array to hash</param>
        /// <param name="hashType">Hash type to get from the file</param>
        /// <returns>Hash on success, null on error</returns>
        public static byte[]? GetByteArrayHashArray(byte[] input, HashType hashType)
            => GetByteArrayHashArrayAndSize(input, hashType, out _);

        /// <summary>
        /// Get hashes from an input byte array
        /// </summary>
        /// <param name="input">Byte array to hash</param>
        /// <param name="hashTypes">Array of hash types to get from the file</param>
        /// <returns>Dictionary containing hashes on success, null on error</returns>
        public static Dictionary<HashType, string?>? GetByteArrayHashes(byte[] input, HashType[] hashTypes)
            => GetByteArrayHashesAndSize(input, hashTypes, out _);

        /// <summary>
        /// Get hashes from an input byte array
        /// </summary>
        /// <param name="input">Byte array to hash</param>
        /// <param name="hashTypes">Array of hash types to get from the file</param>
        /// <returns>Dictionary containing hashes on success, null on error</returns>
        public static Dictionary<HashType, byte[]?>? GetByteArrayHashArrays(byte[] input, HashType[] hashTypes)
            => GetByteArrayHashArraysAndSize(input, hashTypes, out _);

        #endregion

        #region Byte Array Hashes With Size

        /// <summary>
        /// Get hashes from an input byte array
        /// </summary>
        /// <param name="input">Byte array to hash</param>
        /// <param name="size">Amount of bytes read during hashing</param>
        /// <returns>Dictionary containing hashes on success, null on error</returns>
        public static Dictionary<HashType, string?>? GetByteArrayHashesAndSize(byte[] input, out long size)
            => GetStreamHashesAndSize(new MemoryStream(input), HashType.AllHashes, out size);

        /// <summary>
        /// Get hashes from an input byte array
        /// </summary>
        /// <param name="input">Byte array to hash</param>
        /// <param name="size">Amount of bytes read during hashing</param>
        /// <returns>Dictionary containing hashes on success, null on error</returns>
        public static Dictionary<HashType, byte[]?>? GetByteArrayHashArraysAndSize(byte[] input, out long size)
            => GetStreamHashArraysAndSize(new MemoryStream(input), HashType.AllHashes, out size);

        /// <summary>
        /// Get a hash from an input byte array
        /// </summary>
        /// <param name="input">Byte array to hash</param>
        /// <param name="hashType">Hash type to get from the file</param>
        /// <param name="size">Amount of bytes read during hashing</param>
        /// <returns>Hash on success, null on error</returns>
        public static string? GetByteArrayHashAndSize(byte[] input, HashType hashType, out long size)
        {
            var hashes = GetStreamHashesAndSize(new MemoryStream(input), [hashType], out size);
            if (hashes is null)
                return null;

            _ = hashes.TryGetValue(hashType, out string? hash);
            return hash;
        }

        /// <summary>
        /// Get a hash from an input byte array
        /// </summary>
        /// <param name="input">Byte array to hash</param>
        /// <param name="hashType">Hash type to get from the file</param>
        /// <param name="size">Amount of bytes read during hashing</param>
        /// <returns>Hash on success, null on error</returns>
        public static byte[]? GetByteArrayHashArrayAndSize(byte[] input, HashType hashType, out long size)
        {
            var hashes = GetStreamHashArraysAndSize(new MemoryStream(input), [hashType], out size);
            if (hashes is null)
                return null;

            _ = hashes.TryGetValue(hashType, out byte[]? hash);
            return hash;
        }

        /// <summary>
        /// Get hashes from an input byte array
        /// </summary>
        /// <param name="input">Byte array to hash</param>
        /// <param name="hashTypes">Array of hash types to get from the file</param>
        /// <param name="size">Amount of bytes read during hashing</param>
        /// <returns>Dictionary containing hashes on success, null on error</returns>
        public static Dictionary<HashType, string?>? GetByteArrayHashesAndSize(byte[] input, HashType[] hashTypes, out long size)
            => GetStreamHashesAndSize(new MemoryStream(input), hashTypes, out size);

        /// <summary>
        /// Get hashes from an input byte array
        /// </summary>
        /// <param name="input">Byte array to hash</param>
        /// <param name="hashTypes">Array of hash types to get from the file</param>
        /// <param name="size">Amount of bytes read during hashing</param>
        /// <returns>Dictionary containing hashes on success, null on error</returns>
        public static Dictionary<HashType, byte[]?>? GetByteArrayHashArraysAndSize(byte[] input, HashType[] hashTypes, out long size)
            => GetStreamHashArraysAndSize(new MemoryStream(input), hashTypes, out size);

        #endregion

        #region Stream Hashes Without Size

        /// <summary>
        /// Get hashes from an input Stream
        /// </summary>
        /// <param name="input">Stream to hash</param>
        /// <param name="leaveOpen">Indicates if the source stream should be left open after hashing</param>
        /// <returns>Dictionary containing hashes on success, null on error</returns>
        public static Dictionary<HashType, string?>? GetStreamHashes(Stream input, bool leaveOpen = false)
            => GetStreamHashesAndSize(input, leaveOpen, out _);

        /// <summary>
        /// Get hashes from an input Stream
        /// </summary>
        /// <param name="input">Stream to hash</param>
        /// <param name="leaveOpen">Indicates if the source stream should be left open after hashing</param>
        /// <returns>Dictionary containing hashes on success, null on error</returns>
        public static Dictionary<HashType, byte[]?>? GetStreamHashArrays(Stream input, bool leaveOpen = false)
            => GetStreamHashArraysAndSize(input, leaveOpen, out _);

        /// <summary>
        /// Get a hash from an input Stream
        /// </summary>
        /// <param name="input">Stream to hash</param>
        /// <param name="hashType">Hash type to get from the file</param>
        /// <param name="leaveOpen">Indicates if the source stream should be left open after hashing</param>
        /// <returns>Hash on success, null on error</returns>
        public static string? GetStreamHash(Stream input, HashType hashType, bool leaveOpen = false)
            => GetStreamHashAndSize(input, hashType, leaveOpen, out _);

        /// <summary>
        /// Get a hash from an input Stream
        /// </summary>
        /// <param name="input">Stream to hash</param>
        /// <param name="hashType">Hash type to get from the file</param>
        /// <param name="leaveOpen">Indicates if the source stream should be left open after hashing</param>
        /// <returns>Hash on success, null on error</returns>
        public static byte[]? GetStreamHashArray(Stream input, HashType hashType, bool leaveOpen = false)
            => GetStreamHashArrayAndSize(input, hashType, leaveOpen, out _);

        /// <summary>
        /// Get hashes from an input Stream
        /// </summary>
        /// <param name="input">Stream to hash</param>
        /// <param name="hashTypes">Array of hash types to get from the file</param>
        /// <param name="leaveOpen">Indicates if the source stream should be left open after hashing</param>
        /// <returns>Dictionary containing hashes on success, null on error</returns>
        public static Dictionary<HashType, string?>? GetStreamHashes(Stream input, HashType[] hashTypes, bool leaveOpen = false)
            => GetStreamHashesAndSize(input, hashTypes, leaveOpen, out _);

        /// <summary>
        /// Get hashes from an input Stream
        /// </summary>
        /// <param name="input">Stream to hash</param>
        /// <param name="hashTypes">Array of hash types to get from the file</param>
        /// <param name="leaveOpen">Indicates if the source stream should be left open after hashing</param>
        /// <returns>Dictionary containing hashes on success, null on error</returns>
        public static Dictionary<HashType, byte[]?>? GetStreamHashArrays(Stream input, HashType[] hashTypes, bool leaveOpen = false)
            => GetStreamHashArraysAndSize(input, hashTypes, leaveOpen, out _);

        #endregion

        #region Stream Hashes With Size

        /// <summary>
        /// Get hashes and size from an input Stream
        /// </summary>
        /// <param name="input">Stream to hash</param>
        /// <param name="size">Amount of bytes read during hashing</param>
        /// <returns>Dictionary containing hashes on success, null on error</returns>
        public static Dictionary<HashType, string?>? GetStreamHashesAndSize(Stream input, out long size)
            => GetStreamHashesAndSize(input, leaveOpen: false, out size);

        /// <summary>
        /// Get hashes and size from an input Stream
        /// </summary>
        /// <param name="input">Stream to hash</param>
        /// <param name="leaveOpen">Indicates if the source stream should be left open after hashing</param>
        /// <param name="size">Amount of bytes read during hashing</param>
        /// <returns>Dictionary containing hashes on success, null on error</returns>
        public static Dictionary<HashType, string?>? GetStreamHashesAndSize(Stream input, bool leaveOpen, out long size)
            => GetStreamHashesAndSize(input, HashType.AllHashes, leaveOpen, out size);

        /// <summary>
        /// Get hashes and size from an input Stream
        /// </summary>
        /// <param name="input">Stream to hash</param>
        /// <param name="size">Amount of bytes read during hashing</param>
        /// <returns>Dictionary containing hashes on success, null on error</returns>
        public static Dictionary<HashType, byte[]?>? GetStreamHashArraysAndSize(Stream input, out long size)
            => GetStreamHashArraysAndSize(input, leaveOpen: false, out size);

        /// <summary>
        /// Get hashes and size from an input Stream
        /// </summary>
        /// <param name="input">Stream to hash</param>
        /// <param name="leaveOpen">Indicates if the source stream should be left open after hashing</param>
        /// <param name="size">Amount of bytes read during hashing</param>
        /// <returns>Dictionary containing hashes on success, null on error</returns>
        public static Dictionary<HashType, byte[]?>? GetStreamHashArraysAndSize(Stream input, bool leaveOpen, out long size)
            => GetStreamHashArraysAndSize(input, HashType.AllHashes, leaveOpen, out size);

        /// <summary>
        /// Get a hash and size from an input Stream
        /// </summary>
        /// <param name="input">Stream to hash</param>
        /// <param name="hashType">Hash type to get from the file</param>
        /// <param name="size">Amount of bytes read during hashing</param>
        /// <returns>Hash on success, null on error</returns>
        public static string? GetStreamHashAndSize(Stream input, HashType hashType, out long size)
            => GetStreamHashAndSize(input, hashType, leaveOpen: false, out size);

        /// <summary>
        /// Get a hash and size from an input Stream
        /// </summary>
        /// <param name="input">Stream to hash</param>
        /// <param name="hashType">Hash type to get from the file</param>
        /// <param name="leaveOpen">Indicates if the source stream should be left open after hashing</param>
        /// <param name="size">Amount of bytes read during hashing</param>
        /// <returns>Hash on success, null on error</returns>
        public static string? GetStreamHashAndSize(Stream input, HashType hashType, bool leaveOpen, out long size)
        {
            var hashes = GetStreamHashesAndSize(input, [hashType], leaveOpen, out size);
            if (hashes is null)
                return null;

            _ = hashes.TryGetValue(hashType, out string? hash);
            return hash;
        }

        /// <summary>
        /// Get a hash and size from an input Stream
        /// </summary>
        /// <param name="input">Stream to hash</param>
        /// <param name="hashType">Hash type to get from the file</param>
        /// <param name="size">Amount of bytes read during hashing</param>
        /// <returns>Hash on success, null on error</returns>
        public static byte[]? GetStreamHashArrayAndSize(Stream input, HashType hashType, out long size)
            => GetStreamHashArrayAndSize(input, hashType, leaveOpen: false, out size);

        /// <summary>
        /// Get a hash and size from an input Stream
        /// </summary>
        /// <param name="input">Stream to hash</param>
        /// <param name="hashType">Hash type to get from the file</param>
        /// <param name="leaveOpen">Indicates if the source stream should be left open after hashing</param>
        /// <param name="size">Amount of bytes read during hashing</param>
        /// <returns>Hash on success, null on error</returns>
        public static byte[]? GetStreamHashArrayAndSize(Stream input, HashType hashType, bool leaveOpen, out long size)
        {
            var hashes = GetStreamHashArraysAndSize(input, [hashType], leaveOpen, out size);
            if (hashes is null)
                return null;

            _ = hashes.TryGetValue(hashType, out byte[]? hash);
            return hash;
        }

        /// <summary>
        /// Get hashes and size from an input Stream
        /// </summary>
        /// <param name="input">Stream to hash</param>
        /// <param name="hashTypes">Array of hash types to get from the file</param>
        /// <param name="size">Amount of bytes read during hashing</param>
        /// <returns>Dictionary containing hashes on success, null on error</returns>
        public static Dictionary<HashType, string?>? GetStreamHashesAndSize(Stream input, HashType[] hashTypes, out long size)
            => GetStreamHashesAndSize(input, hashTypes, leaveOpen: false, out size);

        /// <summary>
        /// Get hashes and size from an input Stream
        /// </summary>
        /// <param name="input">Stream to hash</param>
        /// <param name="hashTypes">Array of hash types to get from the file</param>
        /// <param name="leaveOpen">Indicates if the source stream should be left open after hashing</param>
        /// <param name="size">Amount of bytes read during hashing</param>
        /// <returns>Dictionary containing hashes on success, null on error</returns>
        public static Dictionary<HashType, string?>? GetStreamHashesAndSize(Stream input, HashType[] hashTypes, bool leaveOpen, out long size)
        {
            // Create the output dictionary
            var hashDict = new Dictionary<HashType, string?>();

            // Shortcut if we have a 0-byte input, if possible
            try
            {
                if (input.Length == 0)
                {
                    foreach (var hashType in hashTypes)
                    {
                        hashDict[hashType] = hashType.ZeroString;
                    }

                    size = 0;
                    return hashDict;
                }
            }
            catch { }

            // Run the hashing
            var hashers = GetStreamHashesInternal(input, hashTypes, leaveOpen, out size);
            if (hashers is null)
                return null;

            // Get the results
            foreach (var hasher in hashers)
            {
                hashDict[hasher.Key] = hasher.Value.CurrentHashString;
            }

            // Dispose of the hashers
            foreach (var hasher in hashers.Values)
            {
                hasher.Dispose();
            }

            return hashDict;
        }

        /// <summary>
        /// Get hashes and size from an input Stream
        /// </summary>
        /// <param name="input">Stream to hash</param>
        /// <param name="hashTypes">Array of hash types to get from the file</param>
        /// <param name="size">Amount of bytes read during hashing</param>
        /// <returns>Dictionary containing hashes on success, null on error</returns>
        public static Dictionary<HashType, byte[]?>? GetStreamHashArraysAndSize(Stream input, HashType[] hashTypes, out long size)
            => GetStreamHashArraysAndSize(input, hashTypes, leaveOpen: false, out size);

        /// <summary>
        /// Get hashes and size from an input Stream
        /// </summary>
        /// <param name="input">Stream to hash</param>
        /// <param name="hashTypes">Array of hash types to get from the file</param>
        /// <param name="leaveOpen">Indicates if the source stream should be left open after hashing</param>
        /// <param name="size">Amount of bytes read during hashing</param>
        /// <returns>Dictionary containing hashes on success, null on error</returns>
        public static Dictionary<HashType, byte[]?>? GetStreamHashArraysAndSize(Stream input, HashType[] hashTypes, bool leaveOpen, out long size)
        {
            // Create the output dictionary
            var hashDict = new Dictionary<HashType, byte[]?>();

            // Shortcut if we have a 0-byte input, if possible
            try
            {
                if (input.Length == 0)
                {
                    foreach (var hashType in hashTypes)
                    {
                        hashDict[hashType] = hashType.ZeroBytes;
                    }

                    size = 0;
                    return hashDict;
                }
            }
            catch { }

            // Run the hashing
            var hashers = GetStreamHashesInternal(input, hashTypes, leaveOpen, out size);
            if (hashers is null)
                return null;

            // Get the results
            foreach (var hasher in hashers)
            {
                hashDict[hasher.Key] = hasher.Value.CurrentHashBytes;
            }

            // Dispose of the hashers
            foreach (var hasher in hashers.Values)
            {
                hasher.Dispose();
            }

            return hashDict;
        }

        /// <summary>
        /// Get hashes and size from an input Stream
        /// </summary>
        /// <param name="input">Stream to hash</param>
        /// <param name="hashTypes">Array of hash types to get from the file</param>
        /// <param name="leaveOpen">Indicates if the source stream should be left open after hashing</param>
        /// <param name="size">Amount of bytes read during hashing</param>
        /// <returns></returns>
        private static Dictionary<HashType, HashWrapper>? GetStreamHashesInternal(Stream input, HashType[] hashTypes, bool leaveOpen, out long size)
        {
            // Create the output dictionary and size counter
            var hashDict = new Dictionary<HashType, string?>();
            size = 0;

            try
            {
                // Get a list of hashers to run over the buffer
                var hashers = new Dictionary<HashType, HashWrapper>();

                // Add hashers based on requested types
                foreach (var hashType in hashTypes)
                {
                    hashers[hashType] = new HashWrapper(hashType);
                }

                // Create the buffer for holding data
                int buffersize = 3 * 1024 * 1024;
                byte[] buffer = new byte[buffersize];
                int lastRead;

                // Hash the input data in blocks
                do
                {
                    // Load the buffer and hold the number of bytes read
                    lastRead = input.Read(buffer, 0, buffersize);
                    size += lastRead;
                    if (lastRead == 0)
                        break;

#if NET20 || NET35
                    // Run hashers sequentially on each chunk
                    foreach (var h in hashers)
                    {
                        h.Value.Process(buffer, 0, lastRead);
                    }
#else
                    // Run hashers in parallel on each chunk
                    Parallel.ForEach(hashers, h => h.Value.Process(buffer, 0, lastRead));
#endif
                }
                while (lastRead > 0);

#if NET20 || NET35
                // Finalize all hashing helpers sequentially
                foreach (var h in hashers)
                {
                    h.Value.Terminate();
                }
#else
                // Finalize all hashing helpers in parallel
                Parallel.ForEach(hashers, h => h.Value.Terminate());
#endif

                return hashers;
            }
            catch (IOException)
            {
                return null;
            }
            finally
            {
                if (!leaveOpen)
                    input.Dispose();
            }
        }

        #endregion
    }
}
