using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Utility;

[DesignerGenerated]
public class frmDualProgressBar : Form
{
	public delegate void SetControlValueCallback();

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("lblStatus")]
	private Label _lblStatus;

	[AccessedThroughProperty("PB")]
	private ProgressBar _PB;

	[AccessedThroughProperty("lblMain")]
	private Label _lblMain;

	[AccessedThroughProperty("PBMain")]
	private ProgressBar _PBMain;

	public int TotalRows;

	private int Delay;

	public string strMessage;

	public int intLoopCount;

	public string propName;

	public object propValue;

	private int intValue;

	private int[] intReturn;

	public bool KillProcess;

	public virtual Label lblStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblStatus = value;
		}
	}

	public virtual ProgressBar PB
	{
		[DebuggerNonUserCode]
		get
		{
			return _PB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PB = value;
		}
	}

	public virtual Label lblMain
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMain;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMain = value;
		}
	}

	public virtual ProgressBar PBMain
	{
		[DebuggerNonUserCode]
		get
		{
			return _PBMain;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PBMain = value;
		}
	}

	public int Value
	{
		set
		{
			intValue = value;
		}
	}

	public int[] Return1 => intReturn;

	// C# has no syntax for parameterized property 'ReturnIndex'.
	public object get_ReturnIndex(int Index)
	{
		return intReturn[Index];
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
		this.lblStatus = new System.Windows.Forms.Label();
		this.PB = new System.Windows.Forms.ProgressBar();
		this.lblMain = new System.Windows.Forms.Label();
		this.PBMain = new System.Windows.Forms.ProgressBar();
		this.SuspendLayout();
		System.Windows.Forms.Label label = this.lblStatus;
		System.Drawing.Point location = new System.Drawing.Point(7, 33);
		label.Location = location;
		this.lblStatus.Name = "lblStatus";
		System.Windows.Forms.Label label2 = this.lblStatus;
		System.Drawing.Size size = new System.Drawing.Size(431, 17);
		label2.Size = size;
		this.lblStatus.TabIndex = 3;
		this.lblStatus.Text = "Label1";
		System.Windows.Forms.ProgressBar pB = this.PB;
		location = new System.Drawing.Point(7, 4);
		pB.Location = location;
		this.PB.Name = "PB";
		System.Windows.Forms.ProgressBar pB2 = this.PB;
		size = new System.Drawing.Size(436, 26);
		pB2.Size = size;
		this.PB.TabIndex = 2;
		System.Windows.Forms.Label label3 = this.lblMain;
		location = new System.Drawing.Point(7, 82);
		label3.Location = location;
		this.lblMain.Name = "lblMain";
		System.Windows.Forms.Label label4 = this.lblMain;
		size = new System.Drawing.Size(431, 17);
		label4.Size = size;
		this.lblMain.TabIndex = 5;
		this.lblMain.Text = "Label1";
		System.Windows.Forms.ProgressBar pBMain = this.PBMain;
		location = new System.Drawing.Point(7, 53);
		pBMain.Location = location;
		this.PBMain.Name = "PBMain";
		System.Windows.Forms.ProgressBar pBMain2 = this.PBMain;
		size = new System.Drawing.Size(436, 26);
		pBMain2.Size = size;
		this.PBMain.TabIndex = 4;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(450, 104);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.lblMain);
		this.Controls.Add(this.PBMain);
		this.Controls.Add(this.lblStatus);
		this.Controls.Add(this.PB);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmDualProgressBar";
		this.Text = "Progress Bar";
		this.ResumeLayout(false);
	}

	private void frmDualProgressBar_Load(object sender, EventArgs e)
	{
		PB.Maximum = TotalRows;
		lblStatus.Text = strMessage;
	}

	public frmDualProgressBar()
	{
		base.Load += frmDualProgressBar_Load;
		__ENCAddToList(this);
		intReturn = new int[100];
		KillProcess = false;
		InitializeComponent();
	}

	public frmDualProgressBar(int intRows, string strMsg)
	{
		base.Load += frmDualProgressBar_Load;
		__ENCAddToList(this);
		intReturn = new int[100];
		KillProcess = false;
		InitializeComponent();
		TotalRows = intRows;
		strMessage = strMsg;
	}

	public void FillPrograssBar()
	{
		int num = intValue;
		checked
		{
			int num2 = TotalRows - 1;
			int num3 = 0;
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 <= num5)
				{
					PB.Value++;
					num3++;
					continue;
				}
				break;
			}
		}
	}

	public void SetControlPropertyValue()
	{
	}
}
