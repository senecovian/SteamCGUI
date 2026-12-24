using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Win32.SafeHandles;

namespace SteamCGUI.Terminal;

public sealed class PseudoConsoleProcess : IDisposable
{
    private readonly Lock _gate = new();
    private readonly SafeProcessHandle _process;
    private readonly FileStream _input;
    private readonly FileStream _output;
    private nint _console;
    private bool _disposed;

    private PseudoConsoleProcess(nint console, SafeProcessHandle process, uint processId, SafeFileHandle input, SafeFileHandle output)
    {
        _console = console;
        _process = process;
        ProcessId = processId;
        _input = new FileStream(input, FileAccess.Write, 0);
        _output = new FileStream(output, FileAccess.Read, 0);
    }

    public uint ProcessId { get; }

    public event Action<string>? Output;

    public event Action<int>? Exited;

    public static unsafe PseudoConsoleProcess Start(string executable, string arguments, string directory, short columns, short rows)
    {
        if (!NativeMethods.CreatePipe(out var inputRead, out var inputWrite, 0, 0))
        {
            throw new Win32Exception();
        }

        if (!NativeMethods.CreatePipe(out var outputRead, out var outputWrite, 0, 0))
        {
            throw new Win32Exception();
        }

        var result = NativeMethods.CreatePseudoConsole(new NativeMethods.Coord { X = columns, Y = rows }, inputRead, outputWrite, 0, out var console);
        inputRead.Dispose();
        outputWrite.Dispose();
        Marshal.ThrowExceptionForHR(result);

        nuint size = 0;
        NativeMethods.InitializeProcThreadAttributeList(0, 1, 0, ref size);
        var list = Marshal.AllocHGlobal((nint)size);
        var initialized = false;
        try
        {
            initialized = NativeMethods.InitializeProcThreadAttributeList(list, 1, 0, ref size);
            if (!initialized || !NativeMethods.UpdateProcThreadAttribute(list, 0, NativeMethods.PseudoConsoleAttribute, console, (nuint)nint.Size, 0, 0))
            {
                throw new Win32Exception();
            }

            var startup = new NativeMethods.StartupInfoEx
            {
                AttributeList = list,
                StartupInfo = new NativeMethods.StartupInfo
                {
                    Size = (uint)sizeof(NativeMethods.StartupInfoEx),
                    Flags = NativeMethods.StartfUseStdHandles
                }
            };
            var commandLine = $"\"{executable}\" {arguments}\0".ToCharArray();
            fixed (char* command = commandLine)
            {
                if (!NativeMethods.CreateProcess(executable, command, 0, 0, false,
                    NativeMethods.ExtendedStartupInfoPresent | NativeMethods.CreateUnicodeEnvironment, 0, directory, ref startup, out var information))
                {
                    throw new Win32Exception();
                }

                NativeMethods.CloseHandle(information.Thread);
                var instance = new PseudoConsoleProcess(console, new SafeProcessHandle(information.Process, true), information.ProcessId, inputWrite, outputRead);
                return instance;
            }
        }
        catch
        {
            NativeMethods.ClosePseudoConsole(console);
            inputWrite.Dispose();
            outputRead.Dispose();
            throw;
        }
        finally
        {
            if (initialized)
            {
                NativeMethods.DeleteProcThreadAttributeList(list);
            }

            Marshal.FreeHGlobal(list);
        }
    }

    public void BeginRead()
    {
        new Thread(ReadLoop) { IsBackground = true, Name = "SteamCMD output" }.Start();
        new Thread(WaitLoop) { IsBackground = true, Name = "SteamCMD exit" }.Start();
    }

    public void Write(string text)
    {
        lock (_gate)
        {
            if (_disposed)
            {
                return;
            }

            _input.Write(Encoding.UTF8.GetBytes(text));
            _input.Flush();
        }
    }

    public void Kill()
    {
        if (!_process.IsClosed)
        {
            NativeMethods.TerminateProcess(_process, 1);
        }
    }

    public void Dispose()
    {
        lock (_gate)
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
        }

        Kill();
        CloseConsole();
        _input.Dispose();
    }

    private void CloseConsole()
    {
        var console = Interlocked.Exchange(ref _console, 0);
        if (console != 0)
        {
            NativeMethods.ClosePseudoConsole(console);
        }
    }

    private void ReadLoop()
    {
        var decoder = Encoding.UTF8.GetDecoder();
        var bytes = new byte[16384];
        var characters = new char[16384];
        try
        {
            int count;
            while ((count = _output.Read(bytes)) > 0)
            {
                var length = decoder.GetChars(bytes, 0, count, characters, 0);
                if (length > 0)
                {
                    Output?.Invoke(new string(characters, 0, length));
                }
            }
        }
        catch (IOException)
        {
        }
        catch (ObjectDisposedException)
        {
        }

        _output.Dispose();
        _drained.Set();
    }

    private readonly ManualResetEventSlim _drained = new();

    private void WaitLoop()
    {
        using var handle = new ProcessWaitHandle(_process);
        handle.WaitOne();
        NativeMethods.GetExitCodeProcess(_process, out var code);
        CloseConsole();
        _drained.Wait(TimeSpan.FromSeconds(5));
        Exited?.Invoke(unchecked((int)code));
    }

    private sealed class ProcessWaitHandle : WaitHandle
    {
        internal ProcessWaitHandle(SafeProcessHandle process) => SafeWaitHandle = new SafeWaitHandle(process.DangerousGetHandle(), false);
    }
}
