using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Cardano.Core.Addresses
{
    public enum Encoding
    {
        Bech32 = 1,
        Bech32m = 2
    }

    public static class Bech32
    {
        private const string Charset = "qpzry9x8gf2tvdw0s3jn54khce6mua7l";
        private const uint Bech32MConst = 0x2BC830A3;

        private static readonly uint[] Generator = new uint[]
        {
            0x3B6A57B2u, 0x26508E6Du, 0x1EA119FAu, 0x3D4233DDu, 0x2A1462B3u
        };

        /// <summary>
        /// Internal function that computes the Bech32 checksum.
        /// </summary>
        private static uint Polymod(IReadOnlyList<byte> values)
        {
            uint chk = 1;
            foreach (var value in values)
            {
                var top = chk >> 25;
                chk = ((chk & 0x1FFFFFFu) << 5) ^ value;
                for (int i = 0; i < 5; i++)
                {
                    chk ^= ((top >> i) & 1) != 0 ? Generator[i] : 0u;
                }
            }
            return chk;
        }

        /// <summary>
        /// Expand the HRP into values for checksum computation.
        /// </summary>
        private static byte[] HrpExpand(string hrp)
        {
            var result = new List<byte>();
            foreach (var c in hrp)
                result.Add((byte)(c >> 5));
            result.Add(0);
            foreach (var c in hrp)
                result.Add((byte)(c & 31));
            return result.ToArray();
        }

        /// <summary>
        /// Verify a checksum given HRP and converted data characters.
        /// </summary>
        public static Encoding? VerifyChecksum(string hrp, IReadOnlyList<byte> data)
        {
            var values = HrpExpand(hrp).Concat(data).ToArray();
            var constVal = Polymod(values);
            if (constVal == 1) return Encoding.Bech32;
            if (constVal == Bech32MConst) return Encoding.Bech32m;
            return null;
        }

        /// <summary>
        /// Compute the checksum values given HRP and data.
        /// </summary>
        private static byte[] CreateChecksum(string hrp, IReadOnlyList<byte> data, Encoding spec)
        {
            var values = HrpExpand(hrp).Concat(data).Concat(new byte[] { 0, 0, 0, 0, 0, 0 }).ToArray();
            var constVal = spec == Encoding.Bech32m ? Bech32MConst : 1u;
            var polymod = Polymod(values) ^ constVal;

            var checksum = new byte[6];
            for (int i = 0; i < 6; i++)
            {
                checksum[i] = (byte)((polymod >> (5 * (5 - i))) & 0x1F);
            }
            return checksum;
        }

        /// <summary>
        /// Compute a Bech32 string given HRP and data values.
        /// </summary>
        public static string Encode(string hrp, IReadOnlyList<byte> data, Encoding spec)
        {
            if (string.IsNullOrEmpty(hrp)) throw new ArgumentException("HRP cannot be empty.", nameof(hrp));
            if (data == null) throw new ArgumentNullException(nameof(data));

            var checksum = CreateChecksum(hrp, data, spec);
            var combined = data.Concat(checksum).ToArray();

            var sb = new StringBuilder();
            sb.Append(hrp);
            sb.Append('1');
            foreach (var b in combined)
                sb.Append(Charset[b]);

            return sb.ToString();
        }

        /// <summary>
        /// Validate a Bech32/Bech32m string, and determine HRP and data.
        /// </summary>
        public static (string Hrp, byte[] Data, Encoding? Spec)? Decode(string bech)
        {
            if (string.IsNullOrEmpty(bech)) return null;

            // Check character range
            if (bech.Any(c => c < 33 || c > 126)) return null;

            // Check case mixing
            var lower = bech.ToLower();
            var upper = bech.ToUpper();
            if (lower != bech && upper != bech) return null;

            bech = lower;
            var pos = bech.LastIndexOf('1');
            if (pos < 1 || pos + 7 > bech.Length || bech.Length > 108) return null;

            var hrp = bech.Substring(0, pos);
            var dataChars = bech.Substring(pos + 1);

            if (!dataChars.All(c => Charset.Contains(c))) return null;

            var data = dataChars.Select(c => (byte)Charset.IndexOf(c)).ToArray();
            var spec = VerifyChecksum(hrp, data);
            if (spec == null) return null;

            var payload = data.Take(data.Length - 6).ToArray();
            return (hrp, payload, spec);
        }

        /// <summary>
        /// General power-of-2 base conversion.
        /// </summary>
        public static byte[]? ConvertBits(IReadOnlyList<byte> data, int fromBits, int toBits, bool pad = true)
        {
            if (data == null) throw new ArgumentNullException(nameof(data));
            if (fromBits <= 0 || toBits <= 0) throw new ArgumentException("Bits must be positive.");

            int acc = 0;
            int bits = 0;
            var result = new List<byte>();
            int maxv = (1 << toBits) - 1;
            int maxAcc = (1 << (fromBits + toBits - 1)) - 1;

            foreach (var value in data)
            {
                if (value < 0 || (value >> fromBits) != 0) return null;

                acc = ((acc << fromBits) | value) & maxAcc;
                bits += fromBits;

                while (bits >= toBits)
                {
                    bits -= toBits;
                    result.Add((byte)((acc >> bits) & maxv));
                }
            }

            if (pad && bits > 0)
            {
                result.Add((byte)((acc << (toBits - bits)) & maxv));
            }
            else if (bits >= fromBits || ((acc << (toBits - bits)) & maxv) != 0)
            {
                return null;
            }

            return result.ToArray();
        }

        // === Segwit Address Helpers ===

        /// <summary>
        /// Decode a segwit address (Bech32/Bech32m) to witness program.
        /// </summary>
        public static byte[]? DecodeSegwitAddress(string addr)
        {
            var decoded = Decode(addr);
            if (decoded == null) return null;

            var (hrp, data, spec) = decoded.Value;
            var converted = ConvertBits(data, 5, 8, false);
            if (converted == null || converted.Length < 2 || converted.Length > 40)
                return null;

            // Optional: validate HRP for network (e.g., "bc" for Bitcoin mainnet)
            return converted;
        }

        /// <summary>
        /// Encode a segwit address from HRP and witness program.
        /// </summary>
        public static string? EncodeSegwitAddress(string hrp, byte[] witprog, Encoding encoding = Encoding.Bech32)
        {
            if (witprog == null || witprog.Length < 2 || witprog.Length > 40)
                return null;

            var converted = ConvertBits(witprog, 8, 5, true);
            if (converted == null) return null;

            var encoded = Encode(hrp, converted, encoding);
            if (Decode(encoded) == null) return null;

            return encoded;
        }
    }
}