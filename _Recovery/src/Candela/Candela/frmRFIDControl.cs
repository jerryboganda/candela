using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Ports;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using Candela.My.Resources;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Phychips.Driver;
using Phychips.Helper;
using Phychips.Rcp;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmRFIDControl : Form
{
	public enum Grid
	{
		RFID,
		ProductCode,
		ProductName,
		ItemID,
		Flag,
		PreviousLocationID
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabControl1")]
	private TabControl _TabControl1;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("grdHelp")]
	private GridEX _grdHelp;

	[AccessedThroughProperty("btnFile")]
	private Button _btnFile;

	[AccessedThroughProperty("btnReadRFID")]
	private Button _btnReadRFID;

	[AccessedThroughProperty("Timer1")]
	private System.Windows.Forms.Timer _Timer1;

	[AccessedThroughProperty("btnClose")]
	private Button _btnClose;

	[AccessedThroughProperty("btnClearGrid")]
	private Button _btnClearGrid;

	[AccessedThroughProperty("btnHelpCard")]
	private Button _btnHelpCard;

	[AccessedThroughProperty("ToolTip1")]
	private ToolTip _ToolTip1;

	[AccessedThroughProperty("OpenFileDialog1")]
	private OpenFileDialog _OpenFileDialog1;

	private byte mtnu;

	private byte mtime;

	private bool processing;

	public const byte RDR_MODEL = 0;

	public const byte RDR_SN = 1;

	public const byte RDR_MANFACT = 2;

	public const byte RDR_FREQ = 3;

	public const byte RDR_TAG_TYPE = 4;

	private ushort cycle;

	public SioData oData;

	private ByteBuilder m_oByteRxPkt;

	private StringBuilder msgSb;

	private Thread SyncThread;

	private byte[] m_oReceivedTagMemoryData;

	private byte[] m_oTagMemoryReserved;

	private byte[] m_oTagMemoryEpc;

	private byte[] m_oTagMemoryTid;

	private byte[] m_oTagMemoryUser;

	private byte ReadMod;

	private bool bDisposed;

	public const byte PR9200 = 0;

	public const byte PRM92x = 1;

	public const byte SLRC900 = 16;

	public const byte SLRM900 = 17;

	public const string Thinkify = "Thinkify";

	private int nTagCnt;

	public const byte KOREA = 17;

	public const byte USA = 33;

	public const byte EUROPE = 49;

	public const byte JAPAN = 65;

	public const byte CHINA = 81;

	public byte FirmwareType;

	public string Customer;

	public byte TargetBand;

	public static frmRFIDControl instance;

	private bool InfoReq;

	private Thread monThread;

	private bool m_bAlive;

	private SioData oSioData;

	private static SioCom m_oInstance;

	private SerialPort RFID;

	private string DispString;

	private StreamWriter sw;

	private string RFIDString;

	private DataTable dtRFIDs;

	private string _FilterTags;

	private List<RFIDControl> _ListofProduct;

	internal virtual TabControl TabControl1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabControl1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabControl1 = value;
		}
	}

	internal virtual TabPage TabPage1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPage1 = value;
		}
	}

	public virtual GridEX grdHelp
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdHelp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdHelp = value;
		}
	}

	internal virtual Button btnFile
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnFile;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnFile_Click;
			if (_btnFile != null)
			{
				_btnFile.Click -= value2;
			}
			_btnFile = value;
			if (_btnFile != null)
			{
				_btnFile.Click += value2;
			}
		}
	}

	internal virtual Button btnReadRFID
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnReadRFID;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnReadRFID_Click;
			if (_btnReadRFID != null)
			{
				_btnReadRFID.Click -= value2;
			}
			_btnReadRFID = value;
			if (_btnReadRFID != null)
			{
				_btnReadRFID.Click += value2;
			}
		}
	}

	internal virtual System.Windows.Forms.Timer Timer1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Timer1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = timer1_Tick_1;
			if (_Timer1 != null)
			{
				_Timer1.Tick -= value2;
			}
			_Timer1 = value;
			if (_Timer1 != null)
			{
				_Timer1.Tick += value2;
			}
		}
	}

	internal virtual Button btnClose
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnClose;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnClose_Click;
			if (_btnClose != null)
			{
				_btnClose.Click -= value2;
			}
			_btnClose = value;
			if (_btnClose != null)
			{
				_btnClose.Click += value2;
			}
		}
	}

	internal virtual Button btnClearGrid
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnClearGrid;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnClearGrid_Click;
			if (_btnClearGrid != null)
			{
				_btnClearGrid.Click -= value2;
			}
			_btnClearGrid = value;
			if (_btnClearGrid != null)
			{
				_btnClearGrid.Click += value2;
			}
		}
	}

	internal virtual Button btnHelpCard
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnHelpCard;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnHelpCard_Click;
			if (_btnHelpCard != null)
			{
				_btnHelpCard.Click -= value2;
			}
			_btnHelpCard = value;
			if (_btnHelpCard != null)
			{
				_btnHelpCard.Click += value2;
			}
		}
	}

	internal virtual ToolTip ToolTip1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolTip1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolTip1 = value;
		}
	}

	internal virtual OpenFileDialog OpenFileDialog1
	{
		[DebuggerNonUserCode]
		get
		{
			return _OpenFileDialog1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_OpenFileDialog1 = value;
		}
	}

	public List<RFIDControl> ListofProduct
	{
		get
		{
			return _ListofProduct;
		}
		set
		{
			_ListofProduct = value;
		}
	}

	public string FilterTags
	{
		get
		{
			return _FilterTags;
		}
		set
		{
			_FilterTags = value;
		}
	}

	public frmRFIDControl()
	{
		base.FormClosed += frmRFIDControl_FormClosed;
		base.FormClosing += frmRFIDControl_FormClosing;
		base.KeyDown += frmRFIDControl_KeyDown;
		base.Load += frmRFIDControl_Load;
		__ENCAddToList(this);
		mtnu = 0;
		mtime = 0;
		processing = false;
		cycle = 0;
		oData = new SioData();
		m_oByteRxPkt = new ByteBuilder();
		msgSb = new StringBuilder();
		SyncThread = null;
		m_oReceivedTagMemoryData = null;
		m_oTagMemoryReserved = null;
		m_oTagMemoryEpc = null;
		m_oTagMemoryTid = null;
		m_oTagMemoryUser = null;
		ReadMod = 0;
		bDisposed = false;
		nTagCnt = 0;
		FirmwareType = 0;
		Customer = "Thinkify";
		TargetBand = 17;
		InfoReq = false;
		monThread = null;
		m_bAlive = false;
		oSioData = new SioData();
		RFIDString = "";
		dtRFIDs = null;
		_FilterTags = string.Empty;
		InitializeComponent();
	}

	[DebuggerNonUserCode]
	private static void __ENCAddToList(object value)
	{
		checked
		{
			lock (__ENCList)
			{
				if (__ENCList.Count == __ENCList.Capacity)
				{
					int num = 0;
					int num2 = __ENCList.Count - 1;
					int num3 = 0;
					while (true)
					{
						int num4 = num3;
						int num5 = num2;
						if (num4 > num5)
						{
							break;
						}
						WeakReference weakReference = __ENCList[num3];
						if (weakReference.IsAlive)
						{
							if (num3 != num)
							{
								__ENCList[num] = __ENCList[num3];
							}
							num++;
						}
						num3++;
					}
					__ENCList.RemoveRange(num, __ENCList.Count - num);
					__ENCList.Capacity = __ENCList.Count;
				}
				__ENCList.Add(new WeakReference(RuntimeHelpers.GetObjectValue(value)));
			}
		}
	}

	[DebuggerNonUserCode]
	protected override void Dispose(bool disposing)
	{
		try
		{
			if ((disposing && components != null) ? true : false)
			{
				components.Dispose();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		this.components = new System.ComponentModel.Container();
		this.TabControl1 = new System.Windows.Forms.TabControl();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.btnHelpCard = new System.Windows.Forms.Button();
		this.btnClose = new System.Windows.Forms.Button();
		this.btnClearGrid = new System.Windows.Forms.Button();
		this.btnFile = new System.Windows.Forms.Button();
		this.btnReadRFID = new System.Windows.Forms.Button();
		this.grdHelp = new Janus.Windows.GridEX.GridEX();
		this.Timer1 = new System.Windows.Forms.Timer(this.components);
		this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
		this.OpenFileDialog1 = new System.Windows.Forms.OpenFileDialog();
		this.TabControl1.SuspendLayout();
		this.TabPage1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdHelp).BeginInit();
		this.SuspendLayout();
		this.TabControl1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TabControl1.Controls.Add(this.TabPage1);
		System.Windows.Forms.TabControl tabControl = this.TabControl1;
		System.Drawing.Point location = new System.Drawing.Point(2, 3);
		tabControl.Location = location;
		this.TabControl1.Name = "TabControl1";
		this.TabControl1.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl2 = this.TabControl1;
		System.Drawing.Size size = new System.Drawing.Size(733, 508);
		tabControl2.Size = size;
		this.TabControl1.TabIndex = 1;
		this.TabControl1.TabStop = false;
		this.TabPage1.Controls.Add(this.btnHelpCard);
		this.TabPage1.Controls.Add(this.btnClose);
		this.TabPage1.Controls.Add(this.btnClearGrid);
		this.TabPage1.Controls.Add(this.btnFile);
		this.TabPage1.Controls.Add(this.btnReadRFID);
		this.TabPage1.Controls.Add(this.grdHelp);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = padding;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(725, 482);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 0;
		this.TabPage1.Text = "RFID Tag Help";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.btnHelpCard.BackgroundImage = Candela.My.Resources.Resources.Help;
		this.btnHelpCard.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.Button button = this.btnHelpCard;
		location = new System.Drawing.Point(689, 6);
		button.Location = location;
		this.btnHelpCard.Name = "btnHelpCard";
		System.Windows.Forms.Button button2 = this.btnHelpCard;
		size = new System.Drawing.Size(27, 23);
		button2.Size = size;
		this.btnHelpCard.TabIndex = 52;
		this.ToolTip1.SetToolTip(this.btnHelpCard, "Click to see the format of the text file");
		this.btnHelpCard.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnClose;
		location = new System.Drawing.Point(599, 453);
		button3.Location = location;
		this.btnClose.Name = "btnClose";
		System.Windows.Forms.Button button4 = this.btnClose;
		size = new System.Drawing.Size(116, 23);
		button4.Size = size;
		this.btnClose.TabIndex = 13;
		this.btnClose.Text = "Close";
		this.ToolTip1.SetToolTip(this.btnClose, "Close");
		this.btnClose.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnClearGrid;
		location = new System.Drawing.Point(459, 6);
		button5.Location = location;
		this.btnClearGrid.Name = "btnClearGrid";
		System.Windows.Forms.Button button6 = this.btnClearGrid;
		size = new System.Drawing.Size(116, 23);
		button6.Size = size;
		this.btnClearGrid.TabIndex = 12;
		this.btnClearGrid.Text = "Clear Grid";
		this.ToolTip1.SetToolTip(this.btnClearGrid, "Clear Grid");
		this.btnClearGrid.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnFile;
		location = new System.Drawing.Point(578, 6);
		button7.Location = location;
		this.btnFile.Name = "btnFile";
		System.Windows.Forms.Button button8 = this.btnFile;
		size = new System.Drawing.Size(108, 23);
		button8.Size = size;
		this.btnFile.TabIndex = 11;
		this.btnFile.Text = "Load From File";
		this.ToolTip1.SetToolTip(this.btnFile, "Load From File");
		this.btnFile.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnReadRFID;
		location = new System.Drawing.Point(6, 6);
		button9.Location = location;
		this.btnReadRFID.Name = "btnReadRFID";
		System.Windows.Forms.Button button10 = this.btnReadRFID;
		size = new System.Drawing.Size(116, 23);
		button10.Size = size;
		this.btnReadRFID.TabIndex = 10;
		this.btnReadRFID.Text = "Start Reading";
		this.ToolTip1.SetToolTip(this.btnReadRFID, "Start Reading RFID tags");
		this.btnReadRFID.UseVisualStyleBackColor = true;
		this.grdHelp.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdHelp.AlternatingColors = true;
		this.grdHelp.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdHelp.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><FilterRowInfoText>Search......</FilterRowInfoText></LocalizableData>";
		this.grdHelp.ControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdHelp.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdHelp.EnterKeyBehavior = Janus.Windows.GridEX.EnterKeyBehavior.None;
		this.grdHelp.FilterMode = Janus.Windows.GridEX.FilterMode.Automatic;
		this.grdHelp.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdHelp.GroupByBoxVisible = false;
		this.grdHelp.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdHelp;
		location = new System.Drawing.Point(4, 37);
		gridEX.Location = location;
		this.grdHelp.Name = "grdHelp";
		this.grdHelp.RecordNavigator = true;
		this.grdHelp.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdHelp;
		size = new System.Drawing.Size(712, 404);
		gridEX2.Size = size;
		this.grdHelp.TabIndex = 3;
		this.grdHelp.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdHelp.TabStop = false;
		this.grdHelp.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2003;
		this.OpenFileDialog1.FileName = "OpenFileDialog1";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(733, 514);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.TabControl1);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmRFIDControl";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "RFID Tag Help";
		this.TabControl1.ResumeLayout(false);
		this.TabPage1.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdHelp).EndInit();
		this.ResumeLayout(false);
	}

	private void btnReadRFID_Click(object sender, EventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(btnReadRFID.Text, "Start Reading", TextCompare: false) == 0)
			{
				AutoRead2();
				btnReadRFID.Text = "Stop Reading";
				return;
			}
			StopAutoRead_Click();
			StopAutoRead();
			btnReadRFID.Text = "Start Reading";
			PopulateGrid(ForClearGrid: false);
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void AutoRead2()
	{
		try
		{
			byte[] argByte = new byte[5]
			{
				2,
				mtnu,
				mtime,
				checked((byte)(Conversions.ToLong(Conversions.ToString(unchecked((uint)cycle)) + Conversions.ToString(65280u)) >> 8)),
				Conversions.ToByte(Conversions.ToString((uint)cycle) + Conversions.ToString(255u))
			};
			if (RcpProtocol.Instance.SendBytePkt(RcpProtocol.Instance.BuildCmdPacketByte(0, 54, argByte)))
			{
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			throw ex3;
		}
	}

	private void timer1_Tick_1(object sender, EventArgs e)
	{
		try
		{
			if (!Sio.Instance.Monitoring() && Sio.Instance.Searching())
			{
				tsMenuOpen_Click(RuntimeHelpers.GetObjectValue(sender), e);
			}
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			ProjectData.ClearProjectError();
		}
	}

	public void StopAutoRead_Click()
	{
		if (RcpProtocol.Instance.SendBytePkt(RcpProtocol.Instance.BuildCmdPacketByte(0, 55, null)))
		{
		}
	}

	public void StopAutoRead()
	{
	}

	private void tsMenuOpen_Click(object sender, EventArgs e)
	{
		m_bAlive = false;
		try
		{
			HelperSioSerialize helperSioSerialize = new HelperSioSerialize(oData);
			helperSioSerialize.LoadConfig();
			Sio.Instance.SetConfig(helperSioSerialize.oData);
			if (Sio.Instance.Open())
			{
				helperSioSerialize.SaveConfig();
			}
			buttonReadInfo_Click(RuntimeHelpers.GetObjectValue(sender), e);
			Timer1.Enabled = true;
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ProjectData.ClearProjectError();
		}
	}

	private void buttonReadInfo_Click(object sender, EventArgs e)
	{
		if (monThread == null || !monThread.IsAlive)
		{
			monThread = new Thread(ThreadReadInfo);
			monThread.Start();
		}
	}

	private void ThreadReadInfo()
	{
		byte[] array = new byte[1];
		InfoReq = true;
		while ((!m_bAlive && Sio.Instance.bConnected) ? true : false)
		{
			ReadMod = 0;
			array[0] = ReadMod;
			Thread.Sleep(20);
			if (!RcpProtocol.Instance.SendBytePktNoMsg(RcpProtocol.Instance.BuildCmdPacketByte(0, 3, array)))
			{
				continue;
			}
			Thread.Sleep(20);
			ReadMod = 1;
			array[0] = ReadMod;
			if (RcpProtocol.Instance.SendBytePktNoMsg(RcpProtocol.Instance.BuildCmdPacketByte(0, 3, array)))
			{
				Thread.Sleep(20);
				ReadMod = 2;
				array[0] = ReadMod;
				if (RcpProtocol.Instance.SendBytePktNoMsg(RcpProtocol.Instance.BuildCmdPacketByte(0, 3, array)))
				{
					syncParameters();
					Thread.Sleep(100);
				}
			}
		}
		Console.WriteLine(" End ThreadReadInfo()");
	}

	private void syncParameters()
	{
		processing = true;
		Thread.Sleep(20);
		if (!RcpProtocol.Instance.SendBytePkt(RcpProtocol.Instance.BuildCmdPacketByte(0, 11, null)))
		{
			return;
		}
		Thread.Sleep(20);
		if (!RcpProtocol.Instance.SendBytePkt(RcpProtocol.Instance.BuildCmdPacketByte(0, 13, null)))
		{
		}
		Thread.Sleep(20);
		if (!RcpProtocol.Instance.SendBytePkt(RcpProtocol.Instance.BuildCmdPacketByte(0, 6, null)))
		{
		}
		Thread.Sleep(20);
		if (!RcpProtocol.Instance.SendBytePkt(RcpProtocol.Instance.BuildCmdPacketByte(0, 17, null)))
		{
		}
		Thread.Sleep(20);
		if (FirmwareType == 1)
		{
			if (RcpProtocol.Instance.SendBytePkt(RcpProtocol.Instance.BuildCmdPacketByte(0, 179, null)))
			{
			}
		}
		else if (RcpProtocol.Instance.SendBytePkt(RcpProtocol.Instance.BuildCmdPacketByte(0, 21, null)))
		{
		}
		Thread.Sleep(20);
		if (!RcpProtocol.Instance.SendBytePkt(RcpProtocol.Instance.BuildCmdPacketByte(0, 50, null)))
		{
		}
		Thread.Sleep(20);
		if (!RcpProtocol.Instance.SendBytePkt(RcpProtocol.Instance.BuildCmdPacketByte(0, 19, null)))
		{
		}
		Thread.Sleep(20);
		processing = false;
	}

	public void DspCloseMsg()
	{
		Sio.Instance.Close();
		m_bAlive = false;
		Timer1.Enabled = true;
	}

	public void RxRspEventReceived(object sender, byteEventArg e)
	{
		if (IsDisposed)
		{
			return;
		}
		if (!InvokeRequired)
		{
			__ParseRsp(e.Data);
			return;
		}
		Invoke((MethodInvoker)([SpecialName] [DebuggerStepThrough] () =>
		{
			((VB_0024AnonymousDelegate_9<object>)([SpecialName] () =>
			{
				__ParseRsp(e.Data);
				object result = default(object);
				return result;
			}))();
		}));
	}

	private void __ParseRsp(byte[] Data)
	{
		m_bAlive = true;
		checked
		{
			int num = (byte)unchecked((uint)((byte)(Data[3] << 0) + Data[4]));
			int num2 = Data[2];
			StringBuilder stringBuilder = new StringBuilder();
			char[] array = new char[num + 1];
			Decoder decoder = Encoding.UTF8.GetDecoder();
			try
			{
				decoder.GetChars(Data, 5, num, array, 0);
			}
			catch (Exception projectError)
			{
				ProjectData.SetProjectError(projectError);
				ProjectData.ClearProjectError();
			}
			byte b10 = Data[2];
			if (Data.Length >= 8)
			{
				byte b11 = b10;
				switch (b11)
				{
				case 3:
					if (!InfoReq)
					{
						return;
					}
					if (ReadMod == 0)
					{
						switch (new string(array, 0, 5))
						{
						case "PR920":
							FirmwareType = 0;
							break;
						case "PRM92":
							FirmwareType = 1;
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(array[5].ToString(), "K", TextCompare: false) == 0)
							{
								TargetBand = 17;
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(array[5].ToString(), "U", TextCompare: false) == 0)
							{
								TargetBand = 33;
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(array[5].ToString(), "E", TextCompare: false) == 0)
							{
								TargetBand = 49;
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(array[5].ToString(), "J", TextCompare: false) == 0)
							{
								TargetBand = 65;
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(array[5].ToString(), "C", TextCompare: false) == 0)
							{
								TargetBand = 81;
							}
							break;
						case "SLRC9":
							FirmwareType = 16;
							break;
						case "SLRM9":
							FirmwareType = 17;
							break;
						}
					}
					else if (ReadMod == 1)
					{
						string text = new string(array);
						text = text.Replace("__", "&");
						string[] array2 = text.Split(new char[1] { '&' }, StringSplitOptions.RemoveEmptyEntries);
						string[] array3 = array2[1].Split(new char[1] { '_' }, StringSplitOptions.RemoveEmptyEntries);
					}
					return;
				case 34:
				case 39:
				case 41:
				case 54:
					if (true)
					{
						ParseRsp(Data);
						return;
					}
					break;
				}
				if ((b11 == 197 || b11 == 198 || b11 == 6 || b11 == 17 || b11 == 179 || b11 == 21 || b11 == 22 || b11 == 19 || b11 == 48 || b11 == 50 || b11 == 51 || b11 == 7) ? true : false)
				{
					return;
				}
				switch (b11)
				{
				case 8:
					MessageBox.Show("there my");
					break;
				case 177:
					MessageBox.Show("there my here");
					break;
				case 11:
				case 13:
				case 52:
				case 53:
					if (1 == 0)
					{
					}
					break;
				}
			}
			else
			{
				byte b12 = b10;
				if (b12 == 177)
				{
					MessageBox.Show("there my 2");
				}
			}
		}
	}

	public void ParseRsp(byte[] Data)
	{
		checked
		{
			int num = (byte)unchecked((uint)((byte)(Data[3] << 0) + Data[4]));
			int num2 = Data[2];
			if (num > Data.Length - 5)
			{
				num = Data.Length;
			}
			if (Data.Length < 8)
			{
				return;
			}
			switch (Data[2])
			{
			case 34:
			{
				bool flag = false;
				StringBuilder stringBuilder = new StringBuilder();
				string text = "";
				if ((unchecked((byte)(Data[5] >>> 3)) + 1) * 2 + 2 < num)
				{
					text = CalcTagRssi(Data);
					num -= 4;
				}
				int num7 = num + 5 - 1;
				int num8 = 5;
				while (true)
				{
					int num9 = num8;
					int num6 = num7;
					if (num9 > num6)
					{
						break;
					}
					try
					{
						stringBuilder.Append(Data[num8].ToString("X2") + " ");
					}
					catch (Exception ex2)
					{
						ProjectData.SetProjectError(ex2);
						Exception ex3 = ex2;
						ProjectData.ClearProjectError();
						break;
					}
					num8++;
				}
				int num10 = grdHelp.RowCount - 1;
				int num11 = 0;
				while (true)
				{
					int num12 = num11;
					int num6 = num10;
					if (num12 > num6)
					{
						break;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdHelp.GetRow(num11).Cells[0].Value.ToString().Trim(), (stringBuilder.ToString().Substring(0, 5) + "-" + stringBuilder.ToString().Substring(6)).Trim(), TextCompare: false) == 0)
					{
						flag = true;
						break;
					}
					num11++;
				}
				if (!flag)
				{
					nTagCnt++;
					DataTable dataTable = (DataTable)grdHelp.DataSource;
					DataRow dataRow = dataTable.NewRow();
					dataRow[0] = stringBuilder.ToString().Substring(0, 5) + "-" + stringBuilder.ToString().Substring(6);
					dataTable.Rows.Add(dataRow);
					grdHelp.DataSource = dataTable;
					grdHelp.RetrieveStructure();
					ApplyGridSettings();
					RFIDString = RFIDString + "'" + stringBuilder.ToString().Substring(0, 5) + "-" + stringBuilder.ToString().Substring(6) + "',";
				}
				break;
			}
			case 41:
			{
				m_oReceivedTagMemoryData = new byte[num - 1 + 1];
				int num3 = num - 1;
				int num4 = 0;
				while (true)
				{
					int num5 = num4;
					int num6 = num3;
					if (num5 <= num6)
					{
						m_oReceivedTagMemoryData[num4] = Data[num4 + 5];
						num4++;
						continue;
					}
					break;
				}
				break;
			}
			case 39:
			case 54:
				PopulateGrid(ForClearGrid: false);
				break;
			case 35:
			case 36:
			case 37:
			case 38:
			case 40:
			case 42:
			case 43:
			case 44:
			case 45:
			case 46:
			case 47:
			case 48:
			case 49:
			case 50:
			case 51:
			case 52:
			case 53:
				break;
			}
		}
	}

	private string CalcTagRssi(byte[] Data)
	{
		checked
		{
			int num = Data[Data.Length - 7];
			int num2 = Data[Data.Length - 6];
			int num3 = Data[Data.Length - 5];
			int num4 = Data[Data.Length - 4];
			double num5 = 20.0 * Math.Log10(num) - (double)num3 - 33.0 - 30.0;
			double num6 = 20.0 * Math.Log10(num2) - (double)num4 - 33.0 - 30.0;
			num5 = Math.Pow(10.0, num5 / 20.0);
			num6 = Math.Pow(10.0, num6 / 20.0);
			double num7 = Math.Sqrt(Math.Pow(num5, 2.0) + Math.Pow(num6, 2.0));
			return $"{20.0 * Math.Log10(num7):0.0}";
		}
	}

	private void frmRFIDControl_FormClosed(object sender, FormClosedEventArgs e)
	{
		try
		{
			Sio.Instance.EventPortClosed -= [SpecialName] [DebuggerStepThrough] (object obj, StringEventArg stringEventArg) =>
			{
				DspCloseMsg();
			};
			RcpProtocol.Instance.RxRspParsed -= RxRspEventReceived;
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmRFIDControl_FormClosing(object sender, FormClosingEventArgs e)
	{
		try
		{
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmRFIDControl_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if ((e.Control && e.KeyCode == Keys.X) ? true : false)
			{
				btnClose.PerformClick();
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmRFIDControl_Load(object sender, EventArgs e)
	{
		try
		{
			Icon = Icon.FromHandle(((Bitmap)ModUtlVariables.gobjMyImageListForOperationBar.Images["Candela2"]).GetHicon());
			HelperSioSerialize helperSioSerialize = new HelperSioSerialize(oData);
			helperSioSerialize.LoadConfig();
			oData = helperSioSerialize.oData;
			PopulateGrid(ForClearGrid: true);
			Sio.Instance.EventPortClosed += [SpecialName] [DebuggerStepThrough] (object obj, StringEventArg stringEventArg) =>
			{
				DspCloseMsg();
			};
			RcpProtocol.Instance.RxRspParsed += RxRspEventReceived;
			Timer1.Start();
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnClearGrid_Click(object sender, EventArgs e)
	{
		try
		{
			PopulateGrid(ForClearGrid: true);
			RFIDString = "";
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void PopulateGrid(bool ForClearGrid)
	{
		try
		{
			if ((!ForClearGrid && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(RFIDString, "", TextCompare: false) == 0) ? true : false)
			{
				return;
			}
			string text = "SELECT   tblProductRFID.RFID, CASE WHEN IsNull(IsAssortmentEnabled, 0) = 0 THEN  tblDefProducts.Product_number  ELSE  tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code END AS [Product Code],";
			text += " tblDefProducts.Item_Name as [Product Name], tblProductRFID.ProductItemID, isnull(ShopId,0) as Flag, isnull(ShopId,0) as PreviousLocationID FROM tblProductItem INNER JOIN ";
			text += " tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id INNER JOIN ";
			text += " tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN ";
			text += " tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN ";
			text += " tblProductRFID ON tblProductItem.Product_Item_ID = tblProductRFID.ProductItemID Inner join ";
			text += " tblDefLineItems ON tblDefLineItems.Line_Item_ID = tblDefProducts.Line_Item_ID";
			text = ((!ForClearGrid) ? (text + " where tblProductRFID.RFID in (" + RFIDString.Trim().Substring(0, checked(RFIDString.Length - 1)) + ") ") : (text + " where 1=0"));
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(FilterTags, string.Empty, TextCompare: false) != 0)
			{
				text += FilterTags;
			}
			DataTable dataTable = new DAL.DALReports().GetDataTable(text);
			if (((grdHelp.RowCount == 0) | ForClearGrid) && dataTable != null)
			{
				grdHelp.DataSource = dataTable;
				grdHelp.RetrieveStructure();
				ApplyGridSettings();
				return;
			}
			DataTable dataTable2 = (DataTable)grdHelp.DataSource;
			foreach (DataRow row in dataTable2.Rows)
			{
				if (dataTable != null)
				{
					DataRow[] array = dataTable.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("RFID='", row[0]), "'")));
					if ((array != null && array.Length > 0) ? true : false)
					{
						row[1] = RuntimeHelpers.GetObjectValue(array[0][1]);
						row[2] = RuntimeHelpers.GetObjectValue(array[0][2]);
						row[3] = RuntimeHelpers.GetObjectValue(array[0][3]);
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(array[0][4], ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, TextCompare: false))
						{
							row[4] = 1;
						}
						else
						{
							row[4] = 0;
						}
						row[5] = RuntimeHelpers.GetObjectValue(array[0][5]);
					}
					else
					{
						row[1] = "Undefined";
						row[2] = "Undefined";
					}
				}
				else
				{
					row[1] = "Undefined";
					row[2] = "Undefined";
				}
			}
			dataTable2.AcceptChanges();
			grdHelp.DataSource = dataTable2;
			grdHelp.RetrieveStructure();
			ApplyGridSettings();
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			MessageBox.Show(ex3.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void ApplyGridSettings()
	{
		try
		{
			grdHelp.RootTable.Columns[3].Visible = false;
			grdHelp.RootTable.Columns[3].FormatString = "";
			grdHelp.RootTable.Columns[1].Width = 190;
			grdHelp.RootTable.Columns[2].Width = 200;
			grdHelp.RootTable.Columns[0].Width = 300;
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			throw ex3;
		}
	}

	private void btnClose_Click(object sender, EventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(btnReadRFID.Text, "Stop Reading", TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Please stop reading first.");
				return;
			}
			DataRow[] array = ((DataTable)grdHelp.DataSource).Select("[Product Code]='Undefined'");
			if (array.Length > 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNotScannedTags") + Conversions.ToString(array.Length));
				return;
			}
			FillModel();
			Dispose();
			Sio.Instance.EventPortClosed -= [SpecialName] [DebuggerStepThrough] (object obj, StringEventArg stringEventArg) =>
			{
				DspCloseMsg();
			};
			RcpProtocol.Instance.RxRspParsed -= RxRspEventReceived;
			if (dtRFIDs != null)
			{
				if (dtRFIDs.Rows.Count > 0)
				{
					DialogResult = DialogResult.OK;
				}
				else
				{
					DialogResult = DialogResult.No;
				}
			}
			else
			{
				DialogResult = DialogResult.No;
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void FillModel()
	{
		try
		{
			if (grdHelp.RecordCount > 0)
			{
				DataTable dataTable = (DataTable)grdHelp.DataSource;
				dataTable.AcceptChanges();
				dtRFIDs = new DataTable();
				dtRFIDs = dataTable;
				DataColumn dataColumn = new DataColumn();
				dataColumn.DataType = typeof(string);
				if (!dtRFIDs.Columns.Contains("Status"))
				{
					dataColumn.ColumnName = "Status";
					dataColumn.DefaultValue = "New";
					dtRFIDs.Columns.Add(dataColumn);
				}
				Tag = dtRFIDs;
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			throw ex3;
		}
	}

	private void btnHelpCard_Click(object sender, EventArgs e)
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(ModUtlGlobalFunctions.GetMessageString("gMsgRFIDLoaderHelpGeneral"));
			Button button = btnHelpCard;
			string caption = stringBuilder.ToString();
			Point location = new Point(checked(btnHelpCard.Location.X + 160), 175);
			Help.ShowPopup(button, caption, location);
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnFile_Click(object sender, EventArgs e)
	{
		OpenFileDialog1.FileName = "";
		OpenFileDialog1.Filter = "Text Files|*.txt";
		try
		{
			ModUtlGlobalFunctions.ShowProgressBar("Loading....");
			if (OpenFileDialog1.ShowDialog() == DialogResult.OK && OpenFileDialog1.FileName.Contains(".txt"))
			{
				GetTextFileData();
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			ModUtlGlobalFunctions.EndProgressBar();
		}
	}

	public void GetTextFileData()
	{
		try
		{
			Cursor = Cursors.WaitCursor;
			DataSet dataSet = global::Utility.Utility.ReadTextFile(OpenFileDialog1.FileName);
			if (dataSet == null)
			{
				return;
			}
			DataTable dataTable = dataSet.Tables["MyDataTable"];
			StringBuilder stringBuilder = new StringBuilder();
			DataTable dataTable2 = (DataTable)grdHelp.DataSource;
			string text = string.Empty;
			foreach (DataRow row in dataTable.Rows)
			{
				string strSql = "Select RFID from tblProductRFID where RFID in('" + row[0].ToString().Trim() + "')";
				DataRow dataRow2 = new DALReports().ReturnDataRow(strSql);
				if (dataRow2 != null)
				{
					RFIDString = RFIDString + "'" + row[0].ToString().Trim() + "',";
					DataRow[] array = dataTable2.Select("RFID='" + row[0].ToString().Trim() + "'");
					if (array.Length == 0)
					{
						DataRow dataRow3 = dataTable2.NewRow();
						dataRow3[0] = row[0].ToString().Trim();
						dataTable2.Rows.Add(dataRow3);
						grdHelp.DataSource = dataTable2;
						grdHelp.RetrieveStructure();
						ApplyGridSettings();
					}
				}
				else
				{
					text = text + "\r\n " + row[0].ToString().Trim() + " ";
				}
			}
			PopulateGrid(ForClearGrid: false);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, string.Empty, TextCompare: false) != 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Invalid Tags: \r\n" + text);
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			Cursor = Cursors.Arrow;
		}
	}
}
