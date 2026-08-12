using System;

namespace Model;

[Serializable]
public class StatusRequest
{
	public byte[] Header1;

	public byte[] Header2;

	public byte[] CmdID;

	public byte[] Length;

	public Status Content;

	public byte[] CRC;

	public StatusRequest()
	{
		Header1 = new byte[1];
		Header2 = new byte[1];
		CmdID = new byte[1];
		Length = new byte[4];
		CRC = new byte[2];
	}
}
