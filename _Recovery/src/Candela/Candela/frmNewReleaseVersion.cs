using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Net;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Candela.My;
using Candela.My.Resources;
using Candela.Online_Activation;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmNewReleaseVersion : Form, IGeneral
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("btnClose")]
	private Button _btnClose;

	[AccessedThroughProperty("btnVersions")]
	private Button _btnVersions;

	[AccessedThroughProperty("btnDownload")]
	private Button _btnDownload;

	[AccessedThroughProperty("lblNewVersion")]
	private Label _lblNewVersion;

	[AccessedThroughProperty("lblCurrentVersion")]
	private Label _lblCurrentVersion;

	internal virtual GridEX grdAllRecords
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdAllRecords;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			ColumnActionEventHandler value2 = grdAllRecords_LinkClicked;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.LinkClicked -= value2;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.LinkClicked += value2;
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

	internal virtual Button btnVersions
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnVersions;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnVersions_Click;
			if (_btnVersions != null)
			{
				_btnVersions.Click -= value2;
			}
			_btnVersions = value;
			if (_btnVersions != null)
			{
				_btnVersions.Click += value2;
			}
		}
	}

	internal virtual Button btnDownload
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnDownload;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnDownload_Click;
			if (_btnDownload != null)
			{
				_btnDownload.Click -= value2;
			}
			_btnDownload = value;
			if (_btnDownload != null)
			{
				_btnDownload.Click += value2;
			}
		}
	}

	internal virtual Label lblNewVersion
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblNewVersion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblNewVersion = value;
		}
	}

	internal virtual Label lblCurrentVersion
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCurrentVersion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCurrentVersion = value;
		}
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
		Janus.Windows.GridEX.GridEXLayout gridEXLayout = new Janus.Windows.GridEX.GridEXLayout();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmNewReleaseVersion));
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.btnClose = new System.Windows.Forms.Button();
		this.btnVersions = new System.Windows.Forms.Button();
		this.btnDownload = new System.Windows.Forms.Button();
		this.lblNewVersion = new System.Windows.Forms.Label();
		this.lblCurrentVersion = new System.Windows.Forms.Label();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.SuspendLayout();
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		gridEXLayout.LayoutString = resources.GetString("grdAllRecords_DesignTimeLayout.LayoutString");
		this.grdAllRecords.DesignTimeLayout = gridEXLayout;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		System.Drawing.Point location = new System.Drawing.Point(5, 5);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		System.Drawing.Size size = new System.Drawing.Size(389, 174);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 5;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.btnClose.BackgroundImage = Candela.My.Resources.Resources.btnCancelRU;
		this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button = this.btnClose;
		location = new System.Drawing.Point(315, 185);
		button.Location = location;
		this.btnClose.Name = "btnClose";
		System.Windows.Forms.Button button2 = this.btnClose;
		size = new System.Drawing.Size(79, 34);
		button2.Size = size;
		this.btnClose.TabIndex = 6;
		this.btnClose.UseVisualStyleBackColor = true;
		this.btnVersions.BackgroundImage = Candela.My.Resources.Resources.btnPreviousVersionRU;
		this.btnVersions.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button3 = this.btnVersions;
		location = new System.Drawing.Point(4, 185);
		button3.Location = location;
		this.btnVersions.Name = "btnVersions";
		System.Windows.Forms.Button button4 = this.btnVersions;
		size = new System.Drawing.Size(188, 34);
		button4.Size = size;
		this.btnVersions.TabIndex = 7;
		this.btnVersions.UseVisualStyleBackColor = true;
		this.btnDownload.BackgroundImage = Candela.My.Resources.Resources.btnDownloadRU;
		this.btnDownload.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button5 = this.btnDownload;
		location = new System.Drawing.Point(201, 185);
		button5.Location = location;
		this.btnDownload.Name = "btnDownload";
		System.Windows.Forms.Button button6 = this.btnDownload;
		size = new System.Drawing.Size(106, 34);
		button6.Size = size;
		this.btnDownload.TabIndex = 8;
		this.btnDownload.UseVisualStyleBackColor = true;
		this.lblNewVersion.AutoSize = true;
		this.lblNewVersion.BackColor = System.Drawing.Color.Transparent;
		this.lblNewVersion.Font = new System.Drawing.Font("Verdana", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.lblNewVersion;
		location = new System.Drawing.Point(264, 83);
		label.Location = location;
		this.lblNewVersion.Name = "lblNewVersion";
		System.Windows.Forms.Label label2 = this.lblNewVersion;
		size = new System.Drawing.Size(111, 18);
		label2.Size = size;
		this.lblNewVersion.TabIndex = 9;
		this.lblNewVersion.Text = "lblNewVersion";
		this.lblCurrentVersion.AutoSize = true;
		this.lblCurrentVersion.BackColor = System.Drawing.Color.Transparent;
		this.lblCurrentVersion.Font = new System.Drawing.Font("Verdana", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.lblCurrentVersion;
		location = new System.Drawing.Point(282, 42);
		label3.Location = location;
		this.lblCurrentVersion.Name = "lblCurrentVersion";
		System.Windows.Forms.Label label4 = this.lblCurrentVersion;
		size = new System.Drawing.Size(134, 18);
		label4.Size = size;
		this.lblCurrentVersion.TabIndex = 10;
		this.lblCurrentVersion.Text = "lblCurrentVersion";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.SystemColors.ControlLight;
		this.BackgroundImage = Candela.My.Resources.Resources.ReleaseUpdate;
		this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		size = new System.Drawing.Size(400, 224);
		this.ClientSize = size;
		this.Controls.Add(this.lblCurrentVersion);
		this.Controls.Add(this.lblNewVersion);
		this.Controls.Add(this.btnDownload);
		this.Controls.Add(this.btnVersions);
		this.Controls.Add(this.btnClose);
		this.Controls.Add(this.grdAllRecords);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.Name = "frmNewReleaseVersion";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Auto Release Update";
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			lblCurrentVersion.Font = new Font("Microsoft Sans Serif", 12f, FontStyle.Bold);
			lblNewVersion.Font = new Font("Microsoft Sans Serif", 12f, FontStyle.Bold);
			lblCurrentVersion.ForeColor = Color.DarkOliveGreen;
			lblNewVersion.ForeColor = Color.DarkOliveGreen;
			grdAllRecords.RootTable.RemoveFilter();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	void IGeneral.ApplyGridSettings(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplyGridSettings
		this.ApplyGridSettings(Condition);
	}

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
	}

	void IGeneral.ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplySecurity
		this.ApplySecurity(Mode, Condition);
	}

	public bool Delete(string Condition = "")
	{
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Delete(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Delete
		return this.Delete(Condition);
	}

	public void FillCombos(string Condition = "")
	{
	}

	void IGeneral.FillCombos(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillCombos
		this.FillCombos(Condition);
	}

	public void FillModel(string Condition = "")
	{
	}

	void IGeneral.FillModel(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillModel
		this.FillModel(Condition);
	}

	public void GetAllRecords(string Condition = "")
	{
	}

	void IGeneral.GetAllRecords(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAllRecords
		this.GetAllRecords(Condition);
	}

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		bool result = default(bool);
		return result;
	}

	bool IGeneral.IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in IsValidate
		return this.IsValidate(Mode, Condition);
	}

	public void ReSetControls(string Condition = "")
	{
	}

	void IGeneral.ReSetControls(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ReSetControls
		this.ReSetControls(Condition);
	}

	public bool Save(string Condition = "")
	{
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Save(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Save
		return this.Save(Condition);
	}

	public void SetButtonImages()
	{
	}

	void IGeneral.SetButtonImages()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetButtonImages
		this.SetButtonImages();
	}

	public void SetConfigurationBaseSetting()
	{
	}

	void IGeneral.SetConfigurationBaseSetting()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetConfigurationBaseSetting
		this.SetConfigurationBaseSetting();
	}

	public void SetNavigationButtons(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
	}

	void IGeneral.SetNavigationButtons(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetNavigationButtons
		this.SetNavigationButtons(Mode, Condition);
	}

	public bool Update1(string Condition = "")
	{
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update1
		return this.Update1(Condition);
	}

	public int CheckNewRelease()
	{
		try
		{
			Testing_Service testing_Service = new Testing_Service();
			int result = 0;
			string text = testing_Service.CandelaReleases("s");
			string[] array = text.Split('|');
			string[] array2 = array[1].Split(',');
			if (Conversion.Val(array2[2].ToString()) >= Conversion.Val(Application.ProductVersion.ToString().Replace(".", "")))
			{
				result = checked((int)Math.Round(Conversion.Val(array2[2].ToString())));
			}
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetReleases()
	{
		checked
		{
			try
			{
				Testing_Service testing_Service = new Testing_Service();
				int num = 0;
				if (Operators.CompareString(global::Utility.Utility.ApplicationPlatform, "64-Bit", TextCompare: false) == 0)
				{
					num = 64;
				}
				else if (Operators.CompareString(global::Utility.Utility.ApplicationPlatform, "32-Bit", TextCompare: false) == 0)
				{
					num = 32;
				}
				else if (Operators.CompareString(global::Utility.Utility.ApplicationPlatform, "x86", TextCompare: false) == 0)
				{
					num = 86;
				}
				DataTable dataTable = new DataTable();
				DataColumn dataColumn = new DataColumn();
				dataColumn.DataType = typeof(int);
				dataColumn.ColumnName = "Sr. No";
				dataTable.Columns.Add(dataColumn);
				DataColumn dataColumn2 = new DataColumn();
				dataColumn2.DataType = typeof(string);
				dataColumn2.ColumnName = "Release";
				dataTable.Columns.Add(dataColumn2);
				DataColumn dataColumn3 = new DataColumn();
				dataColumn3.DataType = typeof(string);
				dataColumn3.ColumnName = "Download";
				dataTable.Columns.Add(dataColumn3);
				string text = testing_Service.CandelaReleases("s");
				string[] array = text.Split('|');
				int num2 = array.Length;
				int num3 = num2 - 1;
				int num4 = 1;
				while (true)
				{
					int num5 = num4;
					int num6 = num3;
					if (num5 > num6)
					{
						break;
					}
					string[] array2 = array[num4].Split(',');
					int num7 = array2.Length;
					DataRow dataRow = dataTable.NewRow();
					dataRow[0] = num4;
					dataRow[1] = array2[1];
					switch (num)
					{
					case 32:
						dataRow[2] = "Downlaod";
						dataTable.Columns[2].ExtendedProperties["Value"] = array2[2];
						break;
					case 86:
						dataRow[2] = "Downlaod";
						dataTable.Columns[2].ExtendedProperties["Value"] = array2[3];
						break;
					case 64:
						dataRow[2] = "Downlaod";
						dataTable.Columns[2].ExtendedProperties["Value"] = array2[4];
						break;
					}
					dataTable.Rows.InsertAt(dataRow, num4);
					dataTable.AcceptChanges();
					num4++;
				}
				return dataTable;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	private void frmNewReleaseVersion_Load(object sender, EventArgs e)
	{
		try
		{
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void DownloadRelease(string DownloadLink)
	{
		try
		{
			string[] array = DownloadLink.Split(',');
			int num = array.Length;
			string text = array[1];
			string text2 = array[2];
			string contents = array[3];
			string contents2 = array[4];
			string contents3 = array[5];
			int num2 = 0;
			string path = Application.StartupPath + "\\DownloadRelease.txt";
			if (Operators.CompareString(global::Utility.Utility.ApplicationPlatform, "64-Bit", TextCompare: false) == 0)
			{
				File.WriteAllText(path, contents3);
			}
			else if (Operators.CompareString(global::Utility.Utility.ApplicationPlatform, "32-Bit", TextCompare: false) == 0)
			{
				File.WriteAllText(path, contents);
			}
			else if (Operators.CompareString(global::Utility.Utility.ApplicationPlatform, "x86", TextCompare: false) == 0)
			{
				File.WriteAllText(path, contents2);
			}
			path = Application.StartupPath + "\\CandelaReleaseDownloader.exe";
			if (File.Exists(path))
			{
				Interaction.Shell(path, AppWinStyle.NormalFocus);
			}
			else
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgReleaseUpdateFileNotFound"));
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void grdAllRecords_LinkClicked(object sender, ColumnActionEventArgs e)
	{
		try
		{
			Testing_Service testing_Service = new Testing_Service();
			string text = Conversions.ToString(grdAllRecords.GetRow().Cells[1].Value);
			string[] array = text.Split('_');
			string downloadLink = testing_Service.CandelaReleaseInfo(Conversions.ToString(Conversion.Val(array[1])));
			DownloadRelease(downloadLink);
			Close();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnDownload_Click(object sender, EventArgs e)
	{
		try
		{
			Testing_Service testing_Service = new Testing_Service();
			string downloadLink = testing_Service.CandelaReleaseInfo(Conversions.ToString(Conversion.Val(lblNewVersion.Text.ToString())));
			DownloadRelease(downloadLink);
			Close();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnClose_Click(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.Visible)
			{
				grdAllRecords.Visible = false;
				btnDownload.Visible = true;
				btnVersions.Visible = true;
				lblNewVersion.Visible = true;
				lblCurrentVersion.Visible = true;
			}
			else
			{
				Close();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void btnVersions_Click(object sender, EventArgs e)
	{
		try
		{
			DataTable releases = GetReleases();
			grdAllRecords.DataSource = releases;
			grdAllRecords.RootTable.Columns[2].ColumnType = ColumnType.Link;
			grdAllRecords.Visible = true;
			btnVersions.Visible = false;
			btnDownload.Visible = false;
			lblNewVersion.Visible = false;
			lblCurrentVersion.Visible = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	public bool CheckInternetConnectivity()
	{
		bool result;
		try
		{
			Application.DoEvents();
			object obj = new WebClient();
			try
			{
				object objectValue = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(obj, null, "OpenRead", new object[1] { "http://www.google.com" }, null, null, null));
				try
				{
					Application.DoEvents();
					result = true;
				}
				finally
				{
					if (objectValue != null)
					{
						((IDisposable)objectValue).Dispose();
					}
				}
			}
			finally
			{
				if (obj != null)
				{
					((IDisposable)obj).Dispose();
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
	public frmNewReleaseVersion()
	{
		base.Load += frmNewReleaseVersion_Load;
		__ENCAddToList(this);
		try
		{
			InitializeComponent();
			DialogResult dialogResult = DialogResult.Yes;
			while (dialogResult == DialogResult.Yes)
			{
				if (CheckInternetConnectivity())
				{
					lblCurrentVersion.Text = MyProject.Application.Info.Version.ToString().Replace(".", "");
					lblNewVersion.Text = Conversions.ToString(CheckNewRelease());
					grdAllRecords.Visible = false;
					ModUtlGlobalFunctions.ApplyStyleSheet(this, Name);
					ApplyGridSettings();
					dialogResult = DialogResult.No;
				}
				else if (ModUtlVariables.gblnShowSaveConfirmationMessages)
				{
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage("Internet unavaialable. Do you want to try again?", MessageBoxDefaultButton.Button1);
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}
}
