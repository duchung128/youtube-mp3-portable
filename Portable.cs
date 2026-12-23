using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;
using System.Linq;
using System.Threading.Tasks;
public class Mp3 : Form {
 TextBox urls=new TextBox(), folder=new TextBox(), log=new TextBox();
 ComboBox rate=new ComboBox();
 ProgressBar progress=new ProgressBar();
 Label status=new Label();
 Button start,paste,choose;
 static readonly string root=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"H3M-YouTubeMP3","bin-20261212");
 static bool Ready(){
 string[] names={"node.exe","yt-dlp.exe","ffmpeg.exe","ffprobe.exe"};
 long[] sizes={94278448,23676803,231078400,230862848};
 for(int i=0;i<4;i++){
 var f=new FileInfo(Path.Combine(root,names[i]));
 if(!f.Exists||f.Length!=sizes[i])return false;
 }
 return true;
 }
 public static void Prepare(){
 using(var gate=new System.Threading.Mutex(false,@"Local\H3M-YouTubeMP3-20261212")){
 try{gate.WaitOne();}catch(System.Threading.AbandonedMutexException){}
 try{
 if(Ready())return;
 Directory.CreateDirectory(root);
 string temp=Directory.CreateDirectory(Path.Combine(root,Guid.NewGuid().ToString("N"))).FullName;
 string[] parts={"7z.exe","7z.dll","size.7z"};
 try{
 foreach(string name in parts)
 using(var src=typeof(Mp3).Assembly.GetManifestResourceStream(name))
 using(var dst=File.Create(Path.Combine(temp,name)))src.CopyTo(dst);
 var info=new ProcessStartInfo(Path.Combine(temp,"7z.exe"),"e size.7z -y -o\""+root+"\" -x!outputs\\YouTubeMP3.exe"){WorkingDirectory=temp,UseShellExecute=false,CreateNoWindow=true};
 using(var proc=Process.Start(info)){proc.WaitForExit();if(proc.ExitCode!=0||!Ready())throw new IOException("Giải nén thất bại. Hãy kiểm tra dung lượng ổ đĩa.");}
 }finally{foreach(var name in parts)File.Delete(Path.Combine(temp,name));Directory.Delete(temp);}
 }finally{gate.ReleaseMutex();}
 }
 }
 string prefs=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"YoutubeMP3-H3M.txt");
 bool busy,stop;
 Color accent=Color.FromArgb(48,74,201);
 T Place<T>(T c,int x,int y,int w,int h) where T:Control {
 c.SetBounds(x,y,w,h); Controls.Add(c);return c;
 }
 void Title(string s,int y,int size){
 Place(new Label{Text=s,Font=new Font("Segoe UI",size,FontStyle.Bold)},24,y,460,size*2+10);
 }
 Button Btn(string s,int x,int y,int w,Action a,bool main=false){
 var b=new Button{Text=s,FlatStyle=FlatStyle.Flat,BackColor=main?accent:Color.FromArgb(228,234,252),ForeColor=main?Color.White:accent,Cursor=Cursors.Hand};
 b.FlatAppearance.BorderSize=0;b.Click+=(o,e)=>a();return Place(b,x,y,w,36);
 }
 public Mp3(){
 Text="YouTube MP3"; Font=new Font("Segoe UI",10); ForeColor=Color.FromArgb(24,35,60); BackColor=Color.FromArgb(249,250,254);
 ClientSize=new Size(660,545); FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;StartPosition=FormStartPosition.CenterScreen;
 Title("YouTube MP3",16,20);
 Title("Link YouTube  ·  Mỗi dòng một video",76,11);
 paste=Btn("Dán link",524,67,112,()=>{if(Clipboard.ContainsText())urls.AppendText((urls.TextLength>0?"\r\n":"")+Clipboard.GetText().Trim());});
 urls.Multiline=true;urls.ScrollBars=ScrollBars.Vertical;Place(urls,24,111,612,94);
 Title("Thư mục lưu",220,11);
 folder.ReadOnly=true;folder.BackColor=Color.White;
 folder.Text=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyMusic),"YouTube MP3");
 try{if(File.Exists(prefs)&&Directory.Exists(File.ReadAllText(prefs)))folder.Text=File.ReadAllText(prefs);}catch{}
 Place(folder,24,255,370,28);
 choose=Btn("Chọn…",404,250,88,()=>{using(var d=new FolderBrowserDialog{SelectedPath=folder.Text})if(d.ShowDialog()==DialogResult.OK)folder.Text=d.SelectedPath;});
 Btn("Mở thư mục",502,250,134,()=>{try{Directory.CreateDirectory(folder.Text);Process.Start("explorer.exe","\""+folder.Text+"\"");}catch(Exception e){MessageBox.Show(e.Message);}});
 rate.DropDownStyle=ComboBoxStyle.DropDownList;rate.Items.AddRange(new object[]{"128 kbps","192 kbps","256 kbps","320 kbps"});rate.SelectedIndex=1; Place(rate,24,311,139,30);
 start=Btn("Tải MP3",175,306,461,Run,true);
 Place(status,24,357,612,25);status.Text="Sẵn sàng";Place(progress,24,385,612,8);
 log.Multiline=true;log.ReadOnly=true;log.ScrollBars=ScrollBars.Vertical;log.BackColor=Color.White;Place(log,24,407,612,86);
 Place(new Label{Text="Chỉ tải nội dung bạn có quyền sử dụng. Link kèm playlist chỉ tải video đã chọn.",ForeColor=Color.SlateGray,Font=new Font("Segoe UI",9)},24,507,620,27);
 FormClosing+=(o,e)=>{if(busy){e.Cancel=true;MessageBox.Show("Hãy chờ video hiện tại hoàn tất trước khi đóng.");}};
 }
 public static string Video(string link){
 var m=Regex.Match(link.Trim(),@"^(?:https?://)?(?:(?:www|music|m)\.)?(?:youtu\.be/|youtube\.com/(?:(?:shorts|embed|live|v)/|watch\?(?:[^#\s]*&)?v=))([A-Za-z0-9_-]{11})(?:[?&#/]|$)",RegexOptions.IgnoreCase);
 return m.Success?m.Groups[1].Value:"";
 }
 void Report(string s){log.AppendText(s+Environment.NewLine);}
 async void Run(){
 if(busy){stop=true;start.Enabled=false;start.Text="Sẽ dừng sau video này";return;}
 var links=urls.Lines.Where(x=>!String.IsNullOrWhiteSpace(x)).Select(Video).Distinct().ToArray();
 if(links.Length==0||links.Contains("")){status.Text="Kiểm tra lại link YouTube. Mỗi dòng cần một link video.";return;}
 busy=true; stop=false;paste.Enabled=choose.Enabled=rate.Enabled=urls.Enabled=false; start.Text="Dừng sau video hiện tại";log.Clear();
 int ok=0,count=0;
 try{
 string dir=folder.Text;Directory.CreateDirectory(dir);try{File.WriteAllText(prefs,dir);}catch{}
 string quality=rate.Text.Split(' ')[0];
 foreach(string id in links){
 if(stop)break;
 string prefix=(++count)+" / "+links.Length+"     ";
 progress.Value=0;status.Text=prefix+"Đang đọc thông tin video…";
 var result=await Task.Run(()=>Download(id,dir,quality,prefix));
 if(File.Exists(result)){ok++;Report("Đã lưu  ·  "+Path.GetFileName(result));progress.Value=100;}
 else Report(id+"  ·  "+result);
 }
 status.Text=(stop?"Đã dừng. ":"")+"Đã lưu "+ok+" / "+links.Length+" video.";
 }catch(Exception ex){status.Text="Không thể tải MP3";Report(ex.Message);}
 finally{busy=false;start.Enabled=paste.Enabled=choose.Enabled=rate.Enabled=urls.Enabled=true;start.Text="Tải MP3";}
 }
 public string Download(string id,string dir,string quality,string prefix){
 string file="",error="Không tìm thấy tệp MP3.";
 var info=new ProcessStartInfo(Path.Combine(root,"yt-dlp.exe"),
 "--ignore-config --encoding utf-8 --js-runtimes node --no-playlist --no-simulate --no-overwrites --windows-filenames --newline --progress --progress-delta 0.3 --print \"after_move:FILE=%(filepath)s\" -f \"ba[acodec^=opus]/ba/b\" -x --audio-format mp3 --audio-quality "+quality+"K --embed-metadata -o \"%(title).110s [%(id)s].%(ext)s\" https://www.youtube.com/watch?v="+id){
 WorkingDirectory=dir,UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true,RedirectStandardError=true,StandardOutputEncoding=Encoding.UTF8,StandardErrorEncoding=Encoding.UTF8};
 info.EnvironmentVariables["PATH"]=root+";"+Environment.SystemDirectory;
 info.Arguments=info.Arguments.Replace("--js-runtimes node","--ffmpeg-location \""+root+"\" --js-runtimes \"node:"+Path.Combine(root,"node.exe")+"\"");
 using(var p=new Process{StartInfo=info}){
 p.ErrorDataReceived+=(o,e)=>{if(e.Data!=null&&e.Data.Contains("ERROR"))error=e.Data;};
 p.Start();p.BeginErrorReadLine();string line;
 while((line=p.StandardOutput.ReadLine())!=null){
 if(line.StartsWith("FILE="))file=line.Substring(5);
 var m=Regex.Match(line,@"^\[download\]\s+(\d+)(?:\.\d+)?%");
 if(m.Success){int n=Math.Min(100,int.Parse(m.Groups[1].Value));BeginInvoke(new Action(()=>{progress.Value=n;status.Text=prefix+(n==100?"Đang chuyển sang MP3…":"Đang tải "+n+"%");}));}
 }
 p.WaitForExit();
 return p.ExitCode==0&&file.EndsWith(".mp3",StringComparison.OrdinalIgnoreCase)&&File.Exists(file)?file:error;
 }
 }
 [STAThread] static void Main(){
 Application.EnableVisualStyles();
 var f=new Mp3();
 if(!Ready()){
 f.start.Enabled=false;f.busy=true;f.status.Text="Đang chuẩn bị công cụ cho lần chạy đầu tiên…";
 f.progress.Style=ProgressBarStyle.Marquee;
 f.Shown+=async (o,e)=>{
 try{await Task.Run((Action)Prepare);f.status.Text="Sẵn sàng";f.start.Enabled=true;}
 catch(Exception ex){MessageBox.Show(ex.Message,"YouTube MP3");f.busy=false;f.Close();return;}
 f.busy=false;f.progress.Style=ProgressBarStyle.Blocks;
 };
 }
 Application.Run(f);
 }
}
