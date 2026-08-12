using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Candela.My;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using SMSUtility;
using Utility;

namespace Candela;

[DesignerGenerated]
public class SMSProgressBar : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TableLayoutPanel1")]
	private TableLayoutPanel _TableLayoutPanel1;

	[AccessedThroughProperty("OK_Button")]
	private Button _OK_Button;

	[AccessedThroughProperty("Cancel_Button")]
	private Button _Cancel_Button;

	[AccessedThroughProperty("PictureBox1")]
	private PictureBox _PictureBox1;

	[AccessedThroughProperty("GridEX1")]
	private GridEX _GridEX1;

	[AccessedThroughProperty("Timer1")]
	private Timer _Timer1;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("ComboBox1")]
	private ComboBox _ComboBox1;

	private ClassSMS smsCLS;

	public string Str_MobileNos;

	public string str_MessageText;

	/// 24-08-2012         Farooq ul hassan        cr # 3879 
	public string Messagetype;

	private SMSLogDAL objSMSDAL;

	public bool DeliveryReport;

	public bool MessageSent;

	private DataTable DtResults;

	private bool FilterData;

	private bool StopSending;

	private string StrMobile;

	private int CurrentIndex;

	internal virtual TableLayoutPanel TableLayoutPanel1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TableLayoutPanel1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TableLayoutPanel1 = value;
		}
	}

	internal virtual Button OK_Button
	{
		[DebuggerNonUserCode]
		get
		{
			return _OK_Button;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = OK_Button_Click;
			if (_OK_Button != null)
			{
				_OK_Button.Click -= value2;
			}
			_OK_Button = value;
			if (_OK_Button != null)
			{
				_OK_Button.Click += value2;
			}
		}
	}

	internal virtual Button Cancel_Button
	{
		[DebuggerNonUserCode]
		get
		{
			return _Cancel_Button;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Cancel_Button_Click;
			if (_Cancel_Button != null)
			{
				_Cancel_Button.Click -= value2;
			}
			_Cancel_Button = value;
			if (_Cancel_Button != null)
			{
				_Cancel_Button.Click += value2;
			}
		}
	}

	internal virtual PictureBox PictureBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _PictureBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PictureBox1 = value;
		}
	}

	internal virtual GridEX GridEX1
	{
		[DebuggerNonUserCode]
		get
		{
			return _GridEX1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			RowLoadEventHandler value2 = GridEX1_LoadingRow;
			if (_GridEX1 != null)
			{
				_GridEX1.LoadingRow -= value2;
			}
			_GridEX1 = value;
			if (_GridEX1 != null)
			{
				_GridEX1.LoadingRow += value2;
			}
		}
	}

	internal virtual Timer Timer1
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
			EventHandler value2 = Timer1_Tick;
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

	internal virtual Label Label1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label1 = value;
		}
	}

	internal virtual ComboBox ComboBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ComboBox1_SelectedIndexChanged;
			if (_ComboBox1 != null)
			{
				_ComboBox1.SelectedIndexChanged -= value2;
			}
			_ComboBox1 = value;
			if (_ComboBox1 != null)
			{
				_ComboBox1.SelectedIndexChanged += value2;
			}
		}
	}

	public SMSProgressBar()
	{
		base.Load += SMSProgressBar_Load;
		__ENCAddToList(this);
		smsCLS = new ClassSMS();
		Str_MobileNos = string.Empty;
		str_MessageText = string.Empty;
		Messagetype = string.Empty;
		objSMSDAL = new SMSLogDAL();
		DeliveryReport = false;
		MessageSent = false;
		DtResults = new DataTable("Dtab");
		FilterData = false;
		StopSending = false;
		CurrentIndex = 0;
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
		if ((disposing && components != null) ? true : false)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		this.components = new System.ComponentModel.Container();
		Janus.Windows.GridEX.GridEXLayout gridEXLayout = new Janus.Windows.GridEX.GridEXLayout();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.SMSProgressBar));
		this.TableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
		this.OK_Button = new System.Windows.Forms.Button();
		this.Cancel_Button = new System.Windows.Forms.Button();
		this.GridEX1 = new Janus.Windows.GridEX.GridEX();
		this.Timer1 = new System.Windows.Forms.Timer(this.components);
		this.Label1 = new System.Windows.Forms.Label();
		this.ComboBox1 = new System.Windows.Forms.ComboBox();
		this.PictureBox1 = new System.Windows.Forms.PictureBox();
		this.TableLayoutPanel1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.GridEX1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.PictureBox1).BeginInit();
		this.SuspendLayout();
		this.TableLayoutPanel1.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.TableLayoutPanel1.ColumnCount = 2;
		this.TableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50f));
		this.TableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50f));
		this.TableLayoutPanel1.Controls.Add(this.OK_Button, 0, 0);
		this.TableLayoutPanel1.Controls.Add(this.Cancel_Button, 1, 0);
		System.Windows.Forms.TableLayoutPanel tableLayoutPanel = this.TableLayoutPanel1;
		System.Drawing.Point location = new System.Drawing.Point(357, 334);
		tableLayoutPanel.Location = location;
		this.TableLayoutPanel1.Name = "TableLayoutPanel1";
		this.TableLayoutPanel1.RowCount = 1;
		this.TableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50f));
		System.Windows.Forms.TableLayoutPanel tableLayoutPanel2 = this.TableLayoutPanel1;
		System.Drawing.Size size = new System.Drawing.Size(146, 29);
		tableLayoutPanel2.Size = size;
		this.TableLayoutPanel1.TabIndex = 0;
		this.OK_Button.Anchor = System.Windows.Forms.AnchorStyles.None;
		System.Windows.Forms.Button oK_Button = this.OK_Button;
		location = new System.Drawing.Point(3, 3);
		oK_Button.Location = location;
		this.OK_Button.Name = "OK_Button";
		System.Windows.Forms.Button oK_Button2 = this.OK_Button;
		size = new System.Drawing.Size(67, 23);
		oK_Button2.Size = size;
		this.OK_Button.TabIndex = 0;
		this.OK_Button.Text = "Stop";
		this.Cancel_Button.Anchor = System.Windows.Forms.AnchorStyles.None;
		System.Windows.Forms.Button cancel_Button = this.Cancel_Button;
		location = new System.Drawing.Point(76, 3);
		cancel_Button.Location = location;
		this.Cancel_Button.Name = "Cancel_Button";
		System.Windows.Forms.Button cancel_Button2 = this.Cancel_Button;
		size = new System.Drawing.Size(67, 23);
		cancel_Button2.Size = size;
		this.Cancel_Button.TabIndex = 1;
		this.Cancel_Button.Text = "Resend";
		gridEXLayout.LayoutString = resources.GetString("GridEXLayout1.LayoutString");
		this.GridEX1.DesignTimeLayout = gridEXLayout;
		this.GridEX1.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.GridEX1.Enabled = false;
		this.GridEX1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.GridEX1.GroupByBoxVisible = false;
		Janus.Windows.GridEX.GridEX gridEX = this.GridEX1;
		location = new System.Drawing.Point(12, 40);
		gridEX.Location = location;
		this.GridEX1.Name = "GridEX1";
		Janus.Windows.GridEX.GridEX gridEX2 = this.GridEX1;
		size = new System.Drawing.Size(491, 291);
		gridEX2.Size = size;
		this.GridEX1.TabIndex = 2;
		this.GridEX1.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2003;
		this.Timer1.Interval = 2500;
		this.Label1.ForeColor = System.Drawing.Color.Navy;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(12, 4);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(491, 31);
		label2.Size = size;
		this.Label1.TabIndex = 3;
		this.Label1.Visible = false;
		this.ComboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ComboBox1.FormattingEnabled = true;
		this.ComboBox1.Items.AddRange(new object[3] { "< Display All Records >", "Display Unsuccessfull", "Display Successfull" });
		System.Windows.Forms.ComboBox comboBox = this.ComboBox1;
		location = new System.Drawing.Point(12, 338);
		comboBox.Location = location;
		this.ComboBox1.Name = "ComboBox1";
		System.Windows.Forms.ComboBox comboBox2 = this.ComboBox1;
		size = new System.Drawing.Size(137, 21);
		comboBox2.Size = size;
		this.ComboBox1.TabIndex = 4;
		this.PictureBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.PictureBox pictureBox = this.PictureBox1;
		location = new System.Drawing.Point(12, 12);
		pictureBox.Location = location;
		this.PictureBox1.Name = "PictureBox1";
		System.Windows.Forms.PictureBox pictureBox2 = this.PictureBox1;
		size = new System.Drawing.Size(491, 22);
		pictureBox2.Size = size;
		this.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
		this.PictureBox1.TabIndex = 1;
		this.PictureBox1.TabStop = false;
		this.AcceptButton = this.OK_Button;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(515, 375);
		this.ClientSize = size;
		this.Controls.Add(this.ComboBox1);
		this.Controls.Add(this.GridEX1);
		this.Controls.Add(this.PictureBox1);
		this.Controls.Add(this.TableLayoutPanel1);
		this.Controls.Add(this.Label1);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "SMSProgressBar";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Sending Message Please Wait ...";
		this.TableLayoutPanel1.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.GridEX1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.PictureBox1).EndInit();
		this.ResumeLayout(false);
	}

	private void OK_Button_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(OK_Button.Text, "Start", TextCompare: false) != 0)
		{
			StopSending = true;
			OK_Button.Text = "Start";
			return;
		}
		OK_Button.Text = "Stop";
		StopSending = false;
		Timer1.Enabled = true;
		Label1.Text = string.Empty;
		PictureBox1.Visible = true;
	}

	private void Cancel_Button_Click(object sender, EventArgs e)
	{
		FilterData = false;
		BuildMobile();
		Str_MobileNos = string.Empty;
		Str_MobileNos = StrMobile;
		if (Str_MobileNos.Trim().Length > 0)
		{
			DtResults.Clear();
			GridEX1.DataSource = null;
			Timer1.Enabled = true;
			Label1.Text = string.Empty;
			PictureBox1.Visible = true;
			OK_Button.Enabled = true;
			OK_Button.Text = "Stop";
		}
		else
		{
			Interaction.MsgBox("Select proper nos", MsgBoxStyle.Critical);
		}
	}

	public void BuildMobile()
	{
		StrMobile = string.Empty;
		GridEXRow[] checkedRows = GridEX1.GetCheckedRows();
		foreach (GridEXRow gridEXRow in checkedRows)
		{
			string expression = gridEXRow.Cells["MobileNo"].Text;
			expression = Strings.Replace(Strings.Replace(expression, ".", ""), " ", "");
			StrMobile = StrMobile + gridEXRow.Cells["MobileNo"].Text + "; ";
		}
		CurrentIndex = 0;
	}

	public void SetupDataTable()
	{
		try
		{
			DataColumn dataColumn = new DataColumn();
			DataColumn dataColumn2 = new DataColumn();
			DataColumn dataColumn3 = new DataColumn();
			dataColumn3.ColumnName = "Sent";
			dataColumn.ColumnName = "MobileNo";
			dataColumn2.ColumnName = "Status";
			DtResults.Columns.Add(dataColumn);
			DtResults.Columns.Add(dataColumn2);
			DtResults.Columns.Add(dataColumn3);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void AddRowInDataTable(string MobileNo, string Status)
	{
		try
		{
			DataRow dataRow = DtResults.NewRow();
			dataRow[0] = MobileNo.Trim();
			dataRow[1] = Status.Trim();
			DtResults.Rows.InsertAt(dataRow, 0);
			GridEX1.UpdateData();
			Application.DoEvents();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void SMSProgressBar_Load(object sender, EventArgs e)
	{
		try
		{
			Timer1.Enabled = true;
			ComboBox1.SelectedIndex = 0;
			SetupDataTable();
			GridEX1.TotalRow = InheritableBoolean.False;
			PictureBox1.Image = Image.FromFile(Application.StartupPath + "\\Images\\loadingAnimation.gif");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void Timer1_Tick(object sender, EventArgs e)
	{
		Timer1.Enabled = false;
		checked
		{
			try
			{
				if (Str_MobileNos.Trim().Length <= 0)
				{
					return;
				}
				string[] array = Str_MobileNos.Split(',', ';');
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				GridEX1.DataSource = DtResults;
				string[] array2 = array;
				foreach (string text in array2)
				{
					if (StopSending)
					{
						break;
					}
					if (num3 >= CurrentIndex)
					{
						if (text.Trim().Length > 0 && global::Utility.Utility.GetFilterDataFromDataTable(DtResults, "MobileNo='" + text.ToString() + "'").Count <= 0)
						{
							try
							{
								AddRowInDataTable(text, "Sending Message");
								if (!MyProject.Computer.Network.IsAvailable)
								{
									MessageBox.Show("Please Connect to the Internet First . ", "Candela");
									PictureBox1.Visible = false;
									return;
								}
								if ((Operators.CompareString(Messagetype, "", TextCompare: false) == 0) ? objSMSDAL.SendSMSToRecipientsFromAPi(global::Utility.Utility.GetSystemConfigurationValue("SMSAPIUserName"), global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("SMSAPIPassword"), "f"), text.Trim().Replace("-", "").Replace(" ", "")
									.Replace(".", ""), str_MessageText, Unicode: false, multiMessage: false, global::Utility.Utility.GetSystemConfigurationValue("BrandName"), Path.GetFullPath(Path.Combine(ModUtlVariables.gstrReportPath, ".."))) : objSMSDAL.SendSMSToRecipientsFromAPi(global::Utility.Utility.GetSystemConfigurationValue("SMSAPIUserName"), global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("SMSAPIPassword"), "f"), text.Trim().Replace("-", "").Replace(" ", "")
									.Replace(".", ""), str_MessageText, Unicode: true, multiMessage: false, global::Utility.Utility.GetSystemConfigurationValue("BrandName"), Path.GetFullPath(Path.Combine(ModUtlVariables.gstrReportPath, ".."))))
								{
									num++;
									DtResults.Rows[0][1] = "Message Sent";
									DtResults.Rows[0][2] = "True";
									GridEX1.Update();
								}
							}
							catch (Exception ex)
							{
								ProjectData.SetProjectError(ex);
								Exception ex2 = ex;
								DtResults.Rows[0][1] = "Failed: " + ex2.Message;
								DtResults.Rows[0][2] = "False";
								GridEX1.Update();
								num2++;
								ProjectData.ClearProjectError();
							}
						}
						CurrentIndex++;
					}
					num3++;
				}
				string text2 = "Message sent to " + Conversions.ToString(num) + " Contacts";
				if (num2 > 0)
				{
					text2 += "\n";
				}
				if (num2 > 0)
				{
					text2 = text2 + "Message could not send to " + Conversions.ToString(num2) + " Contacts ";
				}
				PictureBox1.Visible = false;
				Interaction.MsgBox(text2, MsgBoxStyle.Information);
				Text = "Message sending complete";
				Label1.Text = text2;
				if (num > 0)
				{
					MessageSent = true;
				}
				else
				{
					MessageSent = false;
				}
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				Interaction.MsgBox(ex4.Message, MsgBoxStyle.Critical);
				MessageSent = false;
				ProjectData.ClearProjectError();
			}
			finally
			{
				GridEX1.Enabled = true;
				Label1.Visible = true;
				FilterData = true;
				if (!StopSending)
				{
					OK_Button.Enabled = false;
				}
				StopSending = false;
			}
		}
	}

	private void ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (FilterData)
			{
				string recordFilterCriteria = ((ComboBox1.SelectedIndex == 0) ? string.Empty : ((ComboBox1.SelectedIndex != 1) ? " Sent=True" : " Sent=False"));
				GridEX1.DataSource = global::Utility.Utility.GetFilterDataFromDataTable(DtResults, recordFilterCriteria);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void GridEX1_LoadingRow(object sender, RowLoadEventArgs e)
	{
		if (e.Row.RowType == RowType.Record && Operators.CompareString(e.Row.Cells["Sent"].Text.ToString(), "False", TextCompare: false) == 0)
		{
			GridEXFormatStyle gridEXFormatStyle = new GridEXFormatStyle();
			gridEXFormatStyle.BackColor = Color.Red;
			e.Row.BeginEdit();
			e.Row.Cells["Status"].FormatStyle = gridEXFormatStyle;
			e.Row.EndEdit();
		}
	}
}
