using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Candela;

[DesignerGenerated]
public class uiCtrlScreenLock : UserControl
{
	public delegate void OnLogin();

	public enum EnumFormName
	{
		Sales,
		GRN,
		GRNMatrix,
		PO,
		POMatrix,
		Purchase_Return,
		Purchase_Return_Matrix
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnLockScreen")]
	private Button _btnLockScreen;

	[AccessedThroughProperty("ImageList1")]
	private ImageList _ImageList1;

	private EnumFormName _FormName;

	internal virtual Button btnLockScreen
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnLockScreen;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnLockScreen_Click;
			if (_btnLockScreen != null)
			{
				_btnLockScreen.Click -= value2;
			}
			_btnLockScreen = value;
			if (_btnLockScreen != null)
			{
				_btnLockScreen.Click += value2;
			}
		}
	}

	internal virtual ImageList ImageList1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ImageList1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ImageList1 = value;
		}
	}

	public EnumFormName FormName
	{
		get
		{
			return _FormName;
		}
		set
		{
			_FormName = value;
		}
	}

	[method: DebuggerNonUserCode]
	public event OnLogin GetLogIn;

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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.uiCtrlScreenLock));
		this.btnLockScreen = new System.Windows.Forms.Button();
		this.ImageList1 = new System.Windows.Forms.ImageList(this.components);
		this.SuspendLayout();
		this.btnLockScreen.Dock = System.Windows.Forms.DockStyle.Fill;
		this.btnLockScreen.ImageIndex = 0;
		this.btnLockScreen.ImageList = this.ImageList1;
		System.Windows.Forms.Button button = this.btnLockScreen;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		button.Location = location;
		this.btnLockScreen.Name = "btnLockScreen";
		System.Windows.Forms.Button button2 = this.btnLockScreen;
		System.Drawing.Size size = new System.Drawing.Size(32, 32);
		button2.Size = size;
		this.btnLockScreen.TabIndex = 55;
		this.btnLockScreen.Tag = "HideText";
		this.btnLockScreen.UseVisualStyleBackColor = true;
		this.ImageList1.ImageStream = (System.Windows.Forms.ImageListStreamer)resources.GetObject("ImageList1.ImageStream");
		this.ImageList1.TransparentColor = System.Drawing.Color.Transparent;
		this.ImageList1.Images.SetKeyName(0, "LockScreen.ico");
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.Controls.Add(this.btnLockScreen);
		this.Name = "uiCtrlScreenLock";
		size = new System.Drawing.Size(32, 32);
		this.Size = size;
		this.ResumeLayout(false);
	}

	private void btnLockScreen_Click(object sender, EventArgs e)
	{
		try
		{
			frmScreenLock frmScreenLock2 = new frmScreenLock();
			frmScreenLock2.ShowInTaskbar = false;
			frmScreenLock2.Visible = false;
			frmScreenLock2.ShowDialog();
			frmScreenLock2.Close();
			frmScreenLock2 = null;
			if (ParentForm != null)
			{
				ParentForm.MdiParent.BringToFront();
				GetLogIn?.Invoke();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void uiCtrlScreenLock_Resize(object sender, EventArgs e)
	{
	}

	public uiCtrlScreenLock()
	{
		base.Resize += uiCtrlScreenLock_Resize;
		__ENCAddToList(this);
		InitializeComponent();
	}
}
