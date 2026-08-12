using System;

namespace Model;

[Serializable]
public class ESDRequest
{
	public byte[] Header1;

	public byte[] Header2;

	public byte[] CmdID;

	public byte[] Length;

	public ESDSaleAndReturn Content;

	public byte[] CRC;

	public ESDRequest()
	{
		Header1 = new byte[1];
		Header2 = new byte[1];
		CmdID = new byte[1];
		Length = new byte[4];
		CRC = new byte[2];
	}
}
