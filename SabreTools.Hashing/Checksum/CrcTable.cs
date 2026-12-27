using System;
using static SabreTools.Hashing.HashOperations;

namespace SabreTools.Hashing.Checksum
{
    internal class CrcTable
    {
        /// <summary>
        /// Indicates if CRC should be processed bitwise instead of bytewise
        /// </summary>
        private bool Bitwise => _definition.Width < 8;

        /// <summary>
        /// Number of bits to process at a time
        /// </summary>
        private int BitsPerStep => Bitwise ? 1 : 8;

        /// <summary>
        /// Bit shift based on the CRC width
        /// </summary>
        private int BitShift => _definition.Width - BitsPerStep;

        /// <summary>
        /// Bit mask based on the CRC width
        /// </summary>
#if NET7_0_OR_GREATER
        private UInt128 BitMask => UInt128.Parse("1") << (_definition.Width - 1);
#else
        private ulong BitMask => 1UL << (_definition.Width - 1);
#endif

        /// <summary>
        /// Mapping table
        /// </summary>
        /// <remarks>The first row is left empty because this is provided by <see cref="CrcDefinition.StandardTable"/></remarks>
#if NET7_0_OR_GREATER
        private readonly UInt128[,] _table;
#else
        private readonly ulong[,] _table;
#endif

        /// <summary>
        /// Definition used to build the table
        /// </summary>
        private readonly CrcDefinition _definition;

        /// <summary>
        /// Number of slices in the optimized table
        /// </summary>
#if NET7_0_OR_GREATER
        private const int SliceCount = 16;
#else
        private const int SliceCount = 8;
#endif

        public CrcTable(CrcDefinition def)
        {
            // Initialize the internal
            _definition = def;

            // Calculate the table length once
            int tableLength = 1 << BitsPerStep;

            // Create the standard and optimized table
#if NET7_0_OR_GREATER
            _table = new UInt128[SliceCount, tableLength];
#else
            _table = new ulong[SliceCount, tableLength];
#endif

            // If the standard table is not already defined
            // TODO: Make it so this path is not needed at all OR is only used for precompile generation
            if (_definition.StandardTable.Length != tableLength)
                _definition.StandardTable = GenerateStandardTable(def, tableLength);

            // Skip building the optimized table for bitwise processing
            if (Bitwise)
                return;

            // Build the optimized table for non-bitwise processing
            for (int i = 1; i < SliceCount; i++)
            {
                // Build each slice from the previous
                for (int j = 0; j < tableLength; j++)
                {
#if NET7_0_OR_GREATER
                    UInt128 last = i == 1 ? _definition.StandardTable[j] : _table[i - 1, j];
#else
                    ulong last = i == 1 ? _definition.StandardTable[j] : _table[i - 1, j];
#endif
                    if (_definition.ReflectIn)
                        _table[i, j] = (last >> BitsPerStep) ^ _definition.StandardTable[(byte)last];
                    else
                        _table[i, j] = (last << BitsPerStep) ^ _definition.StandardTable[(byte)(last >> BitShift)];
                }
            }
        }

        /// <summary>
        /// Generate a standard CRC table
        /// </summary>
#if NET7_0_OR_GREATER
        private UInt128[] GenerateStandardTable(CrcDefinition def, int tableLength)
#else
        private ulong[] GenerateStandardTable(CrcDefinition def, int tableLength)
#endif
        {
            // Ensure the standard table is the correct size
#if NET7_0_OR_GREATER
            var standardTable = new UInt128[tableLength];
#else
            var standardTable = new ulong[tableLength];
#endif

            for (uint i = 0; i < tableLength; i++)
            {
                // Get the starting value for this index
#if NET7_0_OR_GREATER
                UInt128 point = i;
#else
                ulong point = i;
#endif
                if (!Bitwise && def.ReflectIn)
                    point = ReverseBits(point, BitsPerStep);

                // Shift to account for storage
                point <<= _definition.Width - BitsPerStep;

                // Accumulate the value
                for (int j = 0; j < BitsPerStep; j++)
                {
                    if ((point & BitMask) > 0UL)
                        point = (point << 1) ^ def.Poly;
                    else
                        point <<= 1;
                }

                // Reflect if necessary
                if (def.ReflectIn)
                    point = ReverseBits(point, def.Width);

                // Shift back to account for storage
#if NET7_0_OR_GREATER
                point &= UInt128.MaxValue >> (128 - def.Width);
#else
                point &= ulong.MaxValue >> (64 - def.Width);
#endif

                // Assign to the table
                standardTable[i] = point;
            }

            return standardTable;
        }

        /// <summary>
        /// Hash a block of data and append it to the existing hash
        /// </summary>
        /// <param name="hash">Current hash value, updated on run</param>
        /// <param name="data">Byte array representing the data</param>
        /// <param name="offset">Offset in the byte array to include</param>
        /// <param name="length">Length of the data to hash</param>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Thrown when <paramref name="offset"/> is greater than the data length
        /// or when <paramref name="offset"/> + <paramref name="length"/> is greater
        /// than the data length.
        /// </exception>
#if NET7_0_OR_GREATER
        public void TransformBlock(ref UInt128 hash, byte[] data, int offset, int length)
#else
        public void TransformBlock(ref ulong hash, byte[] data, int offset, int length)
#endif
        {
            // Empty data just returns
            if (data.Length == 0)
                return;

            // Check for valid offset and length
            if (offset > data.Length)
                throw new ArgumentOutOfRangeException(nameof(offset));
            else if (offset + length > data.Length)
                throw new ArgumentOutOfRangeException(nameof(length));

            // Try transforming fast first
            if (TransformBlockFast(ref hash, data, offset, length))
                return;

            // Process the data byte-wise
            for (int i = offset; i < offset + length; i++)
            {
                PerformChecksumStep(ref hash, data, i);
            }
        }

        /// <summary>
        /// Perform a single checksum step
        /// </summary>
        /// <param name="hash">Current hash value, updated on run</param>
        /// <param name="data">Byte array representing the data</param>
        /// <param name="offset">Offset in the data to process</param>
#if NET7_0_OR_GREATER
        private void PerformChecksumStep(ref UInt128 hash, byte[] data, int offset)
#else
        private void PerformChecksumStep(ref ulong hash, byte[] data, int offset)
#endif
        {
            // Per-bit processing
            if (Bitwise)
            {
                for (int b = 0; b < 8; b++)
                {
                    if (_definition.ReflectIn)
                        hash = (hash >> 1) ^ _definition.StandardTable[(byte)(hash & 1) ^ ((byte)(data[offset] >> b) & 1)];
                    else
                        hash = (hash << 1) ^ _definition.StandardTable[(byte)((hash >> BitShift) & 1) ^ ((byte)(data[offset] >> (7 - b)) & 1)];
                }
            }

            // Per-byte processing
            else
            {
                if (_definition.ReflectIn)
                    hash = (hash >> 8) ^ _definition.StandardTable[(byte)hash ^ data[offset]];
                else
                    hash = (hash << 8) ^ _definition.StandardTable[((byte)(hash >> BitShift)) ^ data[offset]];
            }
        }

        /// <summary>
        /// Perform an optimized transform step
        /// </summary>
#if NET7_0_OR_GREATER
        private bool TransformBlockFast(ref UInt128 hash, byte[] data, int offset, int length)
#else
        private bool TransformBlockFast(ref ulong hash, byte[] data, int offset, int length)
#endif
        {
            // Bitwise transformations are not optimized
            if (Bitwise)
                return false;

            // All reflection-in implementations share an optimized path
            if (_definition.Width < 64 && _definition.ReflectIn)
            {
#if NET7_0_OR_GREATER
                TransformBlockFast16Reflect(ref hash, data, offset, length);
#else
                TransformBlockFast8Reflect(ref hash, data, offset, length);
#endif
                return true;
            }
            else if (_definition.Width >= 64 && _definition.ReflectIn)
            {
                TransformBlockFast4Reflect(ref hash, data, offset, length);
                return true;
            }

            // CRC-32 with no reflection-in has can be optimized
            if (_definition.Width == 32 && !_definition.ReflectIn)
            {
#if NET7_0_OR_GREATER
                TransformBlockFast16NoReflect(ref hash, data, offset, length);
#else
                TransformBlockFast8NoReflect(ref hash, data, offset, length);
#endif
                return true;
            }

            return false;
        }

        /// <summary>
        /// Optimized transformation for CRC with reflection
        /// </summary>
        /// <remarks>Reads 4 bytes at a time</remarks>
#if NET7_0_OR_GREATER
        private void TransformBlockFast4Reflect(ref UInt128 hash, byte[] data, int offset, int length)
#else
        private void TransformBlockFast4Reflect(ref ulong hash, byte[] data, int offset, int length)
#endif
        {
            // Process on a copy of the hash
#if NET7_0_OR_GREATER
            UInt128 local = hash;
#else
            ulong local = hash;
#endif

            // Process aligned data
            if (length > 4)
            {
                long end = offset + (length & ~(uint)3);
                length &= 3;

                while (offset < end)
                {
#if NET7_0_OR_GREATER
                    UInt128 low = local ^ (uint)(
                          data[offset + 0]
                        + (data[offset + 1] << 8)
                        + (data[offset + 2] << 16)
                        + (data[offset + 3] << 24));
#else
                    ulong low = local ^ (uint)(
                          data[offset + 0]
                        + (data[offset + 1] << 8)
                        + (data[offset + 2] << 16)
                        + (data[offset + 3] << 24));
#endif

                    offset += 4;

                    local = _table[3, (byte)low]
                          ^ _table[2, (byte)(low >> 8)]
                          ^ _table[1, (byte)(low >> 16)]
                          ^ _definition.StandardTable[(byte)(low >> 24)]
                          ^ (local >> 32);
                }
            }

            // Process unaligned data
            while (length-- != 0)
            {
                PerformChecksumStep(ref local, data, offset++);
            }

            // Assign the new hash value
            hash = local;
        }

#if NET7_0_OR_GREATER
        /// <summary>
        /// Optimized transformation for CRC with reflection
        /// </summary>
        /// <remarks>Reads 16 bytes at a time</remarks>
        private void TransformBlockFast16Reflect(ref UInt128 hash, byte[] data, int offset, int length)
        {
            // Process on a copy of the hash
            UInt128 local = hash;

            // Process aligned data
            if (length > 16)
            {
                long end = offset + (length & ~(uint)15);
                length &= 15;

                while (offset < end)
                {
                    UInt128 byte0 = local ^ (uint)(
                          data[offset + 0]
                        + (data[offset + 1] << 8)
                        + (data[offset + 2] << 16)
                        + (data[offset + 3] << 24));
                    UInt128 byte1 = (uint)(
                          data[offset + 4]
                        + (data[offset + 5] << 8)
                        + (data[offset + 6] << 16)
                        + (data[offset + 7] << 24));
                    UInt128 byte2 = (uint)(
                          data[offset + 8]
                        + (data[offset + 9] << 8)
                        + (data[offset + 10] << 16)
                        + (data[offset + 11] << 24));
                    UInt128 byte3 = (uint)(
                          data[offset + 12]
                        + (data[offset + 13] << 8)
                        + (data[offset + 14] << 16)
                        + (data[offset + 15] << 24));
                    offset += 16;

                    local = _table[15, (byte)byte0]
                          ^ _table[14, (byte)(byte0 >> 8)]
                          ^ _table[13, (byte)(byte0 >> 16)]
                          ^ _table[12, (byte)(byte0 >> 24)]
                          ^ _table[11, (byte)byte1]
                          ^ _table[10, (byte)(byte1 >> 8)]
                          ^ _table[9, (byte)(byte1 >> 16)]
                          ^ _table[8, (byte)(byte1 >> 24)]
                          ^ _table[7, (byte)byte2]
                          ^ _table[6, (byte)(byte2 >> 8)]
                          ^ _table[5, (byte)(byte2 >> 16)]
                          ^ _table[4, (byte)(byte2 >> 24)]
                          ^ _table[3, (byte)byte3]
                          ^ _table[2, (byte)(byte3 >> 8)]
                          ^ _table[1, (byte)(byte3 >> 16)]
                          ^ _definition.StandardTable[(byte)(byte3 >> 24)]
                          ^ (local >> 64);
                }
            }

            // Process unaligned data
            while (length-- != 0)
            {
                PerformChecksumStep(ref local, data, offset++);
            }

            // Assign the new hash value
            hash = local;
        }
#else
        /// <summary>
        /// Optimized transformation for CRC with reflection
        /// </summary>
        /// <remarks>Reads 8 bytes at a time</remarks>
        private void TransformBlockFast8Reflect(ref ulong hash, byte[] data, int offset, int length)
        {
            // Process on a copy of the hash
            ulong local = hash;

            // Process aligned data
            if (length > 8)
            {
                long end = offset + (length & ~(uint)7);
                length &= 7;

                while (offset < end)
                {
                    ulong low = local ^ (uint)(
                          data[offset + 0]
                        + (data[offset + 1] << 8)
                        + (data[offset + 2] << 16)
                        + (data[offset + 3] << 24));
                    ulong high = (uint)(
                          data[offset + 4]
                        + (data[offset + 5] << 8)
                        + (data[offset + 6] << 16)
                        + (data[offset + 7] << 24));
                    offset += 8;

                    local = _table[7, (byte)low]
                          ^ _table[6, (byte)(low >> 8)]
                          ^ _table[5, (byte)(low >> 16)]
                          ^ _table[4, (byte)(low >> 24)]
                          ^ _table[3, (byte)high]
                          ^ _table[2, (byte)(high >> 8)]
                          ^ _table[1, (byte)(high >> 16)]
                          ^ _definition.StandardTable[(byte)(high >> 24)]
                          ^ (local >> 32);
                }
            }

            // Process unaligned data
            while (length-- != 0)
            {
                PerformChecksumStep(ref local, data, offset++);
            }

            // Assign the new hash value
            hash = local;
        }
#endif

#if NET7_0_OR_GREATER
        /// <summary>
        /// Optimized transformation for 32-bit CRC with no reflection
        /// </summary>
        /// <remarks>Reads 16 bytes at a time</remarks>
        private void TransformBlockFast16NoReflect(ref UInt128 hash, byte[] data, int offset, int length)
        {
            // Process on a copy of the hash
            UInt128 local = hash;

            // Process aligned data
            if (length > 16)
            {
                long end = offset + (length & ~(uint)15);
                length &= 15;

                while (offset < end)
                {
                    UInt128 byte0 = local ^ (uint)(
                          data[offset + 3]
                        + (data[offset + 2] << 8)
                        + (data[offset + 1] << 16)
                        + (data[offset + 0] << 24));
                    UInt128 byte1 = (uint)(
                          data[offset + 7]
                        + (data[offset + 6] << 8)
                        + (data[offset + 5] << 16)
                        + (data[offset + 4] << 24));
                    UInt128 byte2 = (uint)(
                          data[offset + 11]
                        + (data[offset + 10] << 8)
                        + (data[offset + 9] << 16)
                        + (data[offset + 8] << 24));
                    UInt128 byte3 = (uint)(
                          data[offset + 15]
                        + (data[offset + 14] << 8)
                        + (data[offset + 13] << 16)
                        + (data[offset + 12] << 24));
                    offset += 16;

                    local = _table[15, (byte)(byte0 >> 24)]
                          ^ _table[14, (byte)(byte0 >> 16)]
                          ^ _table[13, (byte)(byte0 >> 8)]
                          ^ _table[12, (byte)byte0]
                          ^ _table[11, (byte)(byte1 >> 24)]
                          ^ _table[10, (byte)(byte1 >> 16)]
                          ^ _table[9, (byte)(byte1 >> 8)]
                          ^ _table[8, (byte)byte1]
                          ^ _table[7, (byte)(byte2 >> 24)]
                          ^ _table[6, (byte)(byte2 >> 16)]
                          ^ _table[5, (byte)(byte2 >> 8)]
                          ^ _table[4, (byte)byte2]
                          ^ _table[3, (byte)(byte3 >> 24)]
                          ^ _table[2, (byte)(byte3 >> 16)]
                          ^ _table[1, (byte)(byte3 >> 8)]
                          ^ _definition.StandardTable[(byte)byte3]
                          ^ (local << 64);
                }
            }

            // Process unaligned data
            while (length-- != 0)
            {
                PerformChecksumStep(ref local, data, offset++);
            }

            // Assign the new hash value
            hash = local;
        }
#else
        /// <summary>
        /// Optimized transformation for 32-bit CRC with no reflection
        /// </summary>
        /// <remarks>Reads 8 bytes at a time</remarks>
        private void TransformBlockFast8NoReflect(ref ulong hash, byte[] data, int offset, int length)
        {
            // Process on a copy of the hash
            ulong local = hash;

            // Process aligned data
            if (length > 8)
            {
                long end = offset + (length & ~(uint)7);
                length &= 7;

                while (offset < end)
                {
                    ulong low = local ^ (uint)(
                          data[offset + 3]
                        + (data[offset + 2] << 8)
                        + (data[offset + 1] << 16)
                        + (data[offset + 0] << 24));
                    ulong high = (uint)(
                          data[offset + 7]
                        + (data[offset + 6] << 8)
                        + (data[offset + 5] << 16)
                        + (data[offset + 4] << 24));
                    offset += 8;

                    local = _table[7, (byte)(low >> 24)]
                          ^ _table[6, (byte)(low >> 16)]
                          ^ _table[5, (byte)(low >> 8)]
                          ^ _table[4, (byte)low]
                          ^ _table[3, (byte)(high >> 24)]
                          ^ _table[2, (byte)(high >> 16)]
                          ^ _table[1, (byte)(high >> 8)]
                          ^ _definition.StandardTable[(byte)high]
                          ^ (local << 32);
                }
            }

            // Process unaligned data
            while (length-- != 0)
            {
                PerformChecksumStep(ref local, data, offset++);
            }

            // Assign the new hash value
            hash = local;
        }
#endif
    }
}
