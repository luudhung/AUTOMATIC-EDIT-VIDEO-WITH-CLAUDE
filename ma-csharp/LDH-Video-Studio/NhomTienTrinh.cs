using System;
using System.Diagnostics;
using System.Runtime.InteropServices;

internal static class NhomTienTrinh
{
	private struct BASIC
	{
		public long PerProcessUserTimeLimit;

		public long PerJobUserTimeLimit;

		public uint LimitFlags;

		public UIntPtr MinimumWorkingSetSize;

		public UIntPtr MaximumWorkingSetSize;

		public uint ActiveProcessLimit;

		public UIntPtr Affinity;

		public uint PriorityClass;

		public uint SchedulingClass;
	}

	private struct IO
	{
		public ulong a;

		public ulong b;

		public ulong c;

		public ulong d;

		public ulong e;

		public ulong f;
	}

	private struct EXT
	{
		public BASIC Basic;

		public IO Io;

		public UIntPtr ProcessMemoryLimit;

		public UIntPtr JobMemoryLimit;

		public UIntPtr PeakProcessMemoryUsed;

		public UIntPtr PeakJobMemoryUsed;
	}

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
	private static extern IntPtr CreateJobObject(IntPtr a, string ten);

	[DllImport("kernel32.dll")]
	private static extern bool SetInformationJobObject(IntPtr job, int loai, ref EXT info, int co);

	[DllImport("kernel32.dll")]
	private static extern bool AssignProcessToJobObject(IntPtr job, IntPtr proc);

	public static IntPtr TaoVaGan(Process p)
	{
		try
		{
			IntPtr intPtr = CreateJobObject(IntPtr.Zero, null);
			if (intPtr == IntPtr.Zero)
			{
				return IntPtr.Zero;
			}
			EXT info = new EXT
			{
				Basic = 
				{
					LimitFlags = 10240u
				}
			};
			SetInformationJobObject(intPtr, 9, ref info, Marshal.SizeOf(typeof(EXT)));
			AssignProcessToJobObject(intPtr, p.Handle);
			return intPtr;
		}
		catch
		{
			return IntPtr.Zero;
		}
	}
}
