using System;
using System.Collections;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using AEJ1l2HXek8M6gJJN1;

namespace zNiI4E5BCtDIeX2ZOu;

internal class JvcPLNnlO0s99rHu6y
{
	internal class qeLhfRPgZhGK8LPd1H : Attribute
	{
		internal class Ayc3kyGYnVY7Wk3fh8<T>
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			public Ayc3kyGYnVY7Wk3fh8()
			{
				i8QO9lNqVxxLTYJrQy.otENwvGzqd1WB();
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[qeLhfRPgZhGK8LPd1H(typeof(Ayc3kyGYnVY7Wk3fh8<object>[]))]
		public qeLhfRPgZhGK8LPd1H(object P_0)
		{
			i8QO9lNqVxxLTYJrQy.otENwvGzqd1WB();
		}
	}

	internal class K5lkpX8anILN6bsA2Z
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[qeLhfRPgZhGK8LPd1H(typeof(qeLhfRPgZhGK8LPd1H.Ayc3kyGYnVY7Wk3fh8<object>[]))]
		internal static void ce4DmfsmSrOT856tDgfrkMb()
		{
			if (gCUiX0VxKW(Convert.ToBase64String(TfEYJtBth.GetName().GetPublicKeyToken()), HoWxXgoKb(4880)) != HoWxXgoKb(4958))
			{
				while (true)
				{
					ce4DmfsmSrOT856tDgfrkMb();
				}
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[qeLhfRPgZhGK8LPd1H(typeof(qeLhfRPgZhGK8LPd1H.Ayc3kyGYnVY7Wk3fh8<object>[]))]
		internal static string gCUiX0VxKW(string P_0, string P_1)
		{
			byte[] bytes = Encoding.Unicode.GetBytes(P_0);
			byte[] array = bytes;
			byte[] key = new byte[32]
			{
				82, 102, 104, 110, 32, 77, 24, 34, 118, 181,
				51, 17, 18, 51, 12, 109, 10, 32, 77, 24,
				34, 158, 161, 41, 97, 28, 118, 181, 5, 25,
				1, 88
			};
			byte[] iV = uvnUaVx8r(Encoding.Unicode.GetBytes(P_1));
			MemoryStream memoryStream = new MemoryStream();
			SymmetricAlgorithm symmetricAlgorithm = SApXTjBue();
			symmetricAlgorithm.Key = key;
			symmetricAlgorithm.IV = iV;
			CryptoStream cryptoStream = new CryptoStream(memoryStream, symmetricAlgorithm.CreateEncryptor(), CryptoStreamMode.Write);
			cryptoStream.Write(array, 0, array.Length);
			cryptoStream.Close();
			return Convert.ToBase64String(memoryStream.ToArray());
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public K5lkpX8anILN6bsA2Z()
		{
			i8QO9lNqVxxLTYJrQy.otENwvGzqd1WB();
		}
	}

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	internal delegate uint Xbor9TxMIhOX71X2GN(IntPtr classthis, IntPtr comp, IntPtr info, [MarshalAs(UnmanagedType.U4)] uint flags, IntPtr nativeEntry, ref uint nativeSizeOfCode);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	private delegate IntPtr KExqyEVWFOOvf8rQDJ();

	internal struct VoZ1oMqc3LOdBJtTOZ
	{
		internal bool mlXiqfOK57;

		internal byte[] b8oiUW7W6s;
	}

	[Flags]
	private enum cx5JsRCDByyJ3AkLBi
	{

	}

	private static byte[] e09ZX8SMc;

	private static byte[] F6k7wJME9;

	private static IntPtr OkRBIXfTI;

	private static object Ifp47S1UL;

	private static SortedList eZmDlPhEM;

	private static long gtJzVkIyS;

	private static int lU8iVpt23k;

	private static int CbQiwemxBB;

	private static int[] k8dg1Anl8;

	private static Assembly TfEYJtBth;

	private static int idtlmDqTC;

	internal static Xbor9TxMIhOX71X2GN UoDid1jWaH;

	private static byte[] ETCbk1COS;

	private static IntPtr x2ohkmbOW;

	private static IntPtr OpZiaaSyYt;

	internal static Xbor9TxMIhOX71X2GN aUyiibV9US;

	private static uint[] iLJ5db1nP;

	private static bool uyuPEalyn;

	private static int xIv9Jmbyb;

	[qeLhfRPgZhGK8LPd1H(typeof(qeLhfRPgZhGK8LPd1H.Ayc3kyGYnVY7Wk3fh8<object>[]))]
	private static bool firstrundone;

	private static bool wiErHVtn2;

	private static bool mMgiA7ymKy;

	private static bool yfVi2OwXJU;

	private static bool pADL4GwNN;

	private static byte[] PXyNvQhsg;

	internal static Hashtable uF3iKsURV0;

	private static long AnHiup4BmU;

	[MethodImpl(MethodImplOptions.NoInlining)]
	static JvcPLNnlO0s99rHu6y()
	{
		TfEYJtBth = typeof(JvcPLNnlO0s99rHu6y).Assembly;
		iLJ5db1nP = new uint[64]
		{
			3614090360u, 3905402710u, 606105819u, 3250441966u, 4118548399u, 1200080426u, 2821735955u, 4249261313u, 1770035416u, 2336552879u,
			4294925233u, 2304563134u, 1804603682u, 4254626195u, 2792965006u, 1236535329u, 4129170786u, 3225465664u, 643717713u, 3921069994u,
			3593408605u, 38016083u, 3634488961u, 3889429448u, 568446438u, 3275163606u, 4107603335u, 1163531501u, 2850285829u, 4243563512u,
			1735328473u, 2368359562u, 4294588738u, 2272392833u, 1839030562u, 4259657740u, 2763975236u, 1272893353u, 4139469664u, 3200236656u,
			681279174u, 3936430074u, 3572445317u, 76029189u, 3654602809u, 3873151461u, 530742520u, 3299628645u, 4096336452u, 1126891415u,
			2878612391u, 4237533241u, 1700485571u, 2399980690u, 4293915773u, 2240044497u, 1873313359u, 4264355552u, 2734768916u, 1309151649u,
			4149444226u, 3174756917u, 718787259u, 3951481745u
		};
		pADL4GwNN = false;
		wiErHVtn2 = false;
		ETCbk1COS = new byte[0];
		e09ZX8SMc = new byte[0];
		F6k7wJME9 = new byte[0];
		PXyNvQhsg = new byte[0];
		OkRBIXfTI = IntPtr.Zero;
		x2ohkmbOW = IntPtr.Zero;
		Ifp47S1UL = new string[0];
		k8dg1Anl8 = new int[0];
		idtlmDqTC = 1;
		uyuPEalyn = false;
		eZmDlPhEM = new SortedList();
		xIv9Jmbyb = 0;
		gtJzVkIyS = 0L;
		UoDid1jWaH = null;
		aUyiibV9US = null;
		AnHiup4BmU = 0L;
		lU8iVpt23k = 0;
		yfVi2OwXJU = false;
		mMgiA7ymKy = false;
		CbQiwemxBB = 0;
		OpZiaaSyYt = IntPtr.Zero;
		firstrundone = false;
		uF3iKsURV0 = new Hashtable();
		try
		{
			RSACryptoServiceProvider.UseMachineKeyStore = true;
		}
		catch
		{
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void BSTNwvGyE7ONc()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static byte[] gg0uaGp7G(byte[] P_0)
	{
		uint[] array = new uint[16];
		int num = 448 - P_0.Length * 8 % 512;
		uint num2 = (uint)((num + 512) % 512);
		if (num2 == 0)
		{
			num2 = 512u;
		}
		uint num3 = (uint)(P_0.Length + num2 / 8 + 8);
		ulong num4 = (ulong)P_0.Length * 8uL;
		byte[] array2 = new byte[num3];
		for (int i = 0; i < P_0.Length; i++)
		{
			array2[i] = P_0[i];
		}
		array2[P_0.Length] |= 128;
		for (int num5 = 8; num5 > 0; num5--)
		{
			array2[num3 - num5] = (byte)((num4 >> (8 - num5) * 8) & 0xFF);
		}
		uint num6 = (uint)(array2.Length * 8) / 32u;
		uint num7 = 1732584193u;
		uint num8 = 4023233417u;
		uint num9 = 2562383102u;
		uint num10 = 271733878u;
		for (uint num11 = 0u; num11 < num6 / 16; num11++)
		{
			uint num12 = num11 << 6;
			for (uint num13 = 0u; num13 < 61; num13 += 4)
			{
				array[num13 >> 2] = (uint)((array2[num12 + (num13 + 3)] << 24) | (array2[num12 + (num13 + 2)] << 16) | (array2[num12 + (num13 + 1)] << 8) | array2[num12 + num13]);
			}
			uint num14 = num7;
			uint num15 = num8;
			uint num16 = num9;
			uint num17 = num10;
			TDQVaodQE(ref num7, num8, num9, num10, 0u, 7, 1u, array);
			TDQVaodQE(ref num10, num7, num8, num9, 1u, 12, 2u, array);
			TDQVaodQE(ref num9, num10, num7, num8, 2u, 17, 3u, array);
			TDQVaodQE(ref num8, num9, num10, num7, 3u, 22, 4u, array);
			TDQVaodQE(ref num7, num8, num9, num10, 4u, 7, 5u, array);
			TDQVaodQE(ref num10, num7, num8, num9, 5u, 12, 6u, array);
			TDQVaodQE(ref num9, num10, num7, num8, 6u, 17, 7u, array);
			TDQVaodQE(ref num8, num9, num10, num7, 7u, 22, 8u, array);
			TDQVaodQE(ref num7, num8, num9, num10, 8u, 7, 9u, array);
			TDQVaodQE(ref num10, num7, num8, num9, 9u, 12, 10u, array);
			TDQVaodQE(ref num9, num10, num7, num8, 10u, 17, 11u, array);
			TDQVaodQE(ref num8, num9, num10, num7, 11u, 22, 12u, array);
			TDQVaodQE(ref num7, num8, num9, num10, 12u, 7, 13u, array);
			TDQVaodQE(ref num10, num7, num8, num9, 13u, 12, 14u, array);
			TDQVaodQE(ref num9, num10, num7, num8, 14u, 17, 15u, array);
			TDQVaodQE(ref num8, num9, num10, num7, 15u, 22, 16u, array);
			HvW21dms0(ref num7, num8, num9, num10, 1u, 5, 17u, array);
			HvW21dms0(ref num10, num7, num8, num9, 6u, 9, 18u, array);
			HvW21dms0(ref num9, num10, num7, num8, 11u, 14, 19u, array);
			HvW21dms0(ref num8, num9, num10, num7, 0u, 20, 20u, array);
			HvW21dms0(ref num7, num8, num9, num10, 5u, 5, 21u, array);
			HvW21dms0(ref num10, num7, num8, num9, 10u, 9, 22u, array);
			HvW21dms0(ref num9, num10, num7, num8, 15u, 14, 23u, array);
			HvW21dms0(ref num8, num9, num10, num7, 4u, 20, 24u, array);
			HvW21dms0(ref num7, num8, num9, num10, 9u, 5, 25u, array);
			HvW21dms0(ref num10, num7, num8, num9, 14u, 9, 26u, array);
			HvW21dms0(ref num9, num10, num7, num8, 3u, 14, 27u, array);
			HvW21dms0(ref num8, num9, num10, num7, 8u, 20, 28u, array);
			HvW21dms0(ref num7, num8, num9, num10, 13u, 5, 29u, array);
			HvW21dms0(ref num10, num7, num8, num9, 2u, 9, 30u, array);
			HvW21dms0(ref num9, num10, num7, num8, 7u, 14, 31u, array);
			HvW21dms0(ref num8, num9, num10, num7, 12u, 20, 32u, array);
			MP4AtLJFJ(ref num7, num8, num9, num10, 5u, 4, 33u, array);
			MP4AtLJFJ(ref num10, num7, num8, num9, 8u, 11, 34u, array);
			MP4AtLJFJ(ref num9, num10, num7, num8, 11u, 16, 35u, array);
			MP4AtLJFJ(ref num8, num9, num10, num7, 14u, 23, 36u, array);
			MP4AtLJFJ(ref num7, num8, num9, num10, 1u, 4, 37u, array);
			MP4AtLJFJ(ref num10, num7, num8, num9, 4u, 11, 38u, array);
			MP4AtLJFJ(ref num9, num10, num7, num8, 7u, 16, 39u, array);
			MP4AtLJFJ(ref num8, num9, num10, num7, 10u, 23, 40u, array);
			MP4AtLJFJ(ref num7, num8, num9, num10, 13u, 4, 41u, array);
			MP4AtLJFJ(ref num10, num7, num8, num9, 0u, 11, 42u, array);
			MP4AtLJFJ(ref num9, num10, num7, num8, 3u, 16, 43u, array);
			MP4AtLJFJ(ref num8, num9, num10, num7, 6u, 23, 44u, array);
			MP4AtLJFJ(ref num7, num8, num9, num10, 9u, 4, 45u, array);
			MP4AtLJFJ(ref num10, num7, num8, num9, 12u, 11, 46u, array);
			MP4AtLJFJ(ref num9, num10, num7, num8, 15u, 16, 47u, array);
			MP4AtLJFJ(ref num8, num9, num10, num7, 2u, 23, 48u, array);
			SLLwZVk5D(ref num7, num8, num9, num10, 0u, 6, 49u, array);
			SLLwZVk5D(ref num10, num7, num8, num9, 7u, 10, 50u, array);
			SLLwZVk5D(ref num9, num10, num7, num8, 14u, 15, 51u, array);
			SLLwZVk5D(ref num8, num9, num10, num7, 5u, 21, 52u, array);
			SLLwZVk5D(ref num7, num8, num9, num10, 12u, 6, 53u, array);
			SLLwZVk5D(ref num10, num7, num8, num9, 3u, 10, 54u, array);
			SLLwZVk5D(ref num9, num10, num7, num8, 10u, 15, 55u, array);
			SLLwZVk5D(ref num8, num9, num10, num7, 1u, 21, 56u, array);
			SLLwZVk5D(ref num7, num8, num9, num10, 8u, 6, 57u, array);
			SLLwZVk5D(ref num10, num7, num8, num9, 15u, 10, 58u, array);
			SLLwZVk5D(ref num9, num10, num7, num8, 6u, 15, 59u, array);
			SLLwZVk5D(ref num8, num9, num10, num7, 13u, 21, 60u, array);
			SLLwZVk5D(ref num7, num8, num9, num10, 4u, 6, 61u, array);
			SLLwZVk5D(ref num10, num7, num8, num9, 11u, 10, 62u, array);
			SLLwZVk5D(ref num9, num10, num7, num8, 2u, 15, 63u, array);
			SLLwZVk5D(ref num8, num9, num10, num7, 9u, 21, 64u, array);
			num7 += num14;
			num8 += num15;
			num9 += num16;
			num10 += num17;
		}
		byte[] array3 = new byte[16];
		Array.Copy(BitConverter.GetBytes(num7), 0, array3, 0, 4);
		Array.Copy(BitConverter.GetBytes(num8), 0, array3, 4, 4);
		Array.Copy(BitConverter.GetBytes(num9), 0, array3, 8, 4);
		Array.Copy(BitConverter.GetBytes(num10), 0, array3, 12, 4);
		return array3;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void TDQVaodQE(ref uint P_0, uint P_1, uint P_2, uint P_3, uint P_4, ushort P_5, uint P_6, uint[] P_7)
	{
		P_0 = P_1 + BCyapYKTq(P_0 + ((P_1 & P_2) | (~P_1 & P_3)) + P_7[P_4] + iLJ5db1nP[P_6 - 1], P_5);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void HvW21dms0(ref uint P_0, uint P_1, uint P_2, uint P_3, uint P_4, ushort P_5, uint P_6, uint[] P_7)
	{
		P_0 = P_1 + BCyapYKTq(P_0 + ((P_1 & P_3) | (P_2 & ~P_3)) + P_7[P_4] + iLJ5db1nP[P_6 - 1], P_5);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void MP4AtLJFJ(ref uint P_0, uint P_1, uint P_2, uint P_3, uint P_4, ushort P_5, uint P_6, uint[] P_7)
	{
		P_0 = P_1 + BCyapYKTq(P_0 + (P_1 ^ P_2 ^ P_3) + P_7[P_4] + iLJ5db1nP[P_6 - 1], P_5);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void SLLwZVk5D(ref uint P_0, uint P_1, uint P_2, uint P_3, uint P_4, ushort P_5, uint P_6, uint[] P_7)
	{
		P_0 = P_1 + BCyapYKTq(P_0 + (P_2 ^ (P_1 | ~P_3)) + P_7[P_4] + iLJ5db1nP[P_6 - 1], P_5);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static uint BCyapYKTq(uint P_0, ushort P_1)
	{
		return (P_0 >> 32 - P_1) | (P_0 << (int)P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static bool Hc7KXaCU4()
	{
		if (!pADL4GwNN)
		{
			VGnqKYlPp();
			pADL4GwNN = true;
		}
		return wiErHVtn2;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static SymmetricAlgorithm SApXTjBue()
	{
		SymmetricAlgorithm symmetricAlgorithm = null;
		if (Hc7KXaCU4())
		{
			try
			{
				return (SymmetricAlgorithm)Activator.CreateInstance("System.Core, Version=3.5.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089", "System.Security.Cryptography.AesCryptoServiceProvider").Unwrap();
			}
			catch
			{
				return new RijndaelManaged();
			}
		}
		try
		{
			return new RijndaelManaged();
		}
		catch
		{
			return (SymmetricAlgorithm)Activator.CreateInstance("System.Core, Version=3.5.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089", "System.Security.Cryptography.AesCryptoServiceProvider").Unwrap();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void VGnqKYlPp()
	{
		try
		{
			new RijndaelManaged();
			wiErHVtn2 = false;
		}
		catch
		{
			wiErHVtn2 = true;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static byte[] uvnUaVx8r(byte[] P_0)
	{
		if (!Hc7KXaCU4())
		{
			return new MD5CryptoServiceProvider().ComputeHash(P_0);
		}
		return gg0uaGp7G(P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static uint OqRSegpO3(uint P_0)
	{
		return (uint)"{11111-22222-10009-11112}".Length;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[qeLhfRPgZhGK8LPd1H(typeof(qeLhfRPgZhGK8LPd1H.Ayc3kyGYnVY7Wk3fh8<object>[]))]
	internal static string HoWxXgoKb(int P_0)
	{
		int num = 279;
		byte[] array2 = default(byte[]);
		int num5 = default(int);
		byte[] array = default(byte[]);
		int num4 = default(int);
		int num12 = default(int);
		int num8 = default(int);
		int num16 = default(int);
		BinaryReader binaryReader = default(BinaryReader);
		byte[] array4 = default(byte[]);
		byte[] array3 = default(byte[]);
		byte[] array6 = default(byte[]);
		byte[] array5 = default(byte[]);
		uint num21 = default(uint);
		int num13 = default(int);
		ICryptoTransform transform = default(ICryptoTransform);
		SymmetricAlgorithm symmetricAlgorithm = default(SymmetricAlgorithm);
		byte[] array7 = default(byte[]);
		uint num9 = default(uint);
		uint num6 = default(uint);
		int num23 = default(int);
		CryptoStream cryptoStream = default(CryptoStream);
		MemoryStream memoryStream = default(MemoryStream);
		uint num24 = default(uint);
		int num11 = default(int);
		uint num17 = default(uint);
		int num25 = default(int);
		uint num14 = default(uint);
		uint num22 = default(uint);
		int num10 = default(int);
		int num18 = default(int);
		int num19 = default(int);
		uint num15 = default(uint);
		int num7 = default(int);
		int num20 = default(int);
		while (true)
		{
			int num2;
			int num3;
			switch (num)
			{
			case 253:
				array2[28] = 168;
				num2 = 323;
				if (!h1jpnyouc0TMl5WYQS())
				{
					goto IL_0c86;
				}
				goto case 37;
			case 20:
				num5 = 202 - 67;
				num3 = 408;
				goto IL_0c82;
			case 368:
				num5 = 80 + 44;
				num3 = 193;
				goto IL_0c82;
			case 373:
				array2[24] = (byte)num5;
				num3 = 401;
				goto IL_0c82;
			case 371:
				num5 = 156 - 52;
				num2 = 34;
				goto IL_0c86;
			case 137:
				array2[19] = 170;
				num3 = 394;
				goto IL_0c82;
			case 245:
				array[9] = (byte)num4;
				num = 48;
				continue;
			case 313:
				num12 = 0;
				num2 = 15;
				if (false)
				{
					goto case 138;
				}
				goto IL_0c86;
			case 138:
				array2[13] = 148;
				num = 52;
				continue;
			case 188:
				array2[18] = 135;
				num3 = 56;
				goto IL_0c82;
			case 386:
				num8 = 102 + 66;
				num = 377;
				continue;
			case 396:
				array2[30] = 201;
				num3 = 25;
				goto IL_0c82;
			case 66:
				num8 = 59 + 96;
				num3 = 362;
				goto IL_0c82;
			case 279:
				if (F6k7wJME9.Length == 0)
				{
					num2 = 288;
					if (1 == 0)
					{
						goto case 179;
					}
					goto IL_0c86;
				}
				goto case 330;
			case 179:
				array2[4] = (byte)num5;
				num = 386;
				continue;
			case 80:
				num8 = 166 - 55;
				num2 = 177;
				if (!h1jpnyouc0TMl5WYQS())
				{
					goto IL_0c86;
				}
				goto case 78;
			case 12:
				num8 = 52 + 73;
				num2 = 234;
				if (eW9G3Z4EQmwNhMAKJ6())
				{
					goto IL_0c86;
				}
				goto case 88;
			case 28:
				num5 = 83 + 59;
				num = 179;
				continue;
			case 389:
				num16 = 0;
				num = 256;
				continue;
			case 54:
				array[8] = (byte)num4;
				num2 = 105;
				goto IL_0c86;
			case 31:
				num5 = 162 - 54;
				num2 = 267;
				if (!eW9G3Z4EQmwNhMAKJ6())
				{
					goto case 340;
				}
				goto IL_0c86;
			case 340:
				array[14] = (byte)num4;
				num2 = 378;
				if (!eW9G3Z4EQmwNhMAKJ6())
				{
					goto case 255;
				}
				goto IL_0c86;
			case 244:
				array = new byte[16];
				num3 = 183;
				goto IL_0c82;
			case 289:
				array2[0] = (byte)num5;
				num3 = 26;
				goto IL_0c82;
			case 178:
				array2[2] = (byte)num5;
				num2 = 104;
				if (h1jpnyouc0TMl5WYQS())
				{
					goto case 9;
				}
				goto IL_0c86;
			case 9:
				num4 = 163 - 54;
				num3 = 284;
				goto IL_0c82;
			case 230:
				array2[15] = (byte)num5;
				num3 = 187;
				goto IL_0c82;
			case 141:
				array[14] = 168;
				num2 = 403;
				if (1 == 0)
				{
					goto case 303;
				}
				goto IL_0c86;
			case 303:
				num8 = 155 - 51;
				num = 161;
				continue;
			case 288:
				binaryReader = new BinaryReader((Stream)S1rXVRUSG7Pfa9VWIZ(TfEYJtBth, "KCDoia96t0EBcjDI8N.0MeNcVktpPLgcwXsZS"));
				num = 182;
				continue;
			case 292:
				array4 = new byte[array3.Length];
				num3 = 426;
				goto IL_0c82;
			case 206:
				array[7] = (byte)num4;
				num = 283;
				continue;
			case 263:
				array6[13] = array5[6];
				num3 = 223;
				goto IL_0c82;
			case 118:
				num4 = 12 + 113;
				num2 = 429;
				goto IL_0c86;
			case 393:
				array2[23] = (byte)num8;
				num2 = 281;
				goto IL_0c86;
			case 106:
				array[9] = (byte)num4;
				num2 = 305;
				if (1 == 0)
				{
					goto case 85;
				}
				goto IL_0c86;
			case 85:
				array2[7] = 140;
				num2 = 154;
				if (false)
				{
					goto case 349;
				}
				goto IL_0c86;
			case 349:
				array2[30] = 135;
				num2 = 396;
				if (!h1jpnyouc0TMl5WYQS())
				{
					goto IL_0c86;
				}
				goto case 99;
			case 369:
				array[6] = (byte)num4;
				num3 = 196;
				goto IL_0c82;
			case 122:
				num8 = 78 + 66;
				num = 435;
				continue;
			case 307:
				array2[18] = (byte)num5;
				num2 = 107;
				if (false)
				{
					goto case 335;
				}
				goto IL_0c86;
			case 335:
				num5 = 28 + 89;
				num2 = 148;
				goto IL_0c86;
			case 370:
				num5 = 246 - 82;
				num2 = 311;
				if (false)
				{
					goto case 413;
				}
				goto IL_0c86;
			case 413:
				array2[2] = (byte)num8;
				num = 68;
				continue;
			case 139:
				num4 = 13 + 87;
				num2 = 350;
				if (1 == 0)
				{
					goto case 384;
				}
				goto IL_0c86;
			case 384:
				num21 = 0u;
				num = 379;
				continue;
			case 387:
				num5 = 189 - 63;
				num = 160;
				continue;
			case 251:
				array[4] = (byte)num4;
				num2 = 421;
				if (1 == 0)
				{
					goto case 336;
				}
				goto IL_0c86;
			case 336:
				array6[1] = array5[0];
				num3 = 136;
				goto IL_0c82;
			case 236:
				if (array5.Length > 0)
				{
					num2 = 336;
					if (!h1jpnyouc0TMl5WYQS())
					{
						goto IL_0c86;
					}
					goto case 273;
				}
				goto case 237;
			case 350:
				array[13] = (byte)num4;
				num = 132;
				continue;
			case 46:
				num5 = 28 + 69;
				num2 = 205;
				goto IL_0c86;
			case 185:
				array[13] = (byte)num4;
				num2 = 404;
				if (!h1jpnyouc0TMl5WYQS())
				{
					goto IL_0c86;
				}
				goto case 102;
			case 171:
				if (num13 > 0)
				{
					num2 = 316;
					if (h1jpnyouc0TMl5WYQS())
					{
						goto case 334;
					}
					goto IL_0c86;
				}
				goto IL_139f;
			case 435:
				array2[27] = (byte)num8;
				num3 = 334;
				goto IL_0c82;
			case 380:
				array2[13] = (byte)num5;
				num2 = 302;
				goto IL_0c86;
			case 295:
				array[1] = 121;
				num = 169;
				continue;
			case 6:
				num5 = 145 - 102;
				num = 204;
				continue;
			case 86:
				num8 = 150 - 50;
				num2 = 287;
				if (1 == 0)
				{
					goto case 402;
				}
				goto IL_0c86;
			case 402:
				transform = (ICryptoTransform)OC8k0Q51FUYaJbEUYb(symmetricAlgorithm, array7, array6);
				num3 = 192;
				goto IL_0c82;
			case 318:
				num9 = (uint)((array7[num6 + 3] << 24) | (array7[num6 + 2] << 16) | (array7[num6 + 1] << 8) | array7[num6]);
				num2 = 372;
				goto IL_0c86;
			case 165:
				num5 = 87 + 88;
				num2 = 101;
				goto IL_0c86;
			case 433:
				array2[23] = (byte)num8;
				num = 38;
				continue;
			case 285:
				array2[29] = 103;
				num2 = 347;
				if (false)
				{
					goto case 334;
				}
				goto IL_0c86;
			case 334:
				array2[28] = 172;
				num2 = 43;
				goto IL_0c86;
			case 115:
			case 211:
				array2[13] = (byte)num5;
				num2 = 321;
				goto IL_0c86;
			case 0:
				array6[5] = array5[2];
				num2 = 16;
				goto IL_0c86;
			case 259:
				num23++;
				num2 = 356;
				if (1 == 0)
				{
					goto case 133;
				}
				goto IL_0c86;
			case 133:
				num8 = 97 + 110;
				num2 = 152;
				goto IL_0c86;
			case 62:
				array2[22] = (byte)num8;
				num2 = 208;
				goto IL_0c86;
			case 109:
				num4 = 170 - 56;
				num = 251;
				continue;
			case 98:
				if (P_0 == -1)
				{
					num3 = 399;
					goto IL_0c82;
				}
				goto case 162;
			case 374:
				array[5] = 139;
				num = 346;
				continue;
			case 214:
				array2[1] = (byte)num8;
				num2 = 261;
				if (!h1jpnyouc0TMl5WYQS())
				{
					goto IL_0c86;
				}
				goto case 321;
			case 39:
				array[3] = (byte)num4;
				num2 = 9;
				if (!eW9G3Z4EQmwNhMAKJ6())
				{
					goto case 401;
				}
				goto IL_0c86;
			case 401:
				array2[25] = 142;
				num = 212;
				continue;
			case 343:
				num5 = 181 - 60;
				num3 = 3;
				goto IL_0c82;
			case 264:
				num4 = 64 + 98;
				num2 = 243;
				if (eW9G3Z4EQmwNhMAKJ6())
				{
					goto IL_0c86;
				}
				goto case 181;
			case 269:
				array[7] = (byte)num4;
				num2 = 286;
				goto IL_0c86;
			case 300:
				num4 = 72 + 68;
				num = 64;
				continue;
			case 383:
				kGlQQ22XgHfFhIKIDk(cryptoStream);
				num3 = 24;
				goto IL_0c82;
			case 161:
				array2[12] = (byte)num8;
				num2 = 93;
				goto IL_0c86;
			case 104:
				array2[2] = 74;
				num2 = 229;
				if (false)
				{
					goto case 219;
				}
				goto IL_0c86;
			case 219:
				num8 = 103 + 115;
				num2 = 124;
				if (1 == 0)
				{
					goto case 202;
				}
				goto IL_0c86;
			case 202:
				num5 = 88 + 79;
				num3 = 258;
				goto IL_0c82;
			case 148:
				array2[24] = (byte)num5;
				num2 = 91;
				if (false)
				{
					goto case 143;
				}
				goto IL_0c86;
			case 143:
				array2[17] = (byte)num5;
				num2 = 188;
				goto IL_0c86;
			case 30:
				num4 = 165 - 97;
				num = 206;
				continue;
			case 363:
				array2[24] = (byte)num5;
				num2 = 335;
				if (1 == 0)
				{
					goto case 241;
				}
				goto IL_0c86;
			case 241:
				array[11] = 155;
				num = 415;
				continue;
			case 276:
				array[0] = (byte)num4;
				num3 = 84;
				goto IL_0c82;
			case 252:
				array2[26] = 194;
				num = 6;
				continue;
			case 94:
				array2[8] = (byte)num8;
				num = 144;
				continue;
			case 7:
				array2[27] = 43;
				num = 110;
				continue;
			case 438:
				num12++;
				num2 = 180;
				if (1 == 0)
				{
					goto case 281;
				}
				goto IL_0c86;
			case 281:
				num5 = 138 - 46;
				num2 = 363;
				goto IL_0c86;
			case 255:
				num5 = 177 - 59;
				num3 = 121;
				goto IL_0c82;
			case 404:
				array[13] = 166;
				num3 = 89;
				goto IL_0c82;
			case 355:
				F6k7wJME9 = array4;
				num3 = 330;
				goto IL_0c82;
			case 24:
				F6k7wJME9 = (byte[])jllwTUFG5wSAMl5G4t(memoryStream);
				num2 = 310;
				if (1 == 0)
				{
					goto case 248;
				}
				goto IL_0c86;
			case 248:
				num4 = 1 + 70;
				num = 406;
				continue;
			case 225:
				array2[9] = (byte)num5;
				num = 272;
				continue;
			case 144:
				num5 = 152 + 54;
				num2 = 72;
				goto IL_0c86;
			case 152:
				array2[14] = (byte)num8;
				num3 = 270;
				goto IL_0c82;
			case 306:
				num5 = 146 - 48;
				num = 225;
				continue;
			case 286:
				array[7] = 112;
				num2 = 333;
				goto IL_0c86;
			case 390:
				array2[5] = 164;
				num = 165;
				continue;
			case 76:
				array[6] = (byte)num4;
				num3 = 337;
				goto IL_0c82;
			case 36:
				num8 = 156 - 52;
				num = 290;
				continue;
			case 326:
			case 376:
				num24 = num21;
				num = 384;
				continue;
			case 14:
				array2[29] = 130;
				goto case 18;
			default:
				num3 = 18;
				goto IL_0c82;
			case 209:
				array4[num11 + 2] = (byte)((num17 & 0xFF0000) >> 16);
				num2 = 189;
				goto IL_0c86;
			case 107:
				num5 = 110 + 44;
				num2 = 434;
				if (!h1jpnyouc0TMl5WYQS())
				{
					goto IL_0c86;
				}
				goto case 366;
			case 172:
				array[3] = (byte)num4;
				num3 = 395;
				goto IL_0c82;
			case 65:
				array[5] = (byte)num4;
				num3 = 174;
				goto IL_0c82;
			case 418:
				array2[23] = 100;
				num2 = 338;
				goto IL_0c86;
			case 153:
				array2[1] = (byte)num8;
				num = 202;
				continue;
			case 29:
				array2[31] = 90;
				num2 = 407;
				if (eW9G3Z4EQmwNhMAKJ6())
				{
					goto IL_0c86;
				}
				goto case 49;
			case 49:
				array[9] = 69;
				num3 = 73;
				goto IL_0c82;
			case 59:
				num4 = 41 + 102;
				num2 = 269;
				goto IL_0c86;
			case 379:
			{
				uint num26 = num24;
				uint num27 = num24;
				uint num28 = 2134016424u;
				uint num29 = 501252684u;
				uint num30 = num27;
				uint num31 = 1969455703u;
				uint num32 = 959027711u;
				uint num33 = 49967895u;
				ulong num34 = 1883785757 * num28;
				num34 |= 1;
				num31 = (uint)(num31 * num31 % num34);
				uint num35 = ((num32 >> 13) | (num32 << 19)) ^ num29;
				uint num36 = num35 & 0xFF00FF;
				num35 &= 0xFF00FF00u;
				num32 = (num35 >> 8) | (num36 << 8);
				num28 ^= num31;
				uint num37 = ((num29 << 11) | (num29 >> 21)) ^ num31;
				uint num38 = num37 & 0xFF00FF;
				num37 &= 0xFF00FF00u;
				num29 = (num37 >> 8) | (num38 << 8);
				uint num39 = ((num33 << 13) | (num33 >> 19)) + num31;
				uint num40 = num39 & 0x55555555;
				num39 &= 0xAAAAAAAAu;
				num33 = (num39 >> 1) | (num40 << 1);
				num30 ^= num30 << 3;
				num30 += num28;
				num30 ^= num30 >> 5;
				num30 += num29;
				num30 ^= num30 << 22;
				num30 += num33;
				num30 = (((num32 << 12) + num32) ^ num29) + num30;
				num24 = num26 + (uint)(double)num30;
				num2 = 130;
				if (eW9G3Z4EQmwNhMAKJ6())
				{
					goto IL_0c86;
				}
				goto case 360;
			}
			case 360:
				array[9] = (byte)num4;
				num = 49;
				continue;
			case 210:
				array4[num11] = (byte)(num17 & 0xFF);
				num2 = 375;
				goto IL_0c86;
			case 67:
			case 388:
				num21 = 0u;
				num2 = 392;
				if (eW9G3Z4EQmwNhMAKJ6())
				{
					goto IL_0c86;
				}
				goto case 425;
			case 419:
				num8 = 46 + 58;
				num = 37;
				continue;
			case 10:
				num16 += 8;
				num3 = 242;
				goto IL_0c82;
			case 337:
				array[6] = 203;
				num2 = 248;
				if (0 == 0)
				{
					goto IL_0c86;
				}
				goto case 238;
			case 238:
				num8 = 72 - 12;
				num3 = 425;
				goto IL_0c82;
			case 426:
				num25 = array7.Length / 4;
				goto case 67;
			case 213:
				array6[9] = array5[4];
				num3 = 159;
				goto IL_0c82;
			case 18:
				num8 = 25 + 66;
				num3 = 87;
				goto IL_0c82;
			case 64:
				array[11] = (byte)num4;
				num2 = 222;
				if (0 == 0)
				{
					goto IL_0c86;
				}
				goto case 45;
			case 45:
				Bnu1PShcib4fG8hSGZ(cryptoStream, array3, 0, array3.Length);
				num = 383;
				continue;
			case 191:
				array2[11] = 136;
				num3 = 123;
				goto IL_0c82;
			case 35:
				array2[28] = (byte)num8;
				num3 = 253;
				goto IL_0c82;
			case 224:
				array2[16] = 93;
				num2 = 414;
				if (eW9G3Z4EQmwNhMAKJ6())
				{
					goto IL_0c86;
				}
				goto case 382;
			case 200:
				array2[20] = (byte)num8;
				num2 = 218;
				goto IL_0c86;
			case 147:
				array[12] = (byte)num4;
				num3 = 216;
				goto IL_0c82;
			case 212:
				array2[25] = 104;
				num = 46;
				continue;
			case 128:
				array[8] = (byte)num4;
				num3 = 164;
				goto IL_0c82;
			case 150:
				array2[30] = 98;
				num3 = 63;
				goto IL_0c82;
			case 136:
				array6[3] = array5[1];
				num = 0;
				continue;
			case 127:
				array2[14] = (byte)num5;
				num = 133;
				continue;
			case 312:
				num14 = num21 ^ num22;
				num2 = 313;
				goto IL_0c86;
			case 301:
				array[12] = 130;
				num3 = 282;
				goto IL_0c82;
			case 5:
				array[2] = 99;
				num3 = 197;
				goto IL_0c82;
			case 226:
				array2[15] = (byte)num8;
				num3 = 343;
				goto IL_0c82;
			case 146:
				num11 = num10 * 4;
				num2 = 157;
				if (eW9G3Z4EQmwNhMAKJ6())
				{
					goto IL_0c86;
				}
				goto case 256;
			case 256:
				if (num10 == num18 - 1)
				{
					num = 171;
					continue;
				}
				goto IL_139f;
			case 358:
				array[12] = (byte)num4;
				num = 42;
				continue;
			case 434:
				array2[18] = (byte)num5;
				num2 = 77;
				if (true)
				{
					goto IL_0c86;
				}
				goto case 204;
			case 204:
				array2[26] = (byte)num5;
				num2 = 81;
				if (eW9G3Z4EQmwNhMAKJ6())
				{
					goto IL_0c86;
				}
				goto case 366;
			case 366:
				num5 = 143 - 88;
				num2 = 168;
				goto IL_0c86;
			case 364:
				array2[20] = (byte)num5;
				num2 = 382;
				if (0 == 0)
				{
					goto IL_0c86;
				}
				goto case 299;
			case 299:
				num22 <<= 8;
				num = 260;
				continue;
			case 3:
				array2[15] = (byte)num5;
				num2 = 348;
				goto IL_0c86;
			case 129:
				array[12] = (byte)num4;
				num3 = 139;
				goto IL_0c82;
			case 44:
				array2[31] = 125;
				num2 = 29;
				if (h1jpnyouc0TMl5WYQS())
				{
					goto case 6;
				}
				goto IL_0c86;
			case 250:
				array[2] = 106;
				num2 = 173;
				if (0 == 0)
				{
					goto IL_0c86;
				}
				goto case 378;
			case 378:
				array[14] = 112;
				num = 145;
				continue;
			case 308:
				array2[15] = 41;
				num2 = 60;
				goto IL_0c86;
			case 430:
				if (array5 != null)
				{
					num2 = 236;
					if (!h1jpnyouc0TMl5WYQS())
					{
						goto IL_0c86;
					}
					goto case 341;
				}
				goto case 237;
			case 97:
				array7 = array2;
				num2 = 244;
				if (true)
				{
					goto IL_0c86;
				}
				goto case 84;
			case 84:
				array[1] = 140;
				num2 = 231;
				if (eW9G3Z4EQmwNhMAKJ6())
				{
					goto IL_0c86;
				}
				goto case 82;
			case 82:
				array2[31] = (byte)num5;
				num3 = 97;
				goto IL_0c82;
			case 235:
				num8 = 0 + 2;
				num2 = 35;
				goto IL_0c86;
			case 208:
				array2[22] = 62;
				num3 = 418;
				goto IL_0c82;
			case 232:
				array2[7] = 126;
				num2 = 400;
				goto IL_0c86;
			case 428:
				array2[5] = (byte)num5;
				num2 = 412;
				if (0 == 0)
				{
					goto IL_0c86;
				}
				goto case 186;
			case 186:
				eaOkbGBrWLdJts5gYm(array6);
				num = 114;
				continue;
			case 432:
				array[10] = 131;
				num = 423;
				continue;
			case 293:
				array2[14] = 87;
				num2 = 308;
				if (true)
				{
					goto IL_0c86;
				}
				goto case 320;
			case 320:
				array[0] = (byte)num4;
				num3 = 47;
				goto IL_0c82;
			case 1:
				num19 = 0;
				num3 = 88;
				goto IL_0c82;
			case 145:
				num4 = 167 - 55;
				num2 = 22;
				goto IL_0c86;
			case 342:
				num22 = 0u;
				num2 = 239;
				goto IL_0c86;
			case 111:
				num4 = 159 - 53;
				num2 = 172;
				if (eW9G3Z4EQmwNhMAKJ6())
				{
					goto IL_0c86;
				}
				goto case 406;
			case 196:
				array[6] = 106;
				num2 = 17;
				if (!h1jpnyouc0TMl5WYQS())
				{
					goto IL_0c86;
				}
				goto case 412;
			case 412:
				array2[5] = 90;
				num2 = 95;
				if (0 == 0)
				{
					goto IL_0c86;
				}
				goto case 37;
			case 37:
				array2[20] = (byte)num8;
				num3 = 201;
				goto IL_0c82;
			case 311:
				array2[10] = (byte)num5;
				num = 309;
				continue;
			case 174:
				array[5] = 173;
				num = 103;
				continue;
			case 17:
				num4 = 107 + 13;
				num3 = 76;
				goto IL_0c82;
			case 190:
				array2[20] = 169;
				num3 = 203;
				goto IL_0c82;
			case 344:
				array2[12] = (byte)num8;
				num2 = 220;
				if (true)
				{
					goto IL_0c86;
				}
				goto case 218;
			case 218:
				num8 = 172 - 57;
				num = 274;
				continue;
			case 243:
				array[15] = (byte)num4;
				num2 = 254;
				if (0 == 0)
				{
					goto IL_0c86;
				}
				goto case 142;
			case 142:
				array[10] = 122;
				num = 432;
				continue;
			case 40:
				array[11] = (byte)num4;
				num = 300;
				continue;
			case 220:
				num8 = 72 + 4;
				num3 = 96;
				goto IL_0c82;
			case 319:
				array2[2] = 109;
				num = 135;
				continue;
			case 77:
				array2[19] = 138;
				num2 = 137;
				goto IL_0c86;
			case 222:
				array[11] = 123;
				num2 = 241;
				if (0 == 0)
				{
					goto IL_0c86;
				}
				goto case 284;
			case 284:
				array[3] = (byte)num4;
				num = 409;
				continue;
			case 168:
				array2[21] = (byte)num5;
				num = 140;
				continue;
			case 173:
				num4 = 148 - 49;
				num = 57;
				continue;
			case 43:
				array2[28] = 140;
				num2 = 235;
				if (h1jpnyouc0TMl5WYQS())
				{
					goto case 435;
				}
				goto IL_0c86;
			case 93:
				num8 = 105 + 104;
				num3 = 359;
				goto IL_0c82;
			case 112:
				num5 = 11 + 32;
				num3 = 428;
				goto IL_0c82;
			case 4:
				num4 = 118 + 77;
				num3 = 33;
				goto IL_0c82;
			case 26:
				array2[0] = 103;
				num = 20;
				continue;
			case 156:
				array2[26] = (byte)num8;
				num3 = 296;
				goto IL_0c82;
			case 120:
				array[1] = (byte)num4;
				num2 = 250;
				goto IL_0c86;
			case 160:
				array2[5] = (byte)num5;
				num2 = 390;
				if (true)
				{
					goto IL_0c86;
				}
				goto case 352;
			case 352:
				num22 = (uint)((array3[num6 + 3] << 24) | (array3[num6 + 2] << 16) | (array3[num6 + 1] << 8) | array3[num6]);
				num2 = 376;
				goto IL_0c86;
			case 327:
				array2[13] = (byte)num8;
				num = 151;
				continue;
			case 57:
				array[2] = (byte)num4;
				num2 = 298;
				goto IL_0c86;
			case 357:
				array2[21] = (byte)num8;
				num3 = 80;
				goto IL_0c82;
			case 425:
				array2[3] = (byte)num8;
				num = 28;
				continue;
			case 420:
				num8 = 188 - 62;
				num = 94;
				continue;
			case 407:
				num5 = 213 + 28;
				num3 = 82;
				goto IL_0c82;
			case 406:
				array[7] = (byte)num4;
				num3 = 59;
				goto IL_0c82;
			case 73:
				array[10] = 119;
				num2 = 268;
				goto IL_0c86;
			case 149:
				num8 = 61 + 85;
				num3 = 214;
				goto IL_0c82;
			case 271:
				array2[0] = 182;
				num3 = 149;
				goto IL_0c82;
			case 72:
				array2[8] = (byte)num5;
				num = 306;
				continue;
			case 187:
				num8 = 236 - 78;
				num3 = 215;
				goto IL_0c82;
			case 116:
				array2[17] = (byte)num5;
				num2 = 354;
				goto IL_0c86;
			case 436:
				array2[23] = 90;
				num2 = 410;
				goto IL_0c86;
			case 203:
				num5 = 196 + 34;
				num = 364;
				continue;
			case 331:
				array2[8] = 148;
				num2 = 368;
				goto IL_0c86;
			case 397:
				num5 = 103 + 43;
				num3 = 289;
				goto IL_0c82;
			case 113:
				array2[25] = 147;
				num2 = 66;
				goto IL_0c86;
			case 345:
				num8 = 226 - 75;
				num = 344;
				continue;
			case 55:
				array6 = array;
				num2 = 186;
				if (eW9G3Z4EQmwNhMAKJ6())
				{
					goto IL_0c86;
				}
				goto case 329;
			case 329:
				array2 = new byte[32];
				num2 = 397;
				goto IL_0c86;
			case 239:
				if (num13 > 0)
				{
					num2 = 69;
					if (0 == 0)
					{
						goto IL_0c86;
					}
					goto case 227;
				}
				goto case 304;
			case 227:
				num5 = 198 + 50;
				num3 = 143;
				goto IL_0c82;
			case 282:
				num4 = 18 + 14;
				num3 = 147;
				goto IL_0c82;
			case 265:
				cryptoStream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Write);
				num2 = 45;
				goto IL_0c86;
			case 354:
				array2[17] = 134;
				num3 = 131;
				goto IL_0c82;
			case 323:
				array2[28] = 209;
				num = 14;
				continue;
			case 304:
				num6 = 0u;
				num3 = 422;
				goto IL_0c82;
			case 234:
				array2[4] = (byte)num8;
				num = 273;
				continue;
			case 61:
				array[4] = (byte)num4;
				num3 = 109;
				goto IL_0c82;
			case 181:
				num15 <<= 8;
				num = 10;
				continue;
			case 362:
				array2[26] = (byte)num8;
				num2 = 119;
				if (eW9G3Z4EQmwNhMAKJ6())
				{
					goto IL_0c86;
				}
				goto case 416;
			case 416:
				num5 = 129 - 43;
				num2 = 361;
				goto IL_0c86;
			case 316:
				num22 = 0u;
				num3 = 315;
				goto IL_0c82;
			case 317:
				array[6] = (byte)num4;
				num2 = 322;
				if (true)
				{
					goto IL_0c86;
				}
				goto case 247;
			case 247:
				array2[11] = (byte)num8;
				num3 = 199;
				goto IL_0c82;
			case 338:
				array2[23] = 112;
				num3 = 436;
				goto IL_0c82;
			case 48:
				num4 = 155 - 51;
				num3 = 360;
				goto IL_0c82;
			case 408:
				array2[0] = (byte)num5;
				num = 416;
				continue;
			case 381:
				array[4] = 150;
				num3 = 374;
				goto IL_0c82;
			case 23:
			case 332:
				if (num10 < num18)
				{
					num7 = num10 % num25;
					num3 = 146;
					goto IL_0c82;
				}
				num2 = 355;
				if (!eW9G3Z4EQmwNhMAKJ6())
				{
					goto case 355;
				}
				goto IL_0c86;
			case 22:
				array[14] = (byte)num4;
				num = 118;
				continue;
			case 163:
				array[13] = 46;
				num2 = 141;
				if (!h1jpnyouc0TMl5WYQS())
				{
					goto IL_0c86;
				}
				goto case 176;
			case 194:
				num4 = 205 - 68;
				num3 = 324;
				goto IL_0c82;
			case 151:
				num5 = 43 + 32;
				_ = 1;
				if (h1jpnyouc0TMl5WYQS())
				{
					num3 = 67;
					goto IL_0c82;
				}
				num = 211;
				continue;
			case 229:
				num5 = 120 + 104;
				num = 53;
				continue;
			case 294:
				array2[30] = 143;
				num2 = 349;
				if (0 == 0)
				{
					goto IL_0c86;
				}
				goto case 321;
			case 321:
				num5 = 98 - 51;
				num2 = 380;
				if (eW9G3Z4EQmwNhMAKJ6())
				{
					goto IL_0c86;
				}
				goto case 267;
			case 267:
				array2[27] = (byte)num5;
				num = 74;
				continue;
			case 11:
				num5 = 58 + 109;
				num3 = 117;
				goto IL_0c82;
			case 341:
				n3WABFxrRPtew6pYAR(binaryReader);
				num2 = 329;
				goto IL_0c86;
			case 429:
				array[14] = (byte)num4;
				num3 = 264;
				goto IL_0c82;
			case 254:
				array[15] = 92;
				num3 = 437;
				goto IL_0c82;
			case 405:
				array2[4] = (byte)num5;
				num2 = 387;
				if (0 == 0)
				{
					goto IL_0c86;
				}
				goto case 13;
			case 13:
				num8 = 108 + 8;
				num = 327;
				continue;
			case 287:
				array2[4] = (byte)num8;
				num2 = 12;
				if (true)
				{
					goto IL_0c86;
				}
				goto case 63;
			case 63:
				array2[30] = 57;
				num = 294;
				continue;
			case 124:
				array2[2] = (byte)num8;
				num3 = 319;
				goto IL_0c82;
			case 38:
				num5 = 141 - 47;
				num3 = 158;
				goto IL_0c82;
			case 324:
				array[11] = (byte)num4;
				num2 = 367;
				goto IL_0c86;
			case 415:
				array[12] = 129;
				num2 = 301;
				if (!h1jpnyouc0TMl5WYQS())
				{
					goto IL_0c86;
				}
				goto case 274;
			case 333:
				num4 = 194 - 64;
				num3 = 417;
				goto IL_0c82;
			case 162:
				num13 = array3.Length % 4;
				num3 = 134;
				goto IL_0c82;
			case 367:
				num4 = 220 - 73;
				num2 = 40;
				if (!h1jpnyouc0TMl5WYQS())
				{
					goto IL_0c86;
				}
				goto case 159;
			case 159:
				array6[11] = array5[5];
				num2 = 263;
				goto IL_0c86;
			case 184:
				array2[19] = 145;
				num = 8;
				continue;
			case 52:
				array2[13] = 135;
				num3 = 13;
				goto IL_0c82;
			case 257:
				array2[9] = 185;
				num2 = 36;
				if (eW9G3Z4EQmwNhMAKJ6())
				{
					goto IL_0c86;
				}
				goto case 209;
			case 260:
				num22 |= array3[array3.Length - (1 + num19)];
				num3 = 79;
				goto IL_0c82;
			case 121:
				array2[0] = (byte)num5;
				num = 271;
				continue;
			case 278:
				array2[10] = 156;
				num = 370;
				continue;
			case 315:
				num21 += num9;
				num = 1;
				continue;
			case 207:
				num5 = 124 + 109;
				num2 = 351;
				if (true)
				{
					goto IL_0c86;
				}
				goto case 130;
			case 130:
				num21 = num24;
				num = 427;
				continue;
			case 90:
				array2[9] = 107;
				num2 = 257;
				goto IL_0c86;
			case 21:
				array2[16] = 102;
				num2 = 224;
				goto IL_0c86;
			case 328:
				num4 = 58 - 18;
				num3 = 276;
				goto IL_0c82;
			case 353:
				array2[29] = 173;
				num2 = 285;
				if (0 == 0)
				{
					goto IL_0c86;
				}
				goto case 305;
			case 305:
				num4 = 34 + 56;
				num2 = 245;
				if (!h1jpnyouc0TMl5WYQS())
				{
					goto IL_0c86;
				}
				goto case 8;
			case 166:
				array2[14] = (byte)num5;
				num2 = 293;
				if (!h1jpnyouc0TMl5WYQS())
				{
					goto IL_0c86;
				}
				goto case 42;
			case 91:
				num5 = 38 + 97;
				num3 = 373;
				goto IL_0c82;
			case 177:
				array2[21] = (byte)num8;
				num = 366;
				continue;
			case 53:
				array2[3] = (byte)num5;
				num2 = 198;
				goto IL_0c86;
			case 385:
				num8 = 156 - 52;
				num3 = 200;
				goto IL_0c82;
			case 126:
			case 356:
				if (num23 < array6.Length)
				{
					array7[num23] ^= array6[num23];
					num = 259;
					continue;
				}
				num2 = 98;
				goto IL_0c86;
			case 240:
				num8 = 84 + 85;
				num3 = 247;
				goto IL_0c82;
			case 310:
				ilcSZLjcRMWb35IIwS(memoryStream);
				num = 2;
				continue;
			case 92:
				num4 = 251 - 83;
				num2 = 61;
				goto IL_0c86;
			case 427:
				if (num10 != num18 - 1)
				{
					goto IL_2101;
				}
				num2 = 266;
				if (eW9G3Z4EQmwNhMAKJ6())
				{
					goto IL_0c86;
				}
				goto case 95;
			case 95:
				array2[6] = 154;
				num2 = 58;
				if (0 == 0)
				{
					goto IL_0c86;
				}
				goto case 359;
			case 359:
				array2[12] = (byte)num8;
				num2 = 32;
				if (true)
				{
					goto IL_0c86;
				}
				goto case 198;
			case 198:
				num5 = 63 + 19;
				num2 = 221;
				goto IL_0c86;
			case 56:
				num5 = 126 - 42;
				num = 307;
				continue;
			case 268:
				array[10] = 164;
				num3 = 142;
				goto IL_0c82;
			case 201:
				num8 = 82 + 11;
				num2 = 431;
				goto IL_0c86;
			case 19:
				array2[6] = (byte)num8;
				num3 = 232;
				goto IL_0c82;
			case 182:
				FSwx0KNJBC06oS5Mg8(EhYB5GMgWVxrcNAArH(binaryReader), 0L);
				num3 = 275;
				goto IL_0c82;
			case 68:
				num5 = 19 + 14;
				num2 = 178;
				goto IL_0c86;
			case 266:
				if (num13 > 0)
				{
					num3 = 312;
					goto IL_0c82;
				}
				goto IL_2101;
			case 217:
				array[10] = (byte)num4;
				num3 = 194;
				goto IL_0c82;
			case 34:
				array2[31] = (byte)num5;
				num = 44;
				continue;
			case 339:
				num5 = 127 - 42;
				num2 = 51;
				if (eW9G3Z4EQmwNhMAKJ6())
				{
					goto IL_0c86;
				}
				goto case 27;
			case 27:
				array2[9] = 119;
				num2 = 90;
				goto IL_0c86;
			case 2:
				ilcSZLjcRMWb35IIwS(cryptoStream);
				num2 = 75;
				if (h1jpnyouc0TMl5WYQS())
				{
					goto case 39;
				}
				goto IL_0c86;
			case 223:
				array6[15] = array5[7];
				num2 = 237;
				if (!h1jpnyouc0TMl5WYQS())
				{
					goto IL_0c86;
				}
				goto case 261;
			case 394:
				array2[19] = 157;
				num3 = 184;
				goto IL_0c82;
			case 51:
				array2[3] = (byte)num5;
				num3 = 238;
				goto IL_0c82;
			case 195:
				num4 = 154 + 59;
				num3 = 120;
				goto IL_0c82;
			case 60:
				num8 = 40 + 58;
				num = 226;
				continue;
			case 422:
				num10 = 0;
				num = 332;
				continue;
			case 216:
				num4 = 150 - 50;
				num = 358;
				continue;
			case 79:
				num19++;
				num = 100;
				continue;
			case 372:
				num15 = 255u;
				num3 = 389;
				goto IL_0c82;
			case 164:
				num4 = 182 - 60;
				num = 54;
				continue;
			case 108:
				num4 = 167 - 55;
				num2 = 128;
				if (true)
				{
					goto IL_0c86;
				}
				goto case 347;
			case 347:
				array2[29] = 115;
				num2 = 150;
				if (!h1jpnyouc0TMl5WYQS())
				{
					goto IL_0c86;
				}
				goto case 293;
			case 231:
				num4 = 167 - 55;
				num3 = 291;
				goto IL_0c82;
			case 246:
				array[1] = 123;
				num2 = 295;
				if (!h1jpnyouc0TMl5WYQS())
				{
					goto IL_0c86;
				}
				goto case 175;
			case 175:
				array2[8] = 164;
				num2 = 420;
				if (true)
				{
					goto IL_0c86;
				}
				goto case 123;
			case 123:
				num8 = 58 + 100;
				num3 = 70;
				goto IL_0c82;
			case 88:
			case 100:
				if (num19 < num13)
				{
					if (num19 <= 0)
					{
						goto case 260;
					}
					num3 = 299;
				}
				else
				{
					num3 = 326;
				}
				goto IL_0c82;
			case 134:
				num18 = array3.Length / 4;
				num2 = 292;
				if (!h1jpnyouc0TMl5WYQS())
				{
					goto IL_0c86;
				}
				goto case 8;
			case 8:
				num5 = 208 - 69;
				num2 = 102;
				if (true)
				{
					goto IL_0c86;
				}
				goto case 132;
			case 132:
				num4 = 139 - 46;
				num = 185;
				continue;
			case 348:
				num5 = 230 + 17;
				num2 = 230;
				if (true)
				{
					goto IL_0c86;
				}
				goto case 398;
			case 398:
				array[8] = 32;
				num3 = 391;
				goto IL_0c82;
			case 314:
				array2[9] = (byte)num8;
				num = 27;
				continue;
			case 135:
				array2[2] = 132;
				num = 277;
				continue;
			case 83:
				num8 = 46 + 98;
				num3 = 393;
				goto IL_0c82;
			case 69:
				num18++;
				num = 304;
				continue;
			case 169:
				array[1] = 166;
				num = 195;
				continue;
			case 297:
				array2[11] = 106;
				num = 345;
				continue;
			case 117:
				array2[7] = (byte)num5;
				num2 = 85;
				if (!h1jpnyouc0TMl5WYQS())
				{
					goto IL_0c86;
				}
				goto case 296;
			case 296:
				array2[26] = 213;
				num3 = 252;
				goto IL_0c82;
			case 16:
				array6[7] = array5[3];
				num2 = 213;
				if (!h1jpnyouc0TMl5WYQS())
				{
					goto IL_0c86;
				}
				goto case 89;
			case 403:
				num4 = 238 - 79;
				num = 340;
				continue;
			case 114:
				array5 = (byte[])wKUdqmYvMhNmKdYjdB(D1wN5rfvUv0ZHNRtt2(TfEYJtBth));
				num = 430;
				continue;
			case 283:
				array[8] = 45;
				num = 108;
				continue;
			case 423:
				num4 = 85 + 96;
				num = 217;
				continue;
			case 102:
				array2[19] = (byte)num5;
				num2 = 167;
				if (!h1jpnyouc0TMl5WYQS())
				{
					goto IL_0c86;
				}
				goto case 232;
			case 233:
				num4 = 108 + 38;
				num2 = 280;
				if (0 == 0)
				{
					goto IL_0c86;
				}
				goto case 32;
			case 32:
				array2[12] = 176;
				num2 = 138;
				goto IL_0c86;
			case 41:
				array2[3] = (byte)num8;
				num3 = 207;
				goto IL_0c82;
			case 33:
				array[15] = (byte)num4;
				num3 = 55;
				goto IL_0c82;
			case 280:
				array[0] = (byte)num4;
				num2 = 328;
				if (true)
				{
					goto IL_0c86;
				}
				goto case 417;
			case 417:
				array[7] = (byte)num4;
				num2 = 30;
				if (!h1jpnyouc0TMl5WYQS())
				{
					goto IL_0c86;
				}
				goto case 140;
			case 140:
				array2[22] = 40;
				num2 = 365;
				if (0 == 0)
				{
					goto IL_0c86;
				}
				goto case 193;
			case 193:
				array2[8] = (byte)num5;
				num2 = 175;
				goto IL_0c86;
			case 70:
				array2[11] = (byte)num8;
				num = 297;
				continue;
			case 87:
				array2[29] = (byte)num8;
				num2 = 353;
				if (h1jpnyouc0TMl5WYQS())
				{
					goto case 264;
				}
				goto IL_0c86;
			case 189:
				array4[num11 + 3] = (byte)((num17 & 0xFF000000u) >> 24);
				num = 170;
				continue;
			case 325:
				num8 = 165 - 55;
				num2 = 41;
				if (!h1jpnyouc0TMl5WYQS())
				{
					goto IL_0c86;
				}
				goto case 126;
			case 131:
				array2[17] = 99;
				num = 227;
				continue;
			case 154:
				array2[7] = 62;
				num = 331;
				continue;
			case 410:
				num8 = 67 + 19;
				num = 433;
				continue;
			case 275:
				array3 = (byte[])jClqZoay2FUfd0l7Kx(binaryReader, (int)oHqDJqiF3MKrhqnWQJ(EhYB5GMgWVxrcNAArH(binaryReader)));
				num2 = 341;
				goto IL_0c86;
			case 262:
				num4 = 196 - 65;
				num = 99;
				continue;
			case 155:
				num5 = 242 - 80;
				num2 = 116;
				if (eW9G3Z4EQmwNhMAKJ6())
				{
					goto IL_0c86;
				}
				goto case 123;
			case 302:
				num5 = 87 + 42;
				num = 127;
				continue;
			case 42:
				num4 = 134 + 74;
				num3 = 129;
				goto IL_0c82;
			case 205:
				array2[25] = (byte)num5;
				num = 113;
				continue;
			case 298:
				array[2] = 155;
				num2 = 5;
				if (true)
				{
					goto IL_0c86;
				}
				goto case 249;
			case 249:
				num8 = 206 - 68;
				num2 = 78;
				goto IL_0c86;
			case 346:
				num4 = 129 - 43;
				num = 65;
				continue;
			case 277:
				num8 = 44 + 74;
				num = 413;
				continue;
			case 15:
			case 180:
				if (num12 >= num13)
				{
					num3 = 411;
				}
				else
				{
					if (num12 <= 0)
					{
						goto case 242;
					}
					num3 = 181;
				}
				goto IL_0c82;
			case 431:
				array2[20] = (byte)num8;
				num = 190;
				continue;
			case 89:
				num4 = 26 + 35;
				num2 = 71;
				goto IL_0c86;
			case 365:
				num8 = 217 - 72;
				num = 62;
				continue;
			case 101:
				array2[5] = (byte)num5;
				num2 = 112;
				if (!eW9G3Z4EQmwNhMAKJ6())
				{
					goto case 178;
				}
				goto IL_0c86;
			case 322:
				num4 = 211 - 70;
				num2 = 369;
				if (0 == 0)
				{
					goto IL_0c86;
				}
				goto case 74;
			case 74:
				array2[27] = 100;
				num3 = 7;
				goto IL_0c82;
			case 400:
				array2[7] = 146;
				num2 = 11;
				goto IL_0c86;
			case 103:
				num4 = 135 - 45;
				num3 = 317;
				goto IL_0c82;
			case 221:
				array2[3] = (byte)num5;
				num2 = 325;
				if (eW9G3Z4EQmwNhMAKJ6())
				{
					goto IL_0c86;
				}
				goto case 2;
			case 199:
				array2[11] = 159;
				num3 = 191;
				goto IL_0c82;
			case 424:
				num6 = (uint)num11;
				num = 352;
				continue;
			case 71:
				array[13] = (byte)num4;
				num2 = 262;
				if (!h1jpnyouc0TMl5WYQS())
				{
					goto IL_0c86;
				}
				goto case 70;
			case 167:
				array2[19] = 100;
				num2 = 385;
				goto IL_0c86;
			case 75:
				array3 = F6k7wJME9;
				num3 = 162;
				goto IL_0c82;
			case 330:
				num20 = lSmMlSd5tLrmX1o07d(F6k7wJME9, P_0);
				num2 = 439;
				goto IL_0c86;
			case 290:
				array2[10] = (byte)num8;
				num2 = 278;
				goto IL_0c86;
			case 391:
				num4 = 115 + 76;
				num = 106;
				continue;
			case 228:
				num8 = 156 + 81;
				num = 19;
				continue;
			case 272:
				num8 = 190 - 63;
				num2 = 314;
				goto IL_0c86;
			case 215:
				array2[16] = (byte)num8;
				num2 = 21;
				if (!h1jpnyouc0TMl5WYQS())
				{
					goto IL_0c86;
				}
				goto case 270;
			case 270:
				num5 = 57 + 5;
				num2 = 166;
				if (!eW9G3Z4EQmwNhMAKJ6())
				{
					goto case 62;
				}
				goto IL_0c86;
			case 421:
				array[4] = 182;
				num2 = 381;
				if (true)
				{
					goto IL_0c86;
				}
				goto case 105;
			case 105:
				num4 = 241 - 80;
				num = 176;
				continue;
			case 273:
				num5 = 85 - 10;
				num2 = 405;
				goto IL_0c86;
			case 58:
				array2[6] = 134;
				num3 = 228;
				goto IL_0c82;
			case 170:
			case 411:
				num10++;
				num = 23;
				continue;
			case 99:
				array[13] = (byte)num4;
				num2 = 163;
				if (eW9G3Z4EQmwNhMAKJ6())
				{
					goto IL_0c86;
				}
				goto case 377;
			case 377:
				array2[4] = (byte)num8;
				num2 = 86;
				goto IL_0c86;
			case 261:
				num8 = 139 - 46;
				num3 = 153;
				goto IL_0c82;
			case 392:
				num9 = 0u;
				num = 342;
				continue;
			case 78:
				array2[11] = (byte)num8;
				num2 = 240;
				goto IL_0c86;
			case 409:
				array[3] = 181;
				num3 = 50;
				goto IL_0c82;
			case 96:
				array2[12] = (byte)num8;
				num2 = 303;
				if (eW9G3Z4EQmwNhMAKJ6())
				{
					goto IL_0c86;
				}
				goto case 34;
			case 25:
				array2[31] = 115;
				num2 = 371;
				if (true)
				{
					goto IL_0c86;
				}
				goto case 237;
			case 237:
				num23 = 0;
				num2 = 126;
				goto IL_0c86;
			case 395:
				array[3] = 213;
				num2 = 92;
				if (!h1jpnyouc0TMl5WYQS())
				{
					goto IL_0c86;
				}
				goto case 400;
			case 183:
				num4 = 127 - 42;
				num3 = 320;
				goto IL_0c82;
			case 351:
				array2[3] = (byte)num5;
				num = 339;
				continue;
			case 361:
				array2[0] = (byte)num5;
				num2 = 255;
				if (true)
				{
					goto IL_0c86;
				}
				goto case 125;
			case 125:
				B5c5E6XZ0CUlIMLeUq(symmetricAlgorithm, CipherMode.CBC);
				num2 = 402;
				if (true)
				{
					goto IL_0c86;
				}
				goto case 81;
			case 81:
				array2[27] = 146;
				num2 = 31;
				if (eW9G3Z4EQmwNhMAKJ6())
				{
					goto IL_0c86;
				}
				goto case 235;
			case 176:
				array[8] = (byte)num4;
				num2 = 398;
				goto IL_0c86;
			case 110:
				array2[27] = 32;
				num = 122;
				continue;
			case 382:
				num8 = 230 - 76;
				num2 = 357;
				if (!h1jpnyouc0TMl5WYQS())
				{
					goto IL_0c86;
				}
				goto case 119;
			case 119:
				num8 = 111 + 25;
				num2 = 156;
				goto IL_0c86;
			case 197:
				num4 = 203 - 67;
				num = 39;
				continue;
			case 258:
				array2[1] = (byte)num5;
				num2 = 219;
				goto IL_0c86;
			case 157:
				num6 = (uint)(num7 * 4);
				num3 = 318;
				goto IL_0c82;
			case 309:
				array2[10] = 69;
				num3 = 249;
				goto IL_0c82;
			case 274:
				array2[20] = (byte)num8;
				num = 419;
				continue;
			case 158:
				array2[23] = (byte)num5;
				num = 83;
				continue;
			case 437:
				array[15] = 138;
				num = 4;
				continue;
			case 50:
				array[3] = 174;
				num2 = 111;
				if (0 == 0)
				{
					goto IL_0c86;
				}
				goto case 47;
			case 47:
				array[0] = 111;
				num2 = 233;
				if (true)
				{
					goto IL_0c86;
				}
				goto case 414;
			case 414:
				array2[16] = 57;
				num2 = 155;
				if (true)
				{
					goto IL_0c86;
				}
				goto case 291;
			case 291:
				array[1] = (byte)num4;
				num2 = 246;
				if (true)
				{
					goto IL_0c86;
				}
				goto case 242;
			case 242:
				array4[num11 + num12] = (byte)((num14 & num15) >> num16);
				num2 = 438;
				if (true)
				{
					goto IL_0c86;
				}
				goto case 375;
			case 375:
				array4[num11 + 1] = (byte)((num17 & 0xFF00) >> 8);
				num2 = 209;
				if (1 == 0)
				{
					break;
				}
				goto IL_0c86;
			case 439:
				break;
			case 399:
				symmetricAlgorithm = (SymmetricAlgorithm)ejGByaIZLKi3XmOCyA();
				num3 = 125;
				goto IL_0c82;
			case 192:
				{
					memoryStream = new MemoryStream();
					num2 = 265;
					if (h1jpnyouc0TMl5WYQS())
					{
						goto case 306;
					}
					goto IL_0c86;
				}
				IL_0c86:
				num = num2;
				continue;
				IL_2101:
				num17 = num21 ^ num22;
				num = 210;
				continue;
				IL_139f:
				num21 += num9;
				num = 424;
				continue;
				IL_0c82:
				num2 = num3;
				goto IL_0c86;
			}
			break;
		}
		try
		{
			return (string)s8Vdiarea1Tn2GS4wK(rJHY6IJ03nEtViuD56(), F6k7wJME9, P_0 + 4, num20);
		}
		catch
		{
		}
		return "";
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[qeLhfRPgZhGK8LPd1H(typeof(qeLhfRPgZhGK8LPd1H.Ayc3kyGYnVY7Wk3fh8<object>[]))]
	internal static string qGSMTlUjT(string P_0)
	{
		"{11111-22222-50001-00000}".Trim();
		byte[] array = Convert.FromBase64String(P_0);
		return Encoding.Unicode.GetString(array, 0, array.Length);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static int Hqt144Uqx()
	{
		return 5;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void mn4TXIJGL()
	{
		try
		{
			RSACryptoServiceProvider.UseMachineKeyStore = true;
		}
		catch
		{
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static Delegate HZUjg4iBw(IntPtr P_0, Type P_1)
	{
		return (Delegate)typeof(Marshal).GetMethod("GetDelegateForFunctionPointer", new Type[2]
		{
			typeof(IntPtr),
			typeof(Type)
		}).Invoke(null, new object[2] { P_0, P_1 });
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object YiipMFySR(object P_0)
	{
		try
		{
			if (File.Exists(((Assembly)P_0).Location))
			{
				return ((Assembly)P_0).Location;
			}
		}
		catch
		{
		}
		try
		{
			if (File.Exists(((Assembly)P_0).GetName().CodeBase.ToString().Replace("file:///", "")))
			{
				return ((Assembly)P_0).GetName().CodeBase.ToString().Replace("file:///", "");
			}
		}
		catch
		{
		}
		try
		{
			if (File.Exists(P_0.GetType().GetProperty("Location").GetValue(P_0, new object[0])
				.ToString()))
			{
				return P_0.GetType().GetProperty("Location").GetValue(P_0, new object[0])
					.ToString();
			}
		}
		catch
		{
		}
		return "";
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[qeLhfRPgZhGK8LPd1H(typeof(qeLhfRPgZhGK8LPd1H.Ayc3kyGYnVY7Wk3fh8<object>[]))]
	private static byte[] iw8knPcOG(string P_0)
	{
		using FileStream fileStream = new FileStream(P_0, FileMode.Open, FileAccess.Read, FileShare.Read);
		int num = 0;
		long length = fileStream.Length;
		int num2 = (int)length;
		byte[] array = new byte[num2];
		while (num2 > 0)
		{
			int num3 = fileStream.Read(array, num, num2);
			num += num3;
			num2 -= num3;
		}
		return array;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[qeLhfRPgZhGK8LPd1H(typeof(qeLhfRPgZhGK8LPd1H.Ayc3kyGYnVY7Wk3fh8<object>[]))]
	private static byte[] FtXJ3GuMb(byte[] P_0)
	{
		MemoryStream memoryStream = new MemoryStream();
		SymmetricAlgorithm symmetricAlgorithm = SApXTjBue();
		symmetricAlgorithm.Key = new byte[32]
		{
			87, 86, 28, 141, 40, 166, 7, 77, 172, 187,
			124, 108, 38, 130, 167, 184, 37, 64, 94, 185,
			107, 115, 16, 187, 240, 87, 16, 136, 86, 118,
			124, 225
		};
		symmetricAlgorithm.IV = new byte[16]
		{
			83, 210, 103, 219, 159, 186, 190, 71, 147, 30,
			207, 153, 239, 209, 52, 33
		};
		CryptoStream cryptoStream = new CryptoStream(memoryStream, symmetricAlgorithm.CreateDecryptor(), CryptoStreamMode.Write);
		cryptoStream.Write(P_0, 0, P_0.Length);
		cryptoStream.Close();
		return memoryStream.ToArray();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private byte[] a5UcYSGZ4()
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private byte[] YbrtJrSrV()
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private byte[] s5dW9VQNu()
	{
		string text = "{11111-22222-20001-00001}";
		if (text.Length > 0)
		{
			return new byte[2] { 1, 2 };
		}
		return new byte[2] { 1, 2 };
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private byte[] dyIR2W4lJ()
	{
		string text = "{11111-22222-20001-00002}";
		if (text.Length > 0)
		{
			return new byte[2] { 1, 2 };
		}
		return new byte[2] { 1, 2 };
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private byte[] L3hIIbt3a()
	{
		string text = "{11111-22222-30001-00001}";
		if (text.Length > 0)
		{
			return new byte[2] { 1, 2 };
		}
		return new byte[2] { 1, 2 };
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private byte[] R1dGZrrrm()
	{
		string text = "{11111-22222-30001-00002}";
		if (text.Length > 0)
		{
			return new byte[2] { 1, 2 };
		}
		return new byte[2] { 1, 2 };
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal byte[] koKvW1fGI()
	{
		string text = "{11111-22222-40001-00001}";
		if (text.Length > 0)
		{
			return new byte[2] { 1, 2 };
		}
		return new byte[2] { 1, 2 };
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal byte[] jwFnnZR7x()
	{
		string text = "{11111-22222-40001-00002}";
		if (text.Length > 0)
		{
			return new byte[2] { 1, 2 };
		}
		return new byte[2] { 1, 2 };
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal byte[] AnAsHpULq()
	{
		string text = "{11111-22222-50001-00001}";
		if (text.Length > 0)
		{
			return new byte[2] { 1, 2 };
		}
		return new byte[2] { 1, 2 };
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal byte[] CBkFrHtkc()
	{
		string text = "{11111-22222-50001-00002}";
		if (text.Length > 0)
		{
			return new byte[2] { 1, 2 };
		}
		return new byte[2] { 1, 2 };
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public JvcPLNnlO0s99rHu6y()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object S1rXVRUSG7Pfa9VWIZ(object P_0, object P_1)
	{
		return ((Assembly)P_0).GetManifestResourceStream((string)P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object EhYB5GMgWVxrcNAArH(object P_0)
	{
		return ((BinaryReader)P_0).BaseStream;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void FSwx0KNJBC06oS5Mg8(object P_0, long P_1)
	{
		((Stream)P_0).Position = P_1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static long oHqDJqiF3MKrhqnWQJ(object P_0)
	{
		return ((Stream)P_0).Length;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object jClqZoay2FUfd0l7Kx(object P_0, int P_1)
	{
		return ((BinaryReader)P_0).ReadBytes(P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void n3WABFxrRPtew6pYAR(object P_0)
	{
		((BinaryReader)P_0).Close();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void eaOkbGBrWLdJts5gYm(object P_0)
	{
		Array.Reverse((Array)P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object D1wN5rfvUv0ZHNRtt2(object P_0)
	{
		return ((Assembly)P_0).GetName();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object wKUdqmYvMhNmKdYjdB(object P_0)
	{
		return ((AssemblyName)P_0).GetPublicKeyToken();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object ejGByaIZLKi3XmOCyA()
	{
		return SApXTjBue();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void B5c5E6XZ0CUlIMLeUq(object P_0, CipherMode P_1)
	{
		((SymmetricAlgorithm)P_0).Mode = P_1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object OC8k0Q51FUYaJbEUYb(object P_0, object P_1, object P_2)
	{
		return ((SymmetricAlgorithm)P_0).CreateDecryptor((byte[])P_1, (byte[])P_2);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void Bnu1PShcib4fG8hSGZ(object P_0, object P_1, int P_2, int P_3)
	{
		((Stream)P_0).Write((byte[])P_1, P_2, P_3);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void kGlQQ22XgHfFhIKIDk(object P_0)
	{
		((CryptoStream)P_0).FlushFinalBlock();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object jllwTUFG5wSAMl5G4t(object P_0)
	{
		return ((MemoryStream)P_0).ToArray();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void ilcSZLjcRMWb35IIwS(object P_0)
	{
		((Stream)P_0).Close();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static int lSmMlSd5tLrmX1o07d(object P_0, int P_1)
	{
		return BitConverter.ToInt32((byte[])P_0, P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object rJHY6IJ03nEtViuD56()
	{
		return Encoding.Unicode;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object s8Vdiarea1Tn2GS4wK(object P_0, object P_1, int P_2, int P_3)
	{
		return ((Encoding)P_0).GetString((byte[])P_1, P_2, P_3);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static bool eW9G3Z4EQmwNhMAKJ6()
	{
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static bool h1jpnyouc0TMl5WYQS()
	{
		return false;
	}
}
