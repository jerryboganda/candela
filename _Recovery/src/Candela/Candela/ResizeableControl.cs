using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Candela;

public class ResizeableControl
{
	private enum EdgeEnum
	{
		None,
		Right,
		Left,
		Top,
		Bottom,
		TopLeft
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	[AccessedThroughProperty("mControl")]
	private Control _mControl;

	private bool mMouseDown;

	private EdgeEnum mEdge;

	private int mWidth;

	private bool mOutlineDrawn;

	private Control mControl
	{
		[DebuggerNonUserCode]
		get
		{
			return _mControl;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			MouseEventHandler value2 = mControl_MouseDown;
			EventHandler value3 = mControl_MouseLeave;
			MouseEventHandler value4 = mControl_MouseMove;
			MouseEventHandler value5 = mControl_MouseUp;
			if (_mControl != null)
			{
				_mControl.MouseDown -= value2;
				_mControl.MouseLeave -= value3;
				_mControl.MouseMove -= value4;
				_mControl.MouseUp -= value5;
			}
			_mControl = value;
			if (_mControl != null)
			{
				_mControl.MouseDown += value2;
				_mControl.MouseLeave += value3;
				_mControl.MouseMove += value4;
				_mControl.MouseUp += value5;
			}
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

	public ResizeableControl(Control Control)
	{
		__ENCAddToList(this);
		mMouseDown = false;
		mEdge = EdgeEnum.None;
		mWidth = 4;
		mOutlineDrawn = false;
		mControl = Control;
	}

	private void mControl_MouseDown(object sender, MouseEventArgs e)
	{
		try
		{
			if (e.Button == MouseButtons.Left)
			{
				mMouseDown = true;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void mControl_MouseUp(object sender, MouseEventArgs e)
	{
		mMouseDown = false;
	}

	private void mControl_MouseMove(object sender, MouseEventArgs e)
	{
		Control control = (Control)sender;
		Graphics graphics = control.CreateGraphics();
		checked
		{
			try
			{
				switch (unchecked((int)mEdge))
				{
				case 5:
					graphics.FillRectangle(Brushes.Fuchsia, 0, 0, mWidth * 4, mWidth * 4);
					mOutlineDrawn = true;
					break;
				case 2:
					graphics.FillRectangle(Brushes.Fuchsia, 0, 0, mWidth, control.Height);
					mOutlineDrawn = true;
					break;
				case 1:
					graphics.FillRectangle(Brushes.Fuchsia, control.Width - mWidth, 0, control.Width, control.Height);
					mOutlineDrawn = true;
					break;
				case 3:
					graphics.FillRectangle(Brushes.Fuchsia, 0, 0, control.Width, mWidth);
					mOutlineDrawn = true;
					break;
				case 4:
					graphics.FillRectangle(Brushes.Fuchsia, 0, control.Height - mWidth, control.Width, mWidth);
					mOutlineDrawn = true;
					break;
				case 0:
					if (mOutlineDrawn)
					{
						control.Refresh();
						mOutlineDrawn = false;
					}
					break;
				}
				if (mMouseDown & (mEdge != EdgeEnum.None))
				{
					control.SuspendLayout();
					switch (unchecked((int)mEdge))
					{
					case 5:
						control.SetBounds(control.Left + e.X, control.Top + e.Y, control.Width, control.Height);
						break;
					case 2:
						control.SetBounds(control.Left + e.X, control.Top, control.Width - e.X, control.Height);
						break;
					case 1:
						control.SetBounds(control.Left, control.Top, control.Width - (control.Width - e.X), control.Height);
						break;
					case 3:
						control.SetBounds(control.Left, control.Top + e.Y, control.Width, control.Height - e.Y);
						break;
					case 4:
						control.SetBounds(control.Left, control.Top, control.Width, control.Height - (control.Height - e.Y));
						break;
					}
					control.ResumeLayout();
				}
				else
				{
					bool flag = true;
					if (flag == ((e.X <= mWidth * 4) & (e.Y <= mWidth * 4)))
					{
						control.Cursor = Cursors.SizeAll;
						mEdge = EdgeEnum.TopLeft;
					}
					else if (flag == e.X <= mWidth)
					{
						control.Cursor = Cursors.VSplit;
						mEdge = EdgeEnum.Left;
					}
					else if (flag == e.X > control.Width - (mWidth + 1))
					{
						control.Cursor = Cursors.VSplit;
						mEdge = EdgeEnum.Right;
					}
					else if (flag == e.Y <= mWidth)
					{
						control.Cursor = Cursors.HSplit;
						mEdge = EdgeEnum.Top;
					}
					else if (flag == e.Y > control.Height - (mWidth + 1))
					{
						control.Cursor = Cursors.HSplit;
						mEdge = EdgeEnum.Bottom;
					}
					else
					{
						control.Cursor = Cursors.Default;
						mEdge = EdgeEnum.None;
					}
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
		}
	}

	private void mControl_MouseLeave(object sender, EventArgs e)
	{
		try
		{
			Control control = (Control)sender;
			mEdge = EdgeEnum.None;
			control.Refresh();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}
}
