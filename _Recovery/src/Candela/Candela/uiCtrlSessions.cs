using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAL;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;

namespace Candela;

[DesignerGenerated]
public class uiCtrlSessions : UserControl
{
	public delegate void UpdateData(uiCtrlSessions sender);

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnViewSessions")]
	private Button _btnViewSessions;

	[AccessedThroughProperty("btnMergeAllSessions")]
	private Button _btnMergeAllSessions;

	[AccessedThroughProperty("btnOpenMergedSessions")]
	private Button _btnOpenMergedSessions;

	[AccessedThroughProperty("btnNewSession")]
	private Button _btnNewSession;

	private string _UseFor;

	private DataTable _TblUpdates;

	private PhysicalInventoryChecks _PhysicalInvChecks;

	private SupplierInvoice _SupplierInvoice;

	private string _Action;

	private DataTable _DispatchProducts;

	private string _STRAction;

	public string _SessionIds;

	private bool _ResetPhysical;

	internal virtual Button btnViewSessions
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnViewSessions;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnViewSessions_Click;
			if (_btnViewSessions != null)
			{
				_btnViewSessions.Click -= value2;
			}
			_btnViewSessions = value;
			if (_btnViewSessions != null)
			{
				_btnViewSessions.Click += value2;
			}
		}
	}

	internal virtual Button btnMergeAllSessions
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnMergeAllSessions;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnMergeAllSessions_Click;
			if (_btnMergeAllSessions != null)
			{
				_btnMergeAllSessions.Click -= value2;
			}
			_btnMergeAllSessions = value;
			if (_btnMergeAllSessions != null)
			{
				_btnMergeAllSessions.Click += value2;
			}
		}
	}

	internal virtual Button btnOpenMergedSessions
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnOpenMergedSessions;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnOpenMergedSessions_Click;
			if (_btnOpenMergedSessions != null)
			{
				_btnOpenMergedSessions.Click -= value2;
			}
			_btnOpenMergedSessions = value;
			if (_btnOpenMergedSessions != null)
			{
				_btnOpenMergedSessions.Click += value2;
			}
		}
	}

	internal virtual Button btnNewSession
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnNewSession;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnNewSession_Click;
			if (_btnNewSession != null)
			{
				_btnNewSession.Click -= value2;
			}
			_btnNewSession = value;
			if (_btnNewSession != null)
			{
				_btnNewSession.Click += value2;
			}
		}
	}

	public string UseFor
	{
		get
		{
			return _UseFor;
		}
		set
		{
			_UseFor = value;
		}
	}

	public DataTable TblUpdates
	{
		get
		{
			return _TblUpdates;
		}
		set
		{
			_TblUpdates = value;
		}
	}

	public PhysicalInventoryChecks PhysicalInvChecks
	{
		get
		{
			return _PhysicalInvChecks;
		}
		set
		{
			_PhysicalInvChecks = value;
		}
	}

	public string Action
	{
		get
		{
			return _Action;
		}
		set
		{
			_Action = value;
		}
	}

	public DataTable DispatchProducts
	{
		get
		{
			return _DispatchProducts;
		}
		set
		{
			_DispatchProducts = value;
		}
	}

	public SupplierInvoice SupplierInvoice
	{
		get
		{
			return _SupplierInvoice;
		}
		set
		{
			_SupplierInvoice = value;
		}
	}

	public string STRAction
	{
		get
		{
			return _STRAction;
		}
		set
		{
			_STRAction = value;
		}
	}

	public bool ResetPhysical
	{
		get
		{
			return _ResetPhysical;
		}
		set
		{
			_ResetPhysical = value;
		}
	}

	[method: DebuggerNonUserCode]
	public event UpdateData GetUpdatedData;

	public uiCtrlSessions()
	{
		__ENCAddToList(this);
		_SessionIds = string.Empty;
		_ResetPhysical = false;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.uiCtrlSessions));
		this.btnViewSessions = new System.Windows.Forms.Button();
		this.btnMergeAllSessions = new System.Windows.Forms.Button();
		this.btnOpenMergedSessions = new System.Windows.Forms.Button();
		this.btnNewSession = new System.Windows.Forms.Button();
		this.SuspendLayout();
		this.btnViewSessions.Image = (System.Drawing.Image)resources.GetObject("btnViewSessions.Image");
		System.Windows.Forms.Button button = this.btnViewSessions;
		System.Drawing.Point location = new System.Drawing.Point(42, 1);
		button.Location = location;
		this.btnViewSessions.Name = "btnViewSessions";
		System.Windows.Forms.Button button2 = this.btnViewSessions;
		System.Drawing.Size size = new System.Drawing.Size(30, 27);
		button2.Size = size;
		this.btnViewSessions.TabIndex = 38;
		this.btnViewSessions.Tag = "Hide Text";
		this.btnViewSessions.UseVisualStyleBackColor = true;
		this.btnMergeAllSessions.Image = (System.Drawing.Image)resources.GetObject("btnMergeAllSessions.Image");
		System.Windows.Forms.Button button3 = this.btnMergeAllSessions;
		location = new System.Drawing.Point(78, 1);
		button3.Location = location;
		this.btnMergeAllSessions.Name = "btnMergeAllSessions";
		System.Windows.Forms.Button button4 = this.btnMergeAllSessions;
		size = new System.Drawing.Size(30, 27);
		button4.Size = size;
		this.btnMergeAllSessions.TabIndex = 37;
		this.btnMergeAllSessions.Tag = "Hide Text";
		this.btnMergeAllSessions.UseVisualStyleBackColor = true;
		this.btnOpenMergedSessions.Image = (System.Drawing.Image)resources.GetObject("btnOpenMergedSessions.Image");
		System.Windows.Forms.Button button5 = this.btnOpenMergedSessions;
		location = new System.Drawing.Point(114, 1);
		button5.Location = location;
		this.btnOpenMergedSessions.Name = "btnOpenMergedSessions";
		System.Windows.Forms.Button button6 = this.btnOpenMergedSessions;
		size = new System.Drawing.Size(30, 27);
		button6.Size = size;
		this.btnOpenMergedSessions.TabIndex = 36;
		this.btnOpenMergedSessions.Tag = "Hide Text";
		this.btnOpenMergedSessions.UseVisualStyleBackColor = true;
		this.btnNewSession.Image = (System.Drawing.Image)resources.GetObject("btnNewSession.Image");
		System.Windows.Forms.Button button7 = this.btnNewSession;
		location = new System.Drawing.Point(6, 1);
		button7.Location = location;
		this.btnNewSession.Name = "btnNewSession";
		System.Windows.Forms.Button button8 = this.btnNewSession;
		size = new System.Drawing.Size(30, 27);
		button8.Size = size;
		this.btnNewSession.TabIndex = 35;
		this.btnNewSession.Tag = "Hide Text";
		this.btnNewSession.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.Controls.Add(this.btnViewSessions);
		this.Controls.Add(this.btnMergeAllSessions);
		this.Controls.Add(this.btnOpenMergedSessions);
		this.Controls.Add(this.btnNewSession);
		this.Name = "uiCtrlSessions";
		size = new System.Drawing.Size(154, 29);
		this.Size = size;
		this.ResumeLayout(false);
	}

	private void btnNewSession_Click(object sender, EventArgs e)
	{
		try
		{
			frmPhysicalAuditSession frmPhysicalAuditSession2 = new frmPhysicalAuditSession();
			frmPhysicalAuditSession2.UseFor = _UseFor;
			frmPhysicalAuditSession2.PhysicalInvChecks = _PhysicalInvChecks;
			frmPhysicalAuditSession2.DispatchProducts = _DispatchProducts;
			frmPhysicalAuditSession2.SupplierInvoice = _SupplierInvoice;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(_UseFor, "Physical Audit", TextCompare: false) == 0)
			{
				if (_PhysicalInvChecks == null)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoOpenAuditExist"));
					return;
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(_UseFor, "GRN", TextCompare: false) != 0)
			{
			}
			Application.DoEvents();
			ModUtlGlobalFunctions.ApplyStyleSheet(frmPhysicalAuditSession2, Conversions.ToString(55));
			frmPhysicalAuditSession2.ShowDialog();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnViewSessions_Click(object sender, EventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(_UseFor, "Physical Audit", TextCompare: false) == 0)
			{
				if (_PhysicalInvChecks == null)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoOpenAuditExist"));
					return;
				}
			}
			else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(_UseFor, "GRN", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(_UseFor, "Purchase Order", TextCompare: false) == 0))
			{
				if (new PhysicalAuditSessionsDAL().GetSessionCount(Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID), "All", _UseFor) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoSavedSessionExist"));
					return;
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(_UseFor, "Process STR", TextCompare: false) == 0)
			{
				string sTRType = "";
				if (PhysicalInvChecks != null)
				{
					sTRType = Strings.Right(PhysicalInvChecks.SessionSTR, 1);
				}
				if (new PhysicalAuditSessionsDAL().GetSessionCount(Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID), "All", _UseFor, sTRType) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoSavedSessionExist"));
					return;
				}
			}
			frmSessionOperations frmSessionOperations2 = new frmSessionOperations();
			frmSessionOperations2.ShowInTaskbar = false;
			ModUtlGlobalFunctions.ApplyStyleSheet(frmSessionOperations2, Name);
			frmSessionOperations2.UseFor = _UseFor;
			frmSessionOperations2.SelectedTab = frmSessionOperations.EnumTabPages.ViewAllSessions;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(_UseFor, "Physical Audit", TextCompare: false) == 0)
			{
				frmSessionOperations2.PhysicalInvChecks = _PhysicalInvChecks;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(UseFor, "GRN", TextCompare: false) == 0)
			{
				frmSessionOperations2.SupplierInvoice = _SupplierInvoice;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(_UseFor, "Process STR", TextCompare: false) == 0)
			{
				frmSessionOperations2.PhysicalInvChecks = _PhysicalInvChecks;
				frmSessionOperations2.STRAction = _STRAction;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(_UseFor, "Purchase Return", TextCompare: false) == 0)
			{
				frmSessionOperations2.SupplierInvoice = _SupplierInvoice;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(_UseFor, "Purchase Order", TextCompare: false) == 0)
			{
				frmSessionOperations2.SupplierInvoice = _SupplierInvoice;
			}
			frmSessionOperations2.ShowDialog();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnMergeAllSessions_Click(object sender, EventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(_UseFor, "Physical Audit", TextCompare: false) == 0)
			{
				if (_PhysicalInvChecks == null)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoOpenAuditExist"));
					return;
				}
				_UseFor = "Physical Audit";
				if (new PhysicalAuditSessionsDAL().GetSessionCount(Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID), "Open", _UseFor) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoOpenedSessionExist"));
					return;
				}
			}
			else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(_UseFor, "GRN", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(_UseFor, "Purchase Order", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(_UseFor, "Purchase Return", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(_UseFor, "Physical Audit", TextCompare: false) == 0))
			{
				if (new PhysicalAuditSessionsDAL().GetSessionCount(Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID), "Open", _UseFor) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoOpenedSessionExist"));
					return;
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(_UseFor, "Process STR", TextCompare: false) == 0)
			{
				string sTRType = "";
				if (PhysicalInvChecks != null)
				{
					sTRType = Strings.Right(PhysicalInvChecks.SessionSTR, 1);
				}
				if (new PhysicalAuditSessionsDAL().GetSessionCount(Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID), "Open", _UseFor, sTRType) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoSavedSessionExist"));
					return;
				}
			}
			frmSessionOperations frmSessionOperations2 = new frmSessionOperations();
			frmSessionOperations2.UseFor = _UseFor;
			frmSessionOperations2.STRAction = _STRAction;
			frmSessionOperations2.PhysicalInvChecks = _PhysicalInvChecks;
			frmSessionOperations2.SelectedTab = frmSessionOperations.EnumTabPages.MergeSessions;
			ModUtlGlobalFunctions.ApplyStyleSheet(frmSessionOperations2, Name);
			DialogResult dialogResult = frmSessionOperations2.ShowDialog();
			if (dialogResult == DialogResult.OK)
			{
				_TblUpdates = frmSessionOperations2.TblQuantity;
				_Action = frmSessionOperations2.Action;
				_SessionIds = frmSessionOperations2._SessionIds;
				_ResetPhysical = frmSessionOperations2.chkReset.Checked;
			}
			if (frmSessionOperations2.UpdateData)
			{
				GetUpdatedData?.Invoke(this);
			}
			frmSessionOperations2.Dispose();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw new Exception("File Name : uiCtrlSession.vb   Function Name : btnMergeAllSessions_Click  Exception : " + ex2.Message);
		}
	}

	private void btnOpenMergedSessions_Click(object sender, EventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(_UseFor, "Physical Audit", TextCompare: false) == 0)
			{
				if (_PhysicalInvChecks == null)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoOpenAuditExist"));
					return;
				}
			}
			else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(_UseFor, "GRN", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(_UseFor, "Purchase Order", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(_UseFor, "Purchase Return", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(_UseFor, "Physical Audit", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(_UseFor, "Process STR", TextCompare: false) == 0))
			{
				string sTRType = "";
				if (PhysicalInvChecks != null)
				{
					sTRType = Strings.Right(PhysicalInvChecks.SessionSTR, 1);
				}
				if (new PhysicalAuditSessionsDAL().GetSessionCount(Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID), "Merge", _UseFor, sTRType) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoMergedSessionExist"));
					return;
				}
			}
			frmSessionOperations frmSessionOperations2 = new frmSessionOperations();
			frmSessionOperations2.UseFor = _UseFor;
			frmSessionOperations2.STRAction = _STRAction;
			frmSessionOperations2.PhysicalInvChecks = _PhysicalInvChecks;
			frmSessionOperations2.SelectedTab = frmSessionOperations.EnumTabPages.OpenMergedSessions;
			ModUtlGlobalFunctions.ApplyStyleSheet(frmSessionOperations2, Name);
			DialogResult dialogResult = frmSessionOperations2.ShowDialog();
			if (dialogResult == DialogResult.OK)
			{
				_TblUpdates = frmSessionOperations2.TblQuantity;
				_Action = frmSessionOperations2.Action;
				_SessionIds = frmSessionOperations2._SessionIds;
				_ResetPhysical = frmSessionOperations2.chkReset.Checked;
			}
			if (frmSessionOperations2.UpdateData)
			{
				GetUpdatedData?.Invoke(this);
			}
			frmSessionOperations2.Dispose();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw new Exception("File Name : uiCtrlSessions.vb   Function Name : btnOpenMergedSessions_Click  Exception : " + ex2.Message);
		}
	}
}
