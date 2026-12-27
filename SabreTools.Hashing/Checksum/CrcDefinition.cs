namespace SabreTools.Hashing.Checksum
{
    /// <see href="https://reveng.sourceforge.io/crc-catalogue/all.htm#crc.legend"/>
    public class CrcDefinition
    {
        /// <summary>
        /// The name assigned to the model in this Catalogue.
        /// </summary>
        public string? Name { get; set; }

        /// <summary>
        /// The number of bit cells in the linear feedback shift register;
        /// the degree of the generator polynomial, less one.
        /// </summary>
        public int Width { get; set; }

        /// <summary>
        /// The generator polynomial that sets the feedback tap positions of
        /// the shift register. poly is written in the hexadecimal, direct
        /// notation found in MSB-first code. The least significant bit
        /// corresponds to the inward end of the shift register, and is always
        /// set. The highest-order term is omitted.
        /// </summary>
#if NET7_0_OR_GREATER
        public System.UInt128 Poly { get; set; }
#else
        public ulong Poly { get; set; }
#endif

        /// <summary>
        /// The settings of the bit cells at the start of each calculation,
        /// before reading the first message bit. init is written in the
        /// hexadecimal, direct notation found in MSB-first code. The least
        /// significant bit corresponds to the inward end of the shift register.
        /// </summary>
#if NET7_0_OR_GREATER
        public System.UInt128 Init { get; set; }
#else
        public ulong Init { get; set; }
#endif

        /// <summary>
        /// If equal to false, specifies that the characters of the message
        /// are read bit-by-bit, most significant bit (MSB) first; if equal to
        /// true, the characters are read bit-by-bit, least significant bit (LSB)
        /// first. Each sampled message bit is then XORed with the bit being
        /// simultaneously shifted out of the register at the most significant
        /// end, and the result is passed to the feedback taps.
        /// </summary>
        public bool ReflectIn { get; set; }

        /// <summary>
        /// If equal to false, specifies that the contents of the register after
        /// reading the last message bit are unreflected before presentation;
        /// if equal to true, it specifies that they are reflected,
        /// character-by-character, before presentation. For the purpose of this
        /// definition, the reflection is performed by swapping the content of
        /// each cell with that of the cell an equal distance from the opposite
        /// end of the register; the characters of the CRC are then true images
        /// of parts of the reflected register, the character containing the
        /// original MSB always appearing first.
        /// </summary>
        public bool ReflectOut { get; set; }

        /// <summary>
        /// The XOR value applied to the contents of the register after the last
        /// message bit has been read and after the optional reflection. xorout
        /// is written in hexadecimal notation, having the same endianness as
        /// the CRC such that its true image appears in the characters of the CRC.
        /// </summary>
#if NET7_0_OR_GREATER
        public System.UInt128 XorOut { get; set; }
#else
        public ulong XorOut { get; set; }
#endif

        /// <summary>
        /// The table is an optional value that denotes the full CRC table for
        /// a given definition. If this is included, it will be used for the
        /// standard table values. If it is excluded, then the table will be
        /// generated on first creation.
        /// </summary>
        /// TODO: Make this a required property of all checksums
#if NET7_0_OR_GREATER
        public System.UInt128[]? Table { get; }
#else
        public ulong[]? Table { get; }
#endif
    }
}
