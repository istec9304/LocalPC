using System;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.IO;

class NotepadLauncher
{
    [DllImport("user32.dll")]
    static extern bool SetForegroundWindow(IntPtr hWnd);
    
    [DllImport("user32.dll")]
    static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, UIntPtr dwExtraInfo);
    
    const int KEYEVENTF_KEYDOWN = 0x0000;
    const int KEYEVENTF_KEYUP = 0x0002;
    const byte VK_CONTROL = 0x11;
    const byte VK_SHIFT = 0x10;
    const byte VK_S = 0x53;
    const byte VK_RETURN = 0x0D;
    
    static void Main()
    {
        Console.WriteLine("NotePad++를 실행합니다...");
        
        // 저장할 파일 경로 생성
        string filePath = Path.Combine(Environment.CurrentDirectory, "test.txt");
        
        // 빈 파일 생성 (이미 있으면 덮어쓰기)
        File.WriteAllText(filePath, "");
        Console.WriteLine("빈 파일을 생성했습니다: {0}", filePath);
        
        // 실행 전 NotePad++ 프로세스 ID 목록 저장
        var beforeProcessIds = new HashSet<int>(
            Process.GetProcessesByName("notepad++").Select(p => p.Id)
        );
        
        // NotePad++로 파일 열기
        ProcessStartInfo startInfo = new ProcessStartInfo
        {
            FileName = @"C:\Program Files\Notepad++\notepad++.exe",
            Arguments = "\"" + filePath + "\"",
            UseShellExecute = false
        };
        
        Process.Start(startInfo);
        
        // 프로세스가 시작될 때까지 대기
        Thread.Sleep(1000);
        
        // 새로 시작된 NotePad++ 프로세스 찾기
        var newProcesses = Process.GetProcessesByName("notepad++")
            .Where(p => !beforeProcessIds.Contains(p.Id))
            .ToList();
        
        if (newProcesses.Count > 0)
        {
            Console.WriteLine("NotePad++가 실행되었습니다.");
            var notepadProc = newProcesses[0];
            Console.WriteLine("  - PID: {0}", notepadProc.Id);
            
            // NotePad++ 창을 활성화
            notepadProc.WaitForInputIdle(2000);
            SetForegroundWindow(notepadProc.MainWindowHandle);
            Thread.Sleep(300);
            
            // "AAA" 입력
            Console.WriteLine("텍스트를 입력합니다: AAA");
            SendKeys('A');
            SendKeys('A');
            SendKeys('A');
            Thread.Sleep(300);
            
            // Ctrl+S로 저장
            Console.WriteLine("파일을 저장합니다...");
            keybd_event(VK_CONTROL, 0, KEYEVENTF_KEYDOWN, UIntPtr.Zero);
            keybd_event(VK_S, 0, KEYEVENTF_KEYDOWN, UIntPtr.Zero);
            Thread.Sleep(50);
            keybd_event(VK_S, 0, KEYEVENTF_KEYUP, UIntPtr.Zero);
            keybd_event(VK_CONTROL, 0, KEYEVENTF_KEYUP, UIntPtr.Zero);
            Thread.Sleep(500);
            
            Console.WriteLine("3초 후 종료됩니다...");
            
            // 3초 대기
            Thread.Sleep(3000);
            
            // 새로 실행된 NotePad++ 프로세스 종료
            int closedCount = 0;
            foreach (var proc in newProcesses)
            {
                try
                {
                    if (!proc.HasExited)
                    {
                        proc.Kill();
                        proc.WaitForExit(2000);
                        Console.WriteLine("NotePad++ (PID: {0})를 종료했습니다.", proc.Id);
                        closedCount++;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("NotePad++ (PID: {0}) 종료 중 오류: {1}", proc.Id, ex.Message);
                }
                finally
                {
                    proc.Dispose();
                }
            }
            
            if (closedCount == 0)
            {
                Console.WriteLine("종료할 NotePad++ 프로세스를 찾지 못했습니다.");
            }
            
            // 저장된 파일 확인
            if (File.Exists(filePath))
            {
                Console.WriteLine("파일이 저장되었습니다: {0}", filePath);
            }
        }
        else
        {
            Console.WriteLine("새로운 NotePad++ 프로세스를 찾을 수 없습니다.");
        }
        
        Console.WriteLine("프로그램을 종료합니다.");
        Thread.Sleep(1000);
    }
    
    static void SendKeys(char key)
    {
        bool isUpper = char.IsUpper(key);
        byte vk = (byte)char.ToUpper(key);
        
        if (isUpper)
        {
            keybd_event(VK_SHIFT, 0, KEYEVENTF_KEYDOWN, UIntPtr.Zero);
        }
        
        keybd_event(vk, 0, KEYEVENTF_KEYDOWN, UIntPtr.Zero);
        Thread.Sleep(50);
        keybd_event(vk, 0, KEYEVENTF_KEYUP, UIntPtr.Zero);
        
        if (isUpper)
        {
            keybd_event(VK_SHIFT, 0, KEYEVENTF_KEYUP, UIntPtr.Zero);
        }
        
        Thread.Sleep(50);
    }
}

