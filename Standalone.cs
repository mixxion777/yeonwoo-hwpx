using System;
using System.IO;
using System.Windows.Forms;
using System.Linq;
using System.Diagnostics;
using System.IO.Compression;
using System.Reflection;
[assembly: AssemblyTitle("연우야 변환해줘")][assembly: AssemblyProduct("연우야 변환해줘")] class Converter : Form {
 Button pick=new Button{Dock=DockStyle.Top,Height=80,Text="HWPX 파일 선택 또는 여기에 끌어 놓기"};
 ListBox log=new ListBox{Dock=DockStyle.Fill,HorizontalScrollbar=true};
 ProgressBar bar=new ProgressBar{Dock=DockStyle.Bottom};
 [System.Runtime.InteropServices.DllImport("shell32.dll",PreserveSig=false)]
 static extern void SHGetKnownFolderPath(ref Guid id,uint flags,IntPtr token,out IntPtr result);
 static string Downloads(){
 Guid id=new Guid("374DE290-123F-4565-9164-39C4925E467B");
 IntPtr ptr;
 SHGetKnownFolderPath(ref id,0,IntPtr.Zero,out ptr);
 try{return System.Runtime.InteropServices.Marshal.PtrToStringUni(ptr);}
 finally{System.Runtime.InteropServices.Marshal.FreeCoTaskMem(ptr);}
 }
 Func<string> destination=Downloads;
 Action<string> reveal=path=>Process.Start(new ProcessStartInfo(path){UseShellExecute=true});
 bool busy;
 Converter(){
 Text="연우야 변환해줘";
 Width=730;Height=380;Font=new System.Drawing.Font("맑은 고딕",11);
 Controls.Add(log);Controls.Add(bar);Controls.Add(pick);
 pick.Click+=delegate{using(var d=new OpenFileDialog{Multiselect=true,Filter="한글 문서|*.hwpx"})if(d.ShowDialog()==DialogResult.OK) Run(d.FileNames);};
 AllowDrop=true;
 DragEnter+=(s,e)=>{if(!busy && e.Data.GetDataPresent(DataFormats.FileDrop))e.Effect=DragDropEffects.Copy;};
 DragDrop+=(s,e)=>Run((string[])e.Data.GetData(DataFormats.FileDrop));
 FormClosing+=(s,e)=>e.Cancel=busy;
 }
 void Run(string[] paths){
 if(busy)return;
 var files=paths.Where(p=>File.Exists(p)&&Path.GetExtension(p).Equals(".hwpx",StringComparison.OrdinalIgnoreCase)).ToArray();
 if(files.Length==0){MessageBox.Show("HWPX 파일을 선택하세요.");return;}
 busy=true;pick.Enabled=false;bar.Value=0;bar.Maximum=files.Length;
 string dir=Path.Combine(Path.GetTempPath(),"Hwpx_"+Guid.NewGuid().ToString("N"));
string engine=Path.Combine(dir,"rhwp.exe");
 try{
 string folder=destination();Directory.CreateDirectory(folder);bool saved=false; Directory.CreateDirectory(dir);
 using(var zip=new ZipArchive(Assembly.GetExecutingAssembly().GetManifestResourceStream("engine")))
 using(var input=zip.GetEntry("rhwp/rhwp.exe").Open())
 using(var output=new FileStream(engine,FileMode.CreateNew,FileAccess.Write))input.CopyTo(output);
 foreach(string p in files){
 string tmp=Path.Combine(folder,Guid.NewGuid()+".hwp");
 pick.Text="변환 중 · "+Path.GetFileName(p)+"   (잠시 기다려 주세요)";
 Application.DoEvents();
 try{
 int status=ConvertFile(engine,p,tmp);
 if(status!=0 && !(status==3 && File.Exists(tmp)))throw new Exception("문서 형식·암호·저장 위치 확인 ("+status+")");
 using(var r=new BinaryReader(File.OpenRead(tmp)))if(r.ReadUInt64()!=0xE11AB1A1E011CFD0UL)throw new Exception("저장 형식 확인 실패");
 string dest=Path.Combine(folder,Path.ChangeExtension(Path.GetFileName(p),".hwp"));
 for(int i=1;File.Exists(dest);i++)dest=Path.Combine(folder,Path.GetFileNameWithoutExtension(p)+" ("+i+").hwp");
 File.Move(tmp,dest);saved=true;log.Items.Add((status==3?"내용 비교 필요  ":"완료  ")+dest);
 }catch(Exception ex){log.Items.Add("실패  "+Path.GetFileName(p)+"  "+ex.Message);}
 finally{try{File.Delete(tmp);}catch{log.Items.Add("임시 파일 확인 필요  "+tmp);}bar.Value++;log.TopIndex=log.Items.Count-1;}
 }
 if(saved)try{reveal(folder);}catch{MessageBox.Show("저장 완료. 폴더를 직접 열어 주세요.\n"+folder);} }catch(Exception ex){MessageBox.Show(ex.Message);}
 finally{try{File.Delete(engine);Directory.Delete(dir);}catch{}busy=false;pick.Enabled=true;pick.Text="HWPX 파일 선택 또는 여기에 끌어 놓기";}
 }
 static int ConvertFile(string engine,string p,string tmp){
 var start=new ProcessStartInfo(engine,"convert \""+p+"\" \""+tmp+"\" --verify --json"){UseShellExecute=false,CreateNoWindow=true,WorkingDirectory=Path.GetDirectoryName(engine)};
 using(var proc=Process.Start(start)){
 var timer=Stopwatch.StartNew();
 while(!proc.WaitForExit(80)){Application.DoEvents();if(timer.Elapsed.TotalMinutes>5){proc.Kill();proc.WaitForExit();throw new Exception("5분 초과");}}
 return proc.ExitCode;
 }}
 [STAThread] static void Main(){Application.EnableVisualStyles();var form=new Converter();form.Shown+=delegate{var args=Environment.GetCommandLineArgs().Skip(1).ToArray();if(args.Length>0)form.Run(args);};Application.Run(form);}
}




