using System;
using System.IO.Ports;
using System.Threading;
using PDUEncoder;

namespace SMSUtility;

public class ClassSMS
{
	private void pt_DataReceived(object sender, SerialDataReceivedEventArgs e)
	{
	}

	public void SendSMS(string MobileNo, string Message, string PortNo)
	{
		try
		{
			SerialPort serialPort = new SerialPort(PortNo, 460800, Parity.None, 8, StopBits.One);
			serialPort.DataReceived += pt_DataReceived;
			serialPort.Handshake = Handshake.RequestToSendXOnXOff;
			serialPort.Open();
			serialPort.Write("\r\n");
			PDUEncod pDUEncod = new PDUEncod();
			string text = Message;
			int num = text.Length - 2;
			num /= 2;
			text += "\u001a";
			pDUEncod.SendCmd("AT+CMGF=1", "OK", serialPort);
			pDUEncod.SendCmd("AT+CMGS=\"" + MobileNo + "\"", ">", serialPort);
			pDUEncod.SendCmd(text, "OK", serialPort);
			Thread.Sleep(500);
			serialPort.Close();
		}
		catch (Exception ex)
		{
			throw ex;
		}
	}
}
